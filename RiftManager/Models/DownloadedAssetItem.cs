using System;
using System.IO;

namespace RiftManager.Models
{
    /// <summary>
    /// Represents a downloaded asset file on disk for the selected event,
    /// enabling inline image preview and quick reveal in Explorer.
    /// </summary>
    public sealed class DownloadedAssetItem
    {
        public string FileName { get; }
        public string RelativePath { get; }
        public string FullPath { get; }
        public string Extension { get; }
        public long SizeBytes { get; }
        public string SizeFormatted { get; }
        public string Category { get; }
        public string CategoryBadgeBg { get; }
        public string CategoryBadgeFg { get; }
        public bool IsPreviewableImage { get; }

        public DownloadedAssetItem(string fullPath, string rootFolder)
        {
            FullPath = fullPath;
            FileName = Path.GetFileName(fullPath);
            RelativePath = Path.GetRelativePath(rootFolder, fullPath).Replace('\\', '/');
            Extension = Path.GetExtension(fullPath).ToLowerInvariant();

            try
            {
                var info = new FileInfo(fullPath);
                SizeBytes = info.Exists ? info.Length : 0;
            }
            catch
            {
                SizeBytes = 0;
            }

            SizeFormatted = FormatBytes(SizeBytes);

            switch (Extension)
            {
                case ".png":
                case ".jpg":
                case ".jpeg":
                case ".webp":
                case ".bmp":
                case ".gif":
                case ".ico":
                    Category = "IMG";
                    CategoryBadgeBg = "#142B3D";
                    CategoryBadgeFg = "#38BDF8";
                    IsPreviewableImage = true;
                    break;
                case ".svg":
                    Category = "SVG";
                    CategoryBadgeBg = "#1C243D";
                    CategoryBadgeFg = "#818CF8";
                    IsPreviewableImage = false;
                    break;
                case ".mp3":
                case ".ogg":
                case ".wav":
                case ".wem":
                    Category = "AUD";
                    CategoryBadgeBg = "#162E25";
                    CategoryBadgeFg = "#34D399";
                    IsPreviewableImage = false;
                    break;
                case ".mp4":
                case ".webm":
                    Category = "VID";
                    CategoryBadgeBg = "#2C1D3B";
                    CategoryBadgeFg = "#C084FC";
                    IsPreviewableImage = false;
                    break;
                case ".bundle":
                case ".bin":
                    Category = "BNDL";
                    CategoryBadgeBg = "#2E2411";
                    CategoryBadgeFg = "#FBBF24";
                    IsPreviewableImage = false;
                    break;
                case ".json":
                case ".txt":
                case ".xml":
                case ".css":
                case ".js":
                    Category = "DATA";
                    CategoryBadgeBg = "#1E293B";
                    CategoryBadgeFg = "#94A3B8";
                    IsPreviewableImage = false;
                    break;
                default:
                    Category = "FILE";
                    CategoryBadgeBg = "#1E293B";
                    CategoryBadgeFg = "#94A3B8";
                    IsPreviewableImage = false;
                    break;
            }
        }

        private static string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            double kb = bytes / 1024.0;
            if (kb < 1024) return $"{kb:0.0} KB";
            double mb = kb / 1024.0;
            if (mb < 1024) return $"{mb:0.00} MB";
            return $"{mb / 1024.0:0.00} GB";
        }
    }
}
