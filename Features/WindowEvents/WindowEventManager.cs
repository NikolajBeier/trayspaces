using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;
using TraySpaces.Features.WindowEvents.Types;
using TraySpaces.Interfaces;
using TraySpaces.Shared.Models;
using WorkspaceTrayManager.Interfaces;

namespace WindowEvents;

public class WindowEventHandler : BackgroundService, IWindowEventHandler
{
    private readonly Process _eventSubscriptionProcess;
    
    private readonly ILogger _logger;
    private readonly IEventParser _eventParser;
    private readonly IEventBus _eventBus;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // kør glazewm-proces, lyt på output og publish events
        try
        {
            await Task.Delay(Timeout.Infinite, stoppingToken);
        } catch (TaskCanceledException) {
            // Do nothing
            _eventSubscriptionProcess.Kill();
        }
    }

    public WindowEventHandler(IEventParser eventParser, IEventBus eventBus, ILogger<WindowEventHandler> logger)
    {
        _eventParser = eventParser;
        _eventBus = eventBus;
        _logger = logger;

        _logger.LogInformation("[Window] Initializing");

        _eventSubscriptionProcess = new Process
        {
            StartInfo = new ProcessStartInfo()
            {
                FileName = "glazewm",
                Arguments = "sub -e workspace_activated workspace_deactivated focus_changed window_managed focused_container_moved",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            },
            EnableRaisingEvents = true
        };
        _eventSubscriptionProcess.OutputDataReceived += OnOutputRecieved;

        _eventSubscriptionProcess.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrEmpty(e.Data))
                Console.Error.WriteLine($"[GlazeWM Error] {e.Data}");
        };

        if (!_eventSubscriptionProcess.Start())
            throw new InvalidOperationException("Failed to start glazewm process");

        _eventSubscriptionProcess.BeginOutputReadLine();
        _eventBus.Subscribe<InitializeWorkspacesEvent>((_) => InitializeWorkspaces());

        InitializeWorkspaces();
    }

    private void OnOutputRecieved(object? sender, DataReceivedEventArgs e)
    {
        if (e.Data == null) return;
        if(_logger.IsEnabled(LogLevel.Trace))
            _logger.LogTrace("[Event]: New Event\n{Data}", e.Data);
        _eventParser.ParseEvent(e.Data);
    }
    
    private void InitializeWorkspaces()
    {
        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = "glazewm",
            Arguments = "query workspaces",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        });

        var json = (process?.StandardOutput.ReadToEnd()) ?? throw new NullReferenceException("Could not read initial workspaces");
        var workspaceRoot =
            JsonSerializer.Deserialize<WorkspaceRequest>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? throw new JsonException("Unable to parse initial workspaces from query");
        if (!workspaceRoot.Success)
            throw new InvalidOperationException("Querying workspaces was not successful!");
        foreach (var ws in workspaceRoot.Data.Workspaces)
        {
            _eventBus.Publish(new WorkspaceActivatedEvent
            {
                ActivatedWorkspaceGuid = ws.Id,
                ActivatedWorkspaceIndex = int.Parse(ws.Name),
                HasFocus = ws.HasFocus,
                IsDisplayed = ws.IsDisplayed,
            });
            if (ws.HasFocus)
                _eventBus.Publish(new FocusChangedEvent { FocusedWorkspaceGuid = ws.Id, HasFocus = ws.HasFocus });
        }
    }
}
