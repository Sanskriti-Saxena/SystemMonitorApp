using Core.Models;
using System.Threading.Tasks;

namespace Core.Interfaces
{
    /// <summary>
    /// Represents a plugin that can respond to system monitoring events.
    /// Implementations can send data to APIs, log to files, send notifications, etc.
    /// </summary>

    public interface IMonitorPlugin
    {
        /// <summary>
        /// Executes plugin-specific logic in response to new system metrics.
        /// </summary>
        /// <param name="metrics">The collected system metrics (CPU, RAM, Disk).</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ExecuteAsync(SystemMetrics metrics);
    }
}
