using Core.Interfaces;
using Core.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Infrastructure.Plugins
{
    /// <summary>
    /// A plugin that logs system metrics to a local file.
    /// </summary>
    public class FileLoggerPlugin : IMonitorPlugin
    {
        private readonly string _logFilePath;

        /// <summary>
        /// Initializes a new instance of the <see cref="FileLoggerPlugin"/> class.
        /// Sets the default log file path to "SystemMetrics.log".
        /// </summary>
        public FileLoggerPlugin()
        {
            _logFilePath = "SystemMetrics.log";
        }

        /// <summary>
        /// Logs the system metrics to the log file with a timestamp.
        /// </summary>
        /// <param name="metrics">The system metrics to log.</param>
        public async Task ExecuteAsync(SystemMetrics metrics)
        {
            var logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | CPU: {metrics.CpuUsage}% | RAM: {metrics.RamUsedMB} MB | Disk: {metrics.DiskUsedMB} MB";

            try
            {
                await File.AppendAllTextAsync(_logFilePath, logLine + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[FileLoggerPlugin] Error: {ex.Message}");
            }
        }
    }
}
