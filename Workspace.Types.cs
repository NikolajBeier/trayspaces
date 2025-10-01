    public class TraySlot
    {
        public required NotifyIcon TrayIcon { get; init; }
        public Workspace? Workspace { get; set; }
    }

    public class Workspace
    {
        public required Guid Id { get; set; }
        public required int Index { get; set; }
        public required bool HasFocus { get; set; }
        public required bool IsDisplayed { get; set; }
    }