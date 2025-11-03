    public class TraySlot
    {
        public required NotifyIcon TrayIcon { get; init; }
        public bool IsFocused { get; set; } = false;
    }

    public class Workspace
    {
        public required Guid Id { get; set; }
        public required int Index { get; set; }
        public required bool HasFocus { get; set; }
        public required bool IsDisplayed { get; set; }
    }