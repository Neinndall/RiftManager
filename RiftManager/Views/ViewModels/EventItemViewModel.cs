using System;
using System.IO;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using RiftManager.Models;

namespace RiftManager.Views.ViewModels
{
    /// <summary>
    /// Presentation wrapper around <see cref="EventDetails"/> providing visual badges,
    /// source classification (LoL / TFT / URL), and live local download state.
    /// </summary>
    public partial class EventItemViewModel : ObservableObject
    {
        public EventDetails Model { get; }

        public string Title => Model.Title;
        public string NavigationItemId => Model.NavigationItemId;
        public string DisplayType => Model.DisplayType;
        public EventType Type => Model.Type;
        public bool IsTftEvent => Model.IsTftEvent;
        public bool IsManualEvent => Model.IsManualEvent;

        public int LinkCount => Model.MainEventLinks?.Count ?? 0;
        public bool HasLinks => LinkCount > 0;
        public bool HasMultipleLinks => LinkCount > 1;
        public int AdditionalAssetCount => Model.AdditionalAssetUrls?.Count ?? 0;

        public string SourceBadge => IsManualEvent ? "URL" : (IsTftEvent ? "TFT" : "LoL");

        public string SourceBadgeBg => IsManualEvent
            ? "#2A1B3D"
            : (IsTftEvent ? "#2E2411" : "#11253B");

        public string SourceBadgeFg => IsManualEvent
            ? "#C084FC"
            : (IsTftEvent ? "#E5B85B" : "#38BDF8");

        public string TypeBadgeBg => Model.Type switch
        {
            EventType.UnityCatalog => "#122B24",
            EventType.EmbedWeb => "#1C233B",
            EventType.Normal => "#1E293B",
            _ => "#1E293B"
        };

        public string TypeBadgeFg => Model.Type switch
        {
            EventType.UnityCatalog => "#34D399",
            EventType.EmbedWeb => "#818CF8",
            EventType.Normal => "#94A3B8",
            _ => "#94A3B8"
        };

        public string ShortTypeBadge => Model.Type switch
        {
            EventType.UnityCatalog => "UNITY",
            EventType.EmbedWeb => "EMBED",
            EventType.Normal => "NORMAL",
            _ => "EVENT"
        };

        [ObservableProperty]
        private bool _isDownloadedOnDisk;

        [ObservableProperty]
        private int _downloadedFileCount;

        [ObservableProperty]
        private string _localAssetsFolder = string.Empty;

        public string DownloadedSummary => IsDownloadedOnDisk
            ? $"{DownloadedFileCount} local file{(DownloadedFileCount == 1 ? "" : "s")}"
            : "Not downloaded yet";

        public EventItemViewModel(EventDetails model, string assetsRoot)
        {
            Model = model;
            RefreshLocalStatus(assetsRoot);
        }

        public void RefreshTypeBindings()
        {
            OnPropertyChanged(nameof(DisplayType));
            OnPropertyChanged(nameof(Type));
            OnPropertyChanged(nameof(TypeBadgeBg));
            OnPropertyChanged(nameof(TypeBadgeFg));
            OnPropertyChanged(nameof(ShortTypeBadge));
        }

        public void RefreshLocalStatus(string assetsRoot)
        {
            if (string.IsNullOrWhiteSpace(assetsRoot) || string.IsNullOrWhiteSpace(Model.NavigationItemId))
            {
                IsDownloadedOnDisk = false;
                DownloadedFileCount = 0;
                LocalAssetsFolder = string.Empty;
                OnPropertyChanged(nameof(DownloadedSummary));
                return;
            }

            string folder = Path.Combine(assetsRoot, Model.NavigationItemId);
            LocalAssetsFolder = folder;

            if (Directory.Exists(folder))
            {
                try
                {
                    int count = Directory.EnumerateFiles(folder, "*", SearchOption.AllDirectories).Count();
                    DownloadedFileCount = count;
                    IsDownloadedOnDisk = count > 0;
                }
                catch
                {
                    DownloadedFileCount = 0;
                    IsDownloadedOnDisk = false;
                }
            }
            else
            {
                DownloadedFileCount = 0;
                IsDownloadedOnDisk = false;
            }

            OnPropertyChanged(nameof(DownloadedSummary));
        }
    }
}
