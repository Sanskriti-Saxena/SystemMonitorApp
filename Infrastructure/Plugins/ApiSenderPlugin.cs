using Core.Interfaces;
using Core.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Infrastructure.Plugins
{
    /// <summary>
    /// A plugin that sends system metrics to a remote API endpoint using HTTP POST.
    /// </summary>
    public class ApiSenderPlugin : IMonitorPlugin
    {
        private readonly string _apiUrl;
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiSenderPlugin"/> class.
        /// Reads the API URL from configuration.
        /// </summary>
        /// <param name="config">Application configuration containing the API URL.</param>
        public ApiSenderPlugin(IConfiguration config)
        {
            _apiUrl = config["ApiSettings:Url"];
            Console.WriteLine($"[ApiSenderPlugin] Loaded ApiUrl: {_apiUrl}");

            _httpClient = new HttpClient();

            // Basic URL validation and logging
            if (string.IsNullOrWhiteSpace(_apiUrl))
            {
                Console.WriteLine("API URL is missing or invalid.");
            }
            else if (!Uri.IsWellFormedUriString(_apiUrl, UriKind.Absolute))
            {
                Console.WriteLine("Invalid URL format: " + _apiUrl);
            }
        }

        /// <summary>
        /// Sends the system metrics to the configured API as a JSON payload.
        /// </summary>
        /// <param name="metrics">The system metrics to send.</param>
        public async Task ExecuteAsync(SystemMetrics metrics)
        {
            try
            {

                var json = JsonSerializer.Serialize(new
                {
                    cpu = metrics.CpuUsage,
                    ram_used = metrics.RamUsedMB,
                    disk_used = metrics.DiskUsedMB
                });

                var content = new StringContent(json, Encoding.UTF8, "application/json");

                // Send POST request to API
                var response = await _httpClient.PostAsync(_apiUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[ApiSenderPlugin] Failed to post: {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ApiSenderPlugin] Error: {ex.Message}");
            }
        }
    }
}
