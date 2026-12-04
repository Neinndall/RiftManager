using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using RiftManager.Models;
using RiftManager.Views.ViewModels;
using RiftManager.Views.Dialogs;

namespace RiftManager.Views
{
    public partial class MainWindow : Window
    {
        private readonly MainWindowViewModel _viewModel;
        private double _lastConsoleHeight = 190;

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(MainWindowViewModel viewModel) : this()
        {
            _viewModel = viewModel;
            DataContext = _viewModel;

            // Connect multi-link selection dialog callback
            _viewModel.RequestLinkSelectionAsync = ShowLinkSelectionDialogAsync;

            // Auto-scroll output console whenever a new entry is appended
            _viewModel.LogEntries.CollectionChanged += LogEntries_CollectionChanged;

            Opened += MainWindow_Opened;
        }

        private async void MainWindow_Opened(object sender, EventArgs e)
        {
            await _viewModel.InitializeAsync();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private async Task<MainEventLink> ShowLinkSelectionDialogAsync(List<MainEventLink> links, string eventTitle)
        {
            var dialog = new LinkSelectionDialog(links, eventTitle);
            return await dialog.ShowDialog<MainEventLink>(this);
        }

        private async void OpenManualScrape_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ManualScrapeDialog();
            var result = await dialog.ShowDialog<ManualScrapeRequest>(this);
            if (result != null)
            {
                await _viewModel.ScrapeManualUrlAsync(result.Url, result.CustomTitle);
            }
        }

        private void LogEntries_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add && _viewModel.IsConsoleExpanded)
            {
                Dispatcher.UIThread.Post(() =>
                {
                    ConsoleScrollViewer?.ScrollToEnd();
                }, DispatcherPriority.Background);
            }
        }

        private void ToggleConsole_Click(object sender, RoutedEventArgs e)
        {
            var consoleRow = RightWorkspaceGrid.RowDefinitions[2];
            if (_viewModel.IsConsoleExpanded)
            {
                if (consoleRow.Height.IsAbsolute && consoleRow.Height.Value > 40)
                {
                    _lastConsoleHeight = consoleRow.Height.Value;
                }
                _viewModel.IsConsoleExpanded = false;
                consoleRow.Height = new GridLength(32, GridUnitType.Pixel);
                ConsoleChevronText.Text = "\u25B8";
            }
            else
            {
                _viewModel.IsConsoleExpanded = true;
                consoleRow.Height = new GridLength(_lastConsoleHeight, GridUnitType.Pixel);
                ConsoleChevronText.Text = "\u25BE";
            }
        }

        private async void CopyLogs_Click(object sender, RoutedEventArgs e)
        {
            if (Clipboard == null) return;
            string text = _viewModel.GetPlainTextLogs();
            if (!string.IsNullOrEmpty(text))
            {
                await Clipboard.SetTextAsync(text);
            }
        }

        private async void CopyNavId_Click(object sender, RoutedEventArgs e)
        {
            if (Clipboard == null || _viewModel.SelectedEvent == null) return;
            await Clipboard.SetTextAsync(_viewModel.SelectedEvent.NavigationItemId);
        }

        private async void CopyTextTag_Click(object sender, RoutedEventArgs e)
        {
            if (Clipboard == null) return;
            if (sender is Button btn && btn.Tag is string text && !string.IsNullOrEmpty(text))
            {
                await Clipboard.SetTextAsync(text);
            }
        }

        private void OpenUrlTag_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string url)
            {
                _viewModel.OpenUrlInBrowser(url);
            }
        }

        private void OpenLogLink_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string path)
            {
                _viewModel.OpenPathInExplorer(path);
            }
        }

        private void AssetList_DoubleTapped(object sender, TappedEventArgs e)
        {
            if (_viewModel.SelectedAsset != null)
            {
                _viewModel.OpenFileWithDefaultApp(_viewModel.SelectedAsset.FullPath);
            }
        }
    }
}
