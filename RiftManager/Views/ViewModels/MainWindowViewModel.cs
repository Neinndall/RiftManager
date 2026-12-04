using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RiftManager.Models;
using RiftManager.Services;
using RiftManager.Utils;

namespace RiftManager.Views.ViewModels
{
    /// <summary>
    /// Main presentation model for RiftManager v1.2.0.0 (Avalonia UI 11).
    /// Orchestrates event discovery, filtering, downloads with cancellation,
    /// manual URL scraping, local asset browsing/preview, and the structured console.
    /// </summary>
    public partial class MainWindowViewModel : ObservableObject
    {
        private const string NavigationUrl = "https://content.publishing.riotgames.com/publishing-content/v1.0/public/client-navigation/league_client_navigation";

        private readonly EventCoordinatorService _eventCoordinator;
        private readonly EventProcessor _eventProcessor;
        private readonly RiotClientManifestService _manifestService;
        private readonly LogService _logService;
        private readonly DirectoriesCreator _directoriesCreator;
        private readonly HttpClient _httpClient;

        private readonly ConcurrentDictionary<string, Bitmap> _bannerCache = new();
        private CancellationTokenSource _activeDownloadCts;
        private int _bannerRequestVersion;

        /// <summary>
        /// Injected by the View to show the multi-link selection dialog when an event has 2+ links.
        /// </summary>
        public Func<List<MainEventLink>, string, Task<MainEventLink>> RequestLinkSelectionAsync { get; set; }

        public string AppVersion => ApplicationInfos.FormattedVersion;
        public string AssetsRootPath => _directoriesCreator.AssetsFolder;
        public string LogsFolderPath => _directoriesCreator.LogFolder;

        // --- Events & Filtering ---
        public ObservableCollection<EventItemViewModel> AllEvents { get; } = new();
        public ObservableCollection<EventItemViewModel> FilteredEvents { get; } = new();

        [ObservableProperty]
        private EventItemViewModel _selectedEvent;

        [ObservableProperty]
        private string _searchQuery = string.Empty;

        [ObservableProperty]
        private string _activeFilter = "All";

        [ObservableProperty]
        private bool _isLoadingEvents;

        public bool HasSelectedEvent => SelectedEvent != null;
        public bool ShowWelcomeDashboard => SelectedEvent == null;

        public bool IsFilterAll => ActiveFilter == "All";
        public bool IsFilterLol => ActiveFilter == "LoL";
        public bool IsFilterTft => ActiveFilter == "TFT";
        public bool IsFilterUnity => ActiveFilter == "Unity";
        public bool IsFilterEmbed => ActiveFilter == "Embed";

        // --- Dashboard Counters ---
        [ObservableProperty]
        private int _totalEventCount;

        [ObservableProperty]
        private int _lolEventCount;

        [ObservableProperty]
        private int _tftEventCount;

        [ObservableProperty]
        private int _embedEventCount;

        [ObservableProperty]
        private int _downloadedEventCount;

        public string FilteredEventsCounter => $"{FilteredEvents.Count} / {AllEvents.Count}";

        // --- Hero Banner ---
        [ObservableProperty]
        private Bitmap _selectedBannerBitmap;

        [ObservableProperty]
        private bool _hasBannerImage;

        // --- Download & Busy State ---
        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private bool _canCancel;

        [ObservableProperty]
        private string _statusMessage = "Ready";

        // --- Manifest Button ---
        [ObservableProperty]
        private bool _isManifestButtonEnabled = true;

        [ObservableProperty]
        private string _manifestButtonTooltip = "Download Riot Client asset manifests.";

        // --- Local Downloaded Assets Explorer ---
        public ObservableCollection<DownloadedAssetItem> AllEventAssets { get; } = new();
        public ObservableCollection<DownloadedAssetItem> FilteredEventAssets { get; } = new();

        [ObservableProperty]
        private string _assetSearchQuery = string.Empty;

        [ObservableProperty]
        private DownloadedAssetItem _selectedAsset;

        [ObservableProperty]
        private Bitmap _selectedAssetPreviewBitmap;

        [ObservableProperty]
        private bool _hasSelectedAssetPreview;

        public bool HasDownloadedAssets => AllEventAssets.Count > 0;
        public string DownloadedAssetsTabHeader => AllEventAssets.Count > 0
            ? $"Downloaded Assets ({AllEventAssets.Count})"
            : "Downloaded Assets";

        // --- Output Console ---
        public ObservableCollection<LogEntry> LogEntries { get; } = new();

        [ObservableProperty]
        private bool _isConsoleExpanded = true;

        public string LogCountText => $"{LogEntries.Count} line{(LogEntries.Count == 1 ? "" : "s")}";

        public MainWindowViewModel(
            EventCoordinatorService eventCoordinator,
            EventProcessor eventProcessor,
            RiotClientManifestService manifestService,
            LogService logService,
            DirectoriesCreator directoriesCreator,
            HttpClient httpClient)
        {
            _eventCoordinator = eventCoordinator;
            _eventProcessor = eventProcessor;
            _manifestService = manifestService;
            _logService = logService;
            _directoriesCreator = directoriesCreator;
            _httpClient = httpClient;

            _logService.OnLogMessage += OnLogMessageReceived;
            _logService.OnLogInteractiveSuccess += OnLogInteractiveSuccessReceived;
            _manifestService.StateChanged += OnManifestStateChanged;
        }

        public async Task InitializeAsync()
        {
            await _manifestService.UpdateManifestButtonStateAsync();
            await LoadEventsAsync();
        }

        // --- Property Change Hooks ---
        partial void OnSearchQueryChanged(string value) => ApplyEventFilter();

        partial void OnActiveFilterChanged(string value)
        {
            OnPropertyChanged(nameof(IsFilterAll));
            OnPropertyChanged(nameof(IsFilterLol));
            OnPropertyChanged(nameof(IsFilterTft));
            OnPropertyChanged(nameof(IsFilterUnity));
            OnPropertyChanged(nameof(IsFilterEmbed));
            ApplyEventFilter();
        }

        partial void OnSelectedEventChanged(EventItemViewModel value)
        {
            OnPropertyChanged(nameof(HasSelectedEvent));
            OnPropertyChanged(nameof(ShowWelcomeDashboard));

            SelectedAsset = null;
            AssetSearchQuery = string.Empty;
            _ = LoadBannerForSelectedEventAsync(value);
            RefreshDownloadedAssetsForSelectedEvent();
        }

        partial void OnAssetSearchQueryChanged(string value) => ApplyAssetFilter();

        partial void OnSelectedAssetChanged(DownloadedAssetItem value)
        {
            LoadPreviewForSelectedAsset(value);
        }

        // --- Event Loading & Filtering ---
        [RelayCommand]
        public async Task LoadEventsAsync()
        {
            if (IsLoadingEvents) return;

            IsLoadingEvents = true;
            StatusMessage = "Discovering active Riot Games & TFT events...";
            _logService.Log("Loading active LoL & TFT events...");

            try
            {
                string previousId = SelectedEvent?.NavigationItemId;
                var rawEvents = await _eventCoordinator.TrackEvents(NavigationUrl);

                // Keep any manual URL events the user scraped in this session
                var manualEvents = AllEvents.Where(e => e.IsManualEvent).ToList();

                // Filter out patch notes and info-hub just like v1.1/v1.2
                var filtered = rawEvents.Values
                    .Where(e => !e.NavigationItemId.Contains("patch", StringComparison.OrdinalIgnoreCase)
                             && !e.NavigationItemId.Contains("info-hub", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(e => e.IsTftEvent)
                    .ThenBy(e => e.Title, StringComparer.OrdinalIgnoreCase)
                    .ToList();

                AllEvents.Clear();
                foreach (var manual in manualEvents)
                {
                    AllEvents.Add(manual);
                }

                foreach (var evt in filtered)
                {
                    AllEvents.Add(new EventItemViewModel(evt, AssetsRootPath));
                }

                UpdateCounters();
                ApplyEventFilter();

                if (!string.IsNullOrEmpty(previousId))
                {
                    SelectedEvent = FilteredEvents.FirstOrDefault(e => e.NavigationItemId == previousId);
                }

                if (filtered.Count == 0)
                {
                    _logService.LogWarning("No active events found.");
                    StatusMessage = "No active events found";
                }
                else
                {
                    _logService.LogSuccess($"Loaded {filtered.Count} active events ({TftEventCount} TFT, {LolEventCount} LoL).");
                    StatusMessage = $"Ready \u2022 {filtered.Count} events loaded";
                }
            }
            catch (Exception ex)
            {
                _logService.LogError($"Error loading events: {ex.Message}");
                StatusMessage = "Failed to load events";
            }
            finally
            {
                IsLoadingEvents = false;
            }
        }

        [RelayCommand]
        private void SetFilter(string filter)
        {
            ActiveFilter = string.IsNullOrWhiteSpace(filter) ? "All" : filter;
        }

        [RelayCommand]
        private void ClearSearch()
        {
            SearchQuery = string.Empty;
        }

        [RelayCommand]
        private void ClearSelection()
        {
            SelectedEvent = null;
        }

        private void ApplyEventFilter()
        {
            FilteredEvents.Clear();
            string query = SearchQuery?.Trim() ?? string.Empty;

            foreach (var item in AllEvents)
            {
                bool matchesCategory = ActiveFilter switch
                {
                    "LoL" => !item.IsTftEvent && !item.IsManualEvent,
                    "TFT" => item.IsTftEvent,
                    "Unity" => item.Type == EventType.UnityCatalog,
                    "Embed" => item.Type == EventType.EmbedWeb,
                    _ => true
                };

                if (!matchesCategory) continue;

                if (!string.IsNullOrEmpty(query))
                {
                    bool matchesText =
                        (item.Title?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (item.NavigationItemId?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                        (item.DisplayType?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false);

                    if (!matchesText) continue;
                }

                FilteredEvents.Add(item);
            }

            OnPropertyChanged(nameof(FilteredEventsCounter));
        }

        private void UpdateCounters()
        {
            TotalEventCount = AllEvents.Count;
            LolEventCount = AllEvents.Count(e => !e.IsTftEvent && !e.IsManualEvent);
            TftEventCount = AllEvents.Count(e => e.IsTftEvent);
            EmbedEventCount = AllEvents.Count(e => e.Type == EventType.EmbedWeb || e.Type == EventType.UnityCatalog);
            DownloadedEventCount = AllEvents.Count(e => e.IsDownloadedOnDisk);
        }

        // --- Download Selected Event ---
        [RelayCommand]
        public async Task DownloadSelectedEventAsync()
        {
            var eventVm = SelectedEvent;
            if (eventVm == null)
            {
                _logService.LogWarning("No event selected for download.");
                return;
            }

            if (IsBusy)
            {
                _logService.LogWarning("Another operation is already running.");
                return;
            }

            var eventDetails = eventVm.Model;
            MainEventLink selectedLink = null;

            if (eventDetails.MainEventLinks != null && eventDetails.MainEventLinks.Count > 1)
            {
                if (RequestLinkSelectionAsync == null)
                {
                    selectedLink = eventDetails.MainEventLinks.First();
                }
                else
                {
                    selectedLink = await RequestLinkSelectionAsync(eventDetails.MainEventLinks, eventDetails.Title);
                    if (selectedLink == null)
                    {
                        _logService.LogWarning($"Download for '{eventDetails.Title}' cancelled by user.");
                        return;
                    }
                }
            }
            else if (eventDetails.MainEventLinks != null && eventDetails.MainEventLinks.Count == 1)
            {
                selectedLink = eventDetails.MainEventLinks.First();
            }

            await ExecuteEventDownloadAsync(eventVm, selectedLink);
        }

        public async Task ScrapeManualUrlAsync(string rawUrl, string customTitle)
        {
            if (string.IsNullOrWhiteSpace(rawUrl)) return;

            string normalizedUrl = UrlNormalizer.NormalizeEmbedUrl(rawUrl.Trim());
            string safeId = BuildSafeSlug(customTitle, normalizedUrl);
            string displayTitle = string.IsNullOrWhiteSpace(customTitle) ? safeId : customTitle.Trim();

            var manualEvent = new EventDetails(displayTitle, safeId)
            {
                MainEventUrl = normalizedUrl,
                HasMainEmbedUrl = true,
                IsManualEvent = true
            };
            manualEvent.MainEventLinks.Add(new MainEventLink(normalizedUrl)
            {
                Title = displayTitle
            });
            manualEvent.RefreshType();

            var vm = new EventItemViewModel(manualEvent, AssetsRootPath);
            AllEvents.Insert(0, vm);
            UpdateCounters();
            ApplyEventFilter();
            SelectedEvent = vm;

            _logService.Log($"Manual URL scrape queued: {normalizedUrl}");
            await ExecuteEventDownloadAsync(vm, manualEvent.MainEventLinks.First());
        }

        private async Task ExecuteEventDownloadAsync(EventItemViewModel eventVm, MainEventLink selectedLink)
        {
            _activeDownloadCts?.Dispose();
            _activeDownloadCts = new CancellationTokenSource();

            IsBusy = true;
            CanCancel = true;
            StatusMessage = $"Starting download for {eventVm.Title}...";

            var progress = new Progress<string>(msg =>
            {
                StatusMessage = $"{eventVm.Title} \u2022 {msg}";
            });

            try
            {
                string finalDownloadPath = await Task.Run(async () =>
                    await _eventProcessor.ProcessEventAsync(
                        eventVm.Model,
                        AssetsRootPath,
                        selectedLink,
                        progress,
                        _activeDownloadCts.Token));

                await FileSystemHelper.RemoveEmptyDirectories(AssetsRootPath, _logService, AppDomain.CurrentDomain.BaseDirectory);

                eventVm.RefreshTypeBindings();
                eventVm.RefreshLocalStatus(AssetsRootPath);
                UpdateCounters();

                if (SelectedEvent == eventVm)
                {
                    RefreshDownloadedAssetsForSelectedEvent();
                }

                _logService.LogInteractiveSuccess("Download finished for event: ", eventVm.Title, finalDownloadPath);
                StatusMessage = $"Completed: {eventVm.Title}";
            }
            catch (OperationCanceledException)
            {
                _logService.LogWarning($"Download cancelled for event: {eventVm.Title}");
                StatusMessage = $"Cancelled: {eventVm.Title}";
            }
            catch (Exception ex)
            {
                _logService.LogError($"Unexpected error downloading '{eventVm.Title}': {ex.Message}");
                StatusMessage = $"Error downloading {eventVm.Title}";
            }
            finally
            {
                IsBusy = false;
                CanCancel = false;
                _activeDownloadCts?.Dispose();
                _activeDownloadCts = null;
            }
        }

        [RelayCommand]
        private void CancelActiveOperation()
        {
            if (_activeDownloadCts != null && !_activeDownloadCts.IsCancellationRequested)
            {
                StatusMessage = "Cancelling current operation...";
                _activeDownloadCts.Cancel();
            }
        }

        // --- Riot Manifests ---
        [RelayCommand]
        private async Task DownloadRiotManifestsAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            StatusMessage = "Downloading Riot Client asset manifests...";
            try
            {
                await _manifestService.ProcessRiotClientManifestsWithButtonLogicAsync();
                StatusMessage = "Riot Client manifests complete";
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void OnManifestStateChanged(bool isEnabled, string tooltip)
        {
            Dispatcher.UIThread.Post(() =>
            {
                IsManifestButtonEnabled = isEnabled;
                ManifestButtonTooltip = tooltip;
            });
        }

        // --- Banner Loading ---
        private async Task LoadBannerForSelectedEventAsync(EventItemViewModel eventVm)
        {
            int requestId = Interlocked.Increment(ref _bannerRequestVersion);

            if (eventVm == null || string.IsNullOrWhiteSpace(eventVm.Model.BackgroundUrl))
            {
                SelectedBannerBitmap = null;
                HasBannerImage = false;
                return;
            }

            string highResUrl = Regex.Replace(eventVm.Model.BackgroundUrl, "_tn\\.jpg", ".jpg", RegexOptions.IgnoreCase);

            if (_bannerCache.TryGetValue(highResUrl, out var cached))
            {
                SelectedBannerBitmap = cached;
                HasBannerImage = true;
                return;
            }

            SelectedBannerBitmap = null;
            HasBannerImage = false;

            try
            {
                using var req = new HttpRequestMessage(HttpMethod.Get, highResUrl);
                req.Headers.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
                using var resp = await _httpClient.SendAsync(req);
                if (!resp.IsSuccessStatusCode) return;

                byte[] bytes = await resp.Content.ReadAsByteArrayAsync();
                using var ms = new MemoryStream(bytes);
                var bmp = new Bitmap(ms);

                _bannerCache[highResUrl] = bmp;

                if (requestId == _bannerRequestVersion)
                {
                    SelectedBannerBitmap = bmp;
                    HasBannerImage = true;
                }
            }
            catch (Exception ex)
            {
                _logService.LogDebug($"Could not load hero banner '{highResUrl}': {ex.Message}");
            }
        }

        // --- Downloaded Assets Browser ---
        [RelayCommand]
        public void RefreshDownloadedAssetsForSelectedEvent()
        {
            AllEventAssets.Clear();
            FilteredEventAssets.Clear();
            SelectedAsset = null;
            SelectedAssetPreviewBitmap = null;
            HasSelectedAssetPreview = false;

            var evt = SelectedEvent;
            if (evt == null)
            {
                OnPropertyChanged(nameof(HasDownloadedAssets));
                OnPropertyChanged(nameof(DownloadedAssetsTabHeader));
                return;
            }

            evt.RefreshLocalStatus(AssetsRootPath);

            if (!string.IsNullOrWhiteSpace(evt.LocalAssetsFolder) && Directory.Exists(evt.LocalAssetsFolder))
            {
                try
                {
                    var files = Directory.EnumerateFiles(evt.LocalAssetsFolder, "*", SearchOption.AllDirectories)
                        .OrderBy(f => f, StringComparer.OrdinalIgnoreCase);

                    foreach (var file in files)
                    {
                        AllEventAssets.Add(new DownloadedAssetItem(file, evt.LocalAssetsFolder));
                    }
                }
                catch (Exception ex)
                {
                    _logService.LogDebug($"Error enumerating local assets: {ex.Message}");
                }
            }

            ApplyAssetFilter();
            OnPropertyChanged(nameof(HasDownloadedAssets));
            OnPropertyChanged(nameof(DownloadedAssetsTabHeader));
        }

        private void ApplyAssetFilter()
        {
            FilteredEventAssets.Clear();
            string query = AssetSearchQuery?.Trim() ?? string.Empty;

            foreach (var asset in AllEventAssets)
            {
                if (!string.IsNullOrEmpty(query) &&
                    !asset.RelativePath.Contains(query, StringComparison.OrdinalIgnoreCase) &&
                    !asset.Category.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }
                FilteredEventAssets.Add(asset);
            }
        }

        private void LoadPreviewForSelectedAsset(DownloadedAssetItem item)
        {
            SelectedAssetPreviewBitmap?.Dispose();
            SelectedAssetPreviewBitmap = null;
            HasSelectedAssetPreview = false;

            if (item == null || !item.IsPreviewableImage || !File.Exists(item.FullPath))
                return;

            try
            {
                using var stream = File.OpenRead(item.FullPath);
                SelectedAssetPreviewBitmap = new Bitmap(stream);
                HasSelectedAssetPreview = true;
            }
            catch
            {
                SelectedAssetPreviewBitmap = null;
                HasSelectedAssetPreview = false;
            }
        }

        // --- Console Handling ---
        private void OnLogMessageReceived(string level, string message)
        {
            if (string.Equals(level, "DEBUG", StringComparison.OrdinalIgnoreCase))
                return;

            Dispatcher.UIThread.Post(() =>
            {
                LogEntries.Add(new LogEntry(level, message));
                if (LogEntries.Count > 1000)
                {
                    LogEntries.RemoveAt(0);
                }
                OnPropertyChanged(nameof(LogCountText));
            });
        }

        private void OnLogInteractiveSuccessReceived(string preLinkText, string linkText, string path)
        {
            Dispatcher.UIThread.Post(() =>
            {
                LogEntries.Add(new LogEntry("SUCCESS", preLinkText, linkText, path));
                OnPropertyChanged(nameof(LogCountText));
            });
        }

        [RelayCommand]
        private void ClearLogs()
        {
            LogEntries.Clear();
            OnPropertyChanged(nameof(LogCountText));
        }

        [RelayCommand]
        private void ToggleConsole()
        {
            IsConsoleExpanded = !IsConsoleExpanded;
        }

        public string GetPlainTextLogs()
        {
            var sb = new StringBuilder();
            foreach (var entry in LogEntries)
            {
                sb.AppendLine(entry.ToPlainText());
            }
            return sb.ToString();
        }

        // --- Shell / OS Actions ---
        [RelayCommand]
        public void OpenAssetsRootFolder() => OpenPathInExplorer(AssetsRootPath);

        [RelayCommand]
        public void OpenLogsFolder() => OpenPathInExplorer(LogsFolderPath);

        [RelayCommand]
        public void OpenSelectedEventFolder()
        {
            if (SelectedEvent != null && Directory.Exists(SelectedEvent.LocalAssetsFolder))
            {
                OpenPathInExplorer(SelectedEvent.LocalAssetsFolder);
            }
            else
            {
                OpenPathInExplorer(AssetsRootPath);
            }
        }

        [RelayCommand]
        public void OpenPathInExplorer(string path)
        {
            if (string.IsNullOrWhiteSpace(path)) return;
            try
            {
                if (File.Exists(path))
                {
                    Process.Start(new ProcessStartInfo("explorer.exe", $"/select,\"{path}\"") { UseShellExecute = true });
                }
                else
                {
                    if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                }
            }
            catch (Exception ex)
            {
                _logService.LogError($"Failed to open path '{path}': {ex.Message}");
            }
        }

        [RelayCommand]
        public void OpenFileWithDefaultApp(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) return;
            try
            {
                Process.Start(new ProcessStartInfo(filePath) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                _logService.LogError($"Failed to open file '{filePath}': {ex.Message}");
            }
        }

        [RelayCommand]
        public void OpenUrlInBrowser(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;
            try
            {
                string cleanUrl = UrlNormalizer.NormalizeEmbedUrl(url);
                Process.Start(new ProcessStartInfo(cleanUrl) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                _logService.LogError($"Failed to open URL '{url}': {ex.Message}");
            }
        }

        private static string BuildSafeSlug(string customTitle, string url)
        {
            string source = !string.IsNullOrWhiteSpace(customTitle) ? customTitle : url;
            if (Uri.TryCreate(url, UriKind.Absolute, out var uri) && string.IsNullOrWhiteSpace(customTitle))
            {
                var segments = uri.AbsolutePath.Split('/', StringSplitOptions.RemoveEmptyEntries);
                source = segments.Length > 0 ? string.Join("-", segments.TakeLast(2)) : uri.Host;
            }

            string slug = Regex.Replace(source.ToLowerInvariant(), @"[^a-z0-9\-_]+", "-").Trim('-');
            if (string.IsNullOrWhiteSpace(slug)) slug = $"manual-{DateTime.Now:yyyyMMdd-HHmmss}";
            return slug.Length > 48 ? slug[..48] : slug;
        }
    }
}
