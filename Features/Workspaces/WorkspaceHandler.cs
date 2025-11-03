using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using TraySpaces.Interfaces;
using TraySpaces.Shared.Models;
using WorkspaceTrayManager.Interfaces;

namespace TraySpaces.Features.Workspaces
{
    internal class WorkspaceHandler : IWorkspaceHandler
    {
        private readonly ILogger<WorkspaceHandler> _logger;
        private readonly IEventBus _eventBus;

        private readonly Dictionary<int, Workspace>  _workspaces = [];

        public WorkspaceHandler(IEventBus eventBus, ILogger<WorkspaceHandler> logger) {
            _eventBus = eventBus;
            _logger = logger;

            _eventBus.Subscribe<WorkspaceActivatedEvent>(AddWorkspace);
            _eventBus.Subscribe<WorkspaceDeactivatedEvent>(RemoveWorkspace);
            _eventBus.Subscribe<FocusChangedEvent>(FocusChanged);
            _eventBus.Subscribe<FocusWorkspaceEvent>(FocusWorkspace);

            _logger.LogInformation("[Workspace] initializing");
        }

        private void AddWorkspace(WorkspaceActivatedEvent @event)
        {
            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug("[Workspace] New workspace: {Index}", @event.ActivatedWorkspaceIndex);

            if(_workspaces.TryGetValue(@event.ActivatedWorkspaceIndex, out _))
            {
                _workspaces[@event.ActivatedWorkspaceIndex].HasFocus = @event.HasFocus;
                _workspaces[@event.ActivatedWorkspaceIndex].IsDisplayed = @event.IsDisplayed;
            } else
            {
                _workspaces.Add(@event.ActivatedWorkspaceIndex, new Workspace
                {
                    Id = @event.ActivatedWorkspaceGuid,
                    Index = @event.ActivatedWorkspaceIndex,
                    HasFocus = @event.HasFocus,
                    IsDisplayed = @event.IsDisplayed
                });
            }

            _eventBus.Publish(new UpdateTrayIconVisibilityEvent { 
                Index = @event.ActivatedWorkspaceIndex,
                Visible = true
            });
        }

        private void RemoveWorkspace(WorkspaceDeactivatedEvent @event)
        {
            var workspaceIndex = _workspaces.Values.FirstOrDefault(w => w.Id == @event.DeactivatedWorkspaceGuid)?.Index;
            if (!workspaceIndex.HasValue) return;


            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug("[Workspace] Removing workspace: {Index}", workspaceIndex);

            _workspaces.Remove(workspaceIndex.Value);

            _eventBus.Publish(new UpdateTrayIconVisibilityEvent
            {
                Index = @event.DeactivatedWorkspaceIndex,
                Visible = false
            });
        }

        private void FocusChanged(FocusChangedEvent @event)
        {
            var workspace = _workspaces.Values.FirstOrDefault(w => w.Id == @event.FocusedWorkspaceGuid);
            if (workspace == null)
            {
                _logger.LogError("Tried to change focus to non-existing workspace!");
                return;
            }

            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug("[Workspace] Updating focus to workspace: {Index}", workspace.Index);

            _eventBus.Publish(new UpdateFocusedTrayIconEvent
            {
                FocusedtrayIconIndex = workspace.Index,
                IsFocused = @event.HasFocus
            });
        }

        private void FocusWorkspace(FocusWorkspaceEvent @event)
        {

            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = "glazewm",
                Arguments = $"command focus --workspace {@event.Index}",
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            });
        }

        public Dictionary<int, Workspace> GetWorkspaces()
        {
            return _workspaces;
        }

        public Workspace? GetWorkspace(int index)
        {
            return _workspaces.GetValueOrDefault(index);
        }

        public Workspace? GetWorkspace(Guid guid)
        {
            return _workspaces.Values.FirstOrDefault(w => w.Id == guid);
        }
    }
}
