using System;
using System.IO;

namespace PDFOCRExtractor
{
    /// <summary>
    /// Appends log lines to %APPDATA%\PDFOCRExtractor\logs\app-yyyyMMdd.log
    /// so a run can be reviewed after the window is closed.
    /// </summary>
    public static class LogFile
    {
        private static readonly object Sync = new object();

        public static string LogDirectory =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PDFOCRExtractor", "logs");

        public static string CurrentLogPath =>
            Path.Combine(LogDirectory, $"app-{DateTime.Now:yyyyMMdd}.log");

        public static void Write(string message)
        {
            if (string.IsNullOrWhiteSpace(message)) return;

            try
            {
                lock (Sync)
                {
                    Directory.CreateDirectory(LogDirectory);
                    File.AppendAllText(CurrentLogPath, $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
                }
            }
            catch
            {
                // Logging to disk is best effort.
            }
        }
    }
}
