using Core.Interfaces;
using Core.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp
{
    /// <summary>
    /// A background service that periodically monitors system resources and
    /// delegates the collected data to configured plugins for further processing.
    /// </summary>
    public class MonitorService : BackgroundService
    {
        private readonly ISystemMonitor _monitor;
        private readonly IEnumerable<IMonitorPlugin> _plugins;
        private readonly int _intervalSeconds;

        /// <summary>
        /// Initializes a new instance of the <see cref="MonitorService"/> class.
        /// </summary>
        /// <param name="monitor">System monitor implementation that retrieves CPU, RAM, and disk usage.</param>
        /// <param name="plugins">A collection of plugins that act on system metrics.</param>
        /// <param name="config">Application configuration from appsettings.json.</param>
        public MonitorService(
            ISystemMonitor monitor,
            IEnumerable<IMonitorPlugin> plugins,
            IConfiguration config)
        {
            _monitor = monitor;
            _plugins = plugins;
            // Default to 5 seconds if key is not found
            _intervalSeconds = config.GetValue<int>("MonitoringIntervalSeconds", 5);
        }

        /// <summary>
        /// Executes the monitoring loop until the application is stopped.
        /// </summary>
        /// <param name="stoppingToken">Token used to signal shutdown.</param>
        /// <returns>A Task that represents the asynchronous operation.</returns>
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine(" System monitoring started...\n");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Get the current system metrics
                    SystemMetrics metrics = _monitor.GetMetrics();

                    // Display in console
                    Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] CPU: {metrics.CpuUsage}% | RAM: {metrics.RamUsedMB} MB | Disk: {metrics.DiskUsedMB} MB");

                    // Execute each plugin with the latest metrics
                    foreach (var plugin in _plugins)
                    {
                        await plugin.ExecuteAsync(metrics);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error in monitoring: {ex.Message}");
                }

                // Wait for the configured interval before running again
                await Task.Delay(_intervalSeconds * 1000, stoppingToken);
            }
        }
    }
}
