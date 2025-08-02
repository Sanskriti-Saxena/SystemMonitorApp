using Core.Interfaces;
using Core.Models;
using System;
using System.Diagnostics;
using System.IO;

namespace Infrastructure.Monitors
{
    /// <summary>
    /// A basic implementation of ISystemMonitor that collects CPU, RAM, and disk usage metrics.
    /// </summary>
    public class SystemMonitor : ISystemMonitor
    {
        private readonly TimeSpan _cpuSampleInterval = TimeSpan.FromMilliseconds(500);

        /// <summary>
        /// Retrieves the current system resource metrics.
        /// </summary>
        /// <returns>A <see cref="SystemMetrics"/> object containing CPU, RAM, and disk usage.</returns>
        public SystemMetrics GetMetrics()
        {
            float cpuUsage = GetCpuUsageEstimate(); // works but basic
            float ramUsed = GetRamUsed();
            float diskUsed = GetDiskUsed();

            return new SystemMetrics
            {
                CpuUsage = cpuUsage,
                RamUsedMB = ramUsed,
                DiskUsedMB = diskUsed
            };
        }

        /// <summary>
        /// Estimates CPU usage by sampling the current process's CPU time over a short interval.
        /// </summary>
        /// <returns>Estimated CPU usage as a percentage.</returns>
        private float GetCpuUsageEstimate()
        {
            try
            {
                using var process = Process.GetCurrentProcess();
                var startCpuUsage = process.TotalProcessorTime;
                var startTime = DateTime.UtcNow;

                // Wait briefly to sample CPU usage
                System.Threading.Thread.Sleep(_cpuSampleInterval);

                var endCpuUsage = process.TotalProcessorTime;
                var endTime = DateTime.UtcNow;

                var cpuUsedMs = (endCpuUsage - startCpuUsage).TotalMilliseconds;
                var totalMsPassed = (endTime - startTime).TotalMilliseconds;
                int cpuCores = Environment.ProcessorCount;

                return (float)(cpuUsedMs / (totalMsPassed * cpuCores) * 100);
            }
            catch
            {
                return -1; // Return -1 on failure
            }
        }

        /// <summary>
        /// Gets the current private memory (RAM) used by this process in MB.
        /// </summary>
        /// <returns>RAM usage in megabytes.</returns>
        private float GetRamUsed()
        {
            try
            {
                using var process = Process.GetCurrentProcess();
                return process.WorkingSet64 / (1024f * 1024f); // bytes → MB
            }
            catch
            {
                return -1;
            }
        }

        /// <summary>
        /// Calculates total used disk space across all fixed drives.
        /// </summary>
        /// <returns>Total disk usage in megabytes.</returns>
        private float GetDiskUsed()
        {
            try
            {
                float usedDisk = 0;
                foreach (var drive in DriveInfo.GetDrives())
                {
                    if (drive.IsReady && drive.DriveType == DriveType.Fixed)
                    {
                        usedDisk += (drive.TotalSize - drive.AvailableFreeSpace) / (1024 * 1024);
                    }
                }
                return usedDisk;
            }
            catch
            {
                return -1;
            }
        }
    }
}
