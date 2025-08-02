namespace Core.Models
{
    /// <summary>
    /// Represents the system resource usage metrics at a given moment.
    /// </summary>
    public class SystemMetrics
    {
        /// <summary>
        /// Gets or sets the CPU usage percentage.
        /// </summary>
        public float CpuUsage { get; set; }
        /// <summary>
        /// Gets or sets the amount of used RAM in megabytes (MB).
        /// </summary>
        public float RamUsedMB { get; set; }
        /// <summary>
        /// Gets or sets the amount of used disk space in megabytes (MB).
        /// </summary>
        public float DiskUsedMB { get; set; }       
    }
}

