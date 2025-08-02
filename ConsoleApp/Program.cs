using ConsoleApp;
using Core.Interfaces;
using Infrastructure.Monitors;
using Infrastructure.Plugins;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

/// <summary>
/// Entry point of the System Monitor application.
/// It sets up configuration, dependency injection, and the hosted background monitoring service.
/// </summary>
var host = Host.CreateDefaultBuilder(args)

    // Load configuration from AppSettings.json
    .ConfigureAppConfiguration((hostingContext, config) =>
    {
        var env = hostingContext.HostingEnvironment;

        config.SetBasePath(AppContext.BaseDirectory);
        config.AddJsonFile("AppSettings.json", optional: false, reloadOnChange: true);
    })
    // Register dependencies (services, plugins, and system monitor)
    .ConfigureServices((context, services) =>
    {
        IConfiguration config = context.Configuration;

        // Register the system monitor implementation
        services.AddSingleton<ISystemMonitor, SystemMonitor>();
        // Register plugins 
        services.AddSingleton<IMonitorPlugin, FileLoggerPlugin>();
        services.AddSingleton<IMonitorPlugin>(sp => new ApiSenderPlugin(config));

        // Register the hosted monitoring service (background loop)
        services.AddHostedService<MonitorService>();
    })
    

    .Build();
// Run the host, which starts the monitoring service
await host.RunAsync();
