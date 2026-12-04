using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using RiftManager.Models;

namespace RiftManager.Views.Dialogs
{
    public partial class LinkSelectionDialog : Window
    {
        public MainEventLink SelectedLink { get; private set; }

        public LinkSelectionDialog()
        {
            InitializeComponent();
        }

        public LinkSelectionDialog(List<MainEventLink> links, string eventTitle) : this()
        {
            EventTitleText.Text = eventTitle;
            LinksItemsControl.ItemsSource = links;
            LinkCountText.Text = $"{links?.Count ?? 0} links available";
        }

        private void LinkCard_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn && btn.Tag is MainEventLink link)
            {
                SelectedLink = link;
                Close(link);
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            SelectedLink = null;
            Close(null);
        }
    }
}
