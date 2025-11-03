using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using TraySpaces.Features.WindowEvents.Types;
using TraySpaces.Shared.Models;
using WorkspaceTrayManager.Interfaces;

namespace TraySpaces.Features.WindowEvents
{
    internal class WindowEventParser(IEventBus eventBus) : IEventParser
    {
        private readonly JsonSerializerOptions _options = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters =
            {
                new JsonStringEnumConverter(),
            }
        };
        public void ParseEvent(string stringData)
        {
            var root = JsonSerializer.Deserialize<WMEvent>(stringData, _options);

            switch (root?.Data)
            {
                case WorkspaceActivatedEventData data:
                    eventBus.Publish(new WorkspaceActivatedEvent
                    {
                        ActivatedWorkspaceIndex = data.ActivatedWorkspace.Index,
                        ActivatedWorkspaceGuid = data.ActivatedWorkspace.Id,
                        IsDisplayed = data.ActivatedWorkspace.IsDisplayed,
                        HasFocus = data.ActivatedWorkspace.HasFocus
                    });
                    break;
                case WorkspaceDeactivatedEventData data:
                    eventBus.Publish(new WorkspaceDeactivatedEvent
                    {
                        DeactivatedWorkspaceIndex = data.Index,
                        DeactivatedWorkspaceGuid = data.DeactivatedId
                    });
                    break;
                case FocusedContainerMovedEventData data:
                    switch(data.FocusedContainer)
                    {
                        case FocusedWindowContainerData c:
                            eventBus.Publish(new FocusChangedEvent
                            {
                                FocusedWorkspaceGuid = c.ParentId,
                                HasFocus = c.HasFocus,
                            });
                            break;
                        case FocusedWorkspaceContainerData c:
                            eventBus.Publish(new FocusChangedEvent
                            {
                                FocusedWorkspaceGuid = c.Id,
                                HasFocus = c.HasFocus,
                            });
                            break;
                    }
                    break;
                case FocusChangedEventData data:
                    switch (data.FocusedContainer)
                    {
                        case FocusedWindowContainerData c:
                            eventBus.Publish(new FocusChangedEvent
                            {
                                FocusedWorkspaceGuid = c.ParentId,
                                HasFocus = c.HasFocus,
                            });
                            break;
                        case FocusedWorkspaceContainerData c:
                            eventBus.Publish(new FocusChangedEvent
                            {
                                FocusedWorkspaceGuid = c.Id,
                                HasFocus = c.HasFocus,
                            });
                            break;
                    }
                    break;
            }
        }
    }
}
