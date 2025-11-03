using YamlDotNet.Serialization.NodeTypeResolvers;

namespace TraySpaces.Shared.Models;

public abstract record Event
{
    public DateTime EventDateTime { get; init; } = DateTime.UtcNow;
}

# region GlazeWM CLI Events

public record WorkspaceActivatedEvent : Event
{
    public required Guid ActivatedWorkspaceGuid { get; init; }
    public required int ActivatedWorkspaceIndex { get; init; }
    public required bool IsDisplayed { get; init; }
    public required bool HasFocus { get; init; }
}

public record WorkspaceDeactivatedEvent : Event
{
    public required int DeactivatedWorkspaceIndex { get; init; }
    public required Guid DeactivatedWorkspaceGuid { get; init; }
}

public record FocusChangedEvent : Event
{
    public required Guid FocusedWorkspaceGuid { get; init; }
    public required bool HasFocus { get; init; }
}

public record WindowManagedEvent : Event
{

}

public record FocusedContainerMovedEvent : Event
{

}

public record WorkspacesStateEvent : Event
{
    public required Workspace[] Workspaces { get; init; }
}

public record FocusWorkspaceEvent : Event
{
    public required int Index { get; init; }
}

public record InitializeWorkspacesEvent : Event;

# endregion

# region Tray Icon Events

public record UpdateFocusedTrayIconEvent : Event
{
    public required int FocusedtrayIconIndex { get; init; }
    public required bool IsFocused { get; init; }
}

public record UpdateTrayIconVisibilityEvent : Event
{
    public required int Index { get; init; }
    public required bool Visible { get; init; }
}

# endregion

# region Application Events

public record ShutdownApplicationEvent : Event
{
    public int ErrorCode { get; init; } = 0;
}

# endregion
