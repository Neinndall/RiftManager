using System;

namespace RiftManager.Models
{
    /// <summary>
    /// Structured console log line displayed in the PakForge-style output console.
    /// Supports color-coded severity badges (INF, OK, WRN, ERR) and clickable folder links.
    /// </summary>
    public sealed class LogEntry
    {
        public string Timestamp { get; }
        public string RawLevel { get; }
        public string Badge { get; }
        public string Message { get; }
        public string LinkText { get; }
        public string LinkPath { get; }
        public bool HasLink => !string.IsNullOrWhiteSpace(LinkPath);

        public string BadgeBackground { get; }
        public string BadgeForeground { get; }
        public string MessageForeground { get; }

        public LogEntry(string level, string message, string linkText = null, string linkPath = null)
        {
            Timestamp = DateTime.Now.ToString("HH:mm:ss");
            RawLevel = (level ?? "INFO").ToUpperInvariant();
            Message = message ?? string.Empty;
            LinkText = linkText;
            LinkPath = linkPath;

            switch (RawLevel)
            {
                case "SUCCESS":
                    Badge = "OK";
                    BadgeBackground = "#132E24";
                    BadgeForeground = "#34D399";
                    MessageForeground = "#D1FAE5";
                    break;
                case "WARNING":
                    Badge = "WRN";
                    BadgeBackground = "#2E2411";
                    BadgeForeground = "#FBBF24";
                    MessageForeground = "#FDE68A";
                    break;
                case "ERROR":
                    Badge = "ERR";
                    BadgeBackground = "#33161B";
                    BadgeForeground = "#F87171";
                    MessageForeground = "#FECACA";
                    break;
                default:
                    Badge = "INF";
                    BadgeBackground = "#132338";
                    BadgeForeground = "#38BDF8";
                    MessageForeground = "#CBD5E1";
                    break;
            }
        }

        public string ToPlainText()
        {
            string baseLine = $"[{Timestamp}] [{Badge}] {Message}";
            if (HasLink)
            {
                return $"{baseLine}{LinkText} ({LinkPath})";
            }
            return baseLine;
        }
    }
}
