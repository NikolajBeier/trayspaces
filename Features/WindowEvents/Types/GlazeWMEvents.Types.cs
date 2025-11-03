using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace TraySpaces.Features.WindowEvents.Types
{
    public class WorkspaceRequest
    {
        public required bool Success { get; init; }
        public required WorkspaceRequestData Data { get; init; }
    }

    public class WorkspaceRequestData
    {
        public required WorkspaceData[] Workspaces { get; init; }
    }

    public class WMEvent
    {
        public required bool Success { get; init; }
        public required IEventData? Data { get; init; }
    }

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "eventType")]
    [JsonDerivedType(typeof(FocusChangedEventData), typeDiscriminator: "focus_changed")]
    [JsonDerivedType(typeof(WorkspaceActivatedEventData), typeDiscriminator: "workspace_activated")]
    [JsonDerivedType(typeof(WorkspaceDeactivatedEventData), typeDiscriminator: "workspace_deactivated")]
    [JsonDerivedType(typeof(WindowManagedEventData), typeDiscriminator: "window_managed")]
    [JsonDerivedType(typeof(FocusedContainerMovedEventData), typeDiscriminator: "focused_container_moved")]
    public abstract class IEventData
    {
        [JsonIgnore]
        public abstract EventType EventType { get; }
    };

    public class FocusChangedEventData : IEventData
    {
        public override EventType EventType => EventType.focus_changed;
        public required IFocusedContainer FocusedContainer { get; init; }
    }

    [JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
    [JsonDerivedType(typeof(FocusedWindowContainerData), typeDiscriminator: "window")]
    [JsonDerivedType(typeof(FocusedWorkspaceContainerData), typeDiscriminator: "workspace")]
    public abstract class IFocusedContainer
    {
        [JsonIgnore]
        public abstract FocusedContainerType Type { get; }
    }

    public class FocusedWindowContainerData : IFocusedContainer
    {
        public override FocusedContainerType Type => FocusedContainerType.window;
        public required Guid Id { get; init; }
        public required Guid ParentId { get; init; }
        public required bool HasFocus { get; init; }
    }

    public class FocusedWorkspaceContainerData : IFocusedContainer
    {
        public override FocusedContainerType Type => FocusedContainerType.workspace;
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required bool HasFocus { get; init; }
        public required bool IsDisplayed { get; init; }
        public int Index => int.Parse(Name);
    }

    public class WorkspaceDeactivatedEventData : IEventData
    {
        public required Guid DeactivatedId { get; init; }
        public required string DeactivatedName { get; init; }
        public override EventType EventType => EventType.workspace_deactivated;
        public int Index => int.Parse(DeactivatedName);
    }

    public class WorkspaceActivatedEventData : IEventData
    {
        public override EventType EventType => EventType.workspace_activated;
        public required WorkspaceData ActivatedWorkspace { get; init; }
    }

    public class WorkspaceData
    {
        public required Guid Id { get; init; }
        public required string Name { get; init; }
        public required Guid ParentId { get; init; }
        public required bool HasFocus { get; init; }
        public required bool IsDisplayed { get; init; }
        public int Index => int.Parse(Name);
    }

    public class WindowManagedEventData : IEventData
    {
        public override EventType EventType => EventType.window_managed;
    }

    public class FocusedContainerMovedEventData : IEventData
    {
        public override EventType EventType => EventType.focused_container_moved;
        public required IFocusedContainer FocusedContainer { get; init; }

    }


    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum EventType
    {
        workspace_activated,
        workspace_deactivated,
        focus_changed,
        window_managed,
        focused_container_moved
    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum FocusedContainerType
    {
        workspace,
        window
    }
}
