using Core.Models;

namespace Core.Interfaces
{
    /// <summary>
    /// Represents a system monitor that retrieves current system resource usage metrics.
    /// </summary>
    public interface ISystemMonitor
    {
        /// <summary>
        /// Gets the current system metrics such as CPU usage, RAM used, and disk usage.
        /// </summary>
        /// <returns>A <see cref="SystemMetrics"/> object containing the collected data.</returns>
        SystemMetrics GetMetrics();
    }
}

