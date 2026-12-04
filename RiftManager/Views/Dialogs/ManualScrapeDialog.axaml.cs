using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace RiftManager.Views.Dialogs
{
    public sealed record ManualScrapeRequest(string Url, string CustomTitle);

    public partial class ManualScrapeDialog : Window
    {
        public ManualScrapeDialog()
        {
            InitializeComponent();
            Opened += (_, _) => UrlTextBox.Focus();
        }

        private void Input_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ConfirmAndClose();
            }
            else if (e.Key == Key.Escape)
            {
                Close(null);
            }
        }

        private void Confirm_Click(object sender, RoutedEventArgs e)
        {
            ConfirmAndClose();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close(null);
        }

        private void ConfirmAndClose()
        {
            string url = UrlTextBox.Text?.Trim() ?? string.Empty;
            string title = TitleTextBox.Text?.Trim() ?? string.Empty;

            if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
                (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                ValidationErrorText.Text = "Please enter a valid http:// or https:// URL.";
                ValidationErrorText.IsVisible = true;
                return;
            }

            Close(new ManualScrapeRequest(url, title));
        }
    }
}
