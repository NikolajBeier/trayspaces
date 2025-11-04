using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using TrayIcons;
using WindowEvents;
using WorkspaceTrayManager.Interfaces;
using TraySpaces.Interfaces;
using TraySpaces.Features.Workspaces;
using TraySpaces.Features.WindowEvents;
using System.Runtime.InteropServices;
using TraySpaces.Features.EventHub;
using TraySpaces;

namespace trayspaces;

public class Startup
{
  [STAThread]
  static async Task Main(string[] args)
  {
    using IHost host = Host.CreateDefaultBuilder(args)
      
    .ConfigureServices((context, services) =>
    {
        var env = context.HostingEnvironment;
        if (env.IsDevelopment())
            AllocConsole();
      services.AddSingleton<IEventBus, EventBus>();
      services.AddSingleton<ITrayIconHandler, TrayIconHandler>();
        services.AddSingleton<IWorkspaceHandler, WorkspaceHandler>();
        services.AddTransient<IEventParser, WindowEventParser>();


        services.AddSingleton<AppLifetimeManager>();

      services.AddHostedService<WindowEventHandler>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddConsole();
        logging.SetMinimumLevel(LogLevel.Debug);
    })
    .Build();

        _ = host.RunAsync();

        host.Services.GetRequiredService<AppLifetimeManager>();

        Application.Run(new ApplicationContext());

        host.StopAsync().GetAwaiter().GetResult();

        var env = host.Services.GetRequiredService<IHostEnvironment>();
        if(env.IsDevelopment())
            FreeConsole();
        Environment.Exit(0);
  }

    [DllImport("kernel32.dll")]
    private static extern bool AllocConsole();

    [DllImport("kernel32.dll")]
    private static extern bool FreeConsole();
}
