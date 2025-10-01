using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace WorkspaceTrayManager;

abstract class Program
{
    private static readonly Dictionary<int, TraySlot> TraySlots = new()
    {
        { 1, new TraySlot { TrayIcon = CreateTrayIcon(1) } },
        { 2, new TraySlot { TrayIcon = CreateTrayIcon(2) } },
        { 3, new TraySlot { TrayIcon = CreateTrayIcon(3) } },
        { 4, new TraySlot { TrayIcon = CreateTrayIcon(4) } },
        { 5, new TraySlot { TrayIcon = CreateTrayIcon(5) } },
        { 6, new TraySlot { TrayIcon = CreateTrayIcon(6) } },
        { 7, new TraySlot { TrayIcon = CreateTrayIcon(7) } },
        { 8, new TraySlot { TrayIcon = CreateTrayIcon(8) } },
        { 9, new TraySlot { TrayIcon = CreateTrayIcon(9) } },
    };

    [STAThread]
    static void Main()
    {
        InitializeWorkspaces();

        var psi = new ProcessStartInfo()
        {
            FileName = "glazewm",
            Arguments =
                "sub -e workspace_activated workspace_deactivated focus_changed window_managed focused_container_moved",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        var process = Process.Start(psi);

        while (process is { StandardOutput.EndOfStream: false })
        {
            var json = process.StandardOutput.ReadLine();
            if (string.IsNullOrWhiteSpace(json)) continue;
            try
            {
                var root = JsonSerializer.Deserialize<Event>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true, Converters = { new JsonStringEnumConverter() } });

                switch (root?.Data)
                {
                    case WorkspaceActivatedEventData ws:
                        System.Console.WriteLine($"Workspace Activated: {ws.ActivatedWorkspace.Index}");
                        if (TraySlots[ws.ActivatedWorkspace.Index].Workspace?.Id is Guid id && id == ws.ActivatedWorkspace.Id) return;

                        TraySlots[ws.ActivatedWorkspace.Index] = new TraySlot
                        {
                            TrayIcon = TraySlots[ws.ActivatedWorkspace.Index].TrayIcon,
                            Workspace = new Workspace
                            {
                                Id = ws.ActivatedWorkspace.Id,
                                Index = int.Parse(ws.ActivatedWorkspace.Name),
                                HasFocus = ws.ActivatedWorkspace.HasFocus,
                                IsDisplayed = ws.ActivatedWorkspace.IsDisplayed,
                            }
                        };
                        UpdateTrayIconVisibility(ws.ActivatedWorkspace.Index, true);
                        break;
                    case WorkspaceDeactivatedEventData ws:
                        if (TraySlots.Values.FirstOrDefault(w => w.Workspace?.Id == ws.DeactivatedId) is null) return;
                        UpdateTrayIconVisibility(int.Parse(ws.DeactivatedName), false);
                        break;
                    case FocusedContainerMovedEventData ws:
                        int? newFocusIndex;
                        switch (ws.FocusedContainer)
                        {
                            case FocusedWindowContainerData c:
                                var parentWorkspace = TraySlots.Values.FirstOrDefault(w => w.Workspace?.Id == c.ParentId)?.Workspace;
                                if (parentWorkspace is null)
                                    return;
                                newFocusIndex = parentWorkspace.Index;
                                break;
                            case FocusedWorkspaceContainerData c:
                                newFocusIndex = c.Index;
                                break;
                            default:
                                return;
                        }

                        if (newFocusIndex == null)
                            return;

                        UpdateFocusedTrayIcon((int)newFocusIndex);
                        break;
                    case FocusChangedEventData ws:
                        int? newFocusIndex1;
                        switch (ws.FocusedContainer)
                        {
                            case FocusedWindowContainerData c:
                                var parentWorkspace = TraySlots.Values.FirstOrDefault(w => w.Workspace?.Id == c.ParentId)?.Workspace;
                                if (parentWorkspace is null)
                                    return;
                                newFocusIndex1 = parentWorkspace.Index;
                                break;
                            case FocusedWorkspaceContainerData c:
                                newFocusIndex1 = c.Index;
                                break;
                            default:
                                return;
                        }

                        if (newFocusIndex1 == null)
                            return;

                        UpdateFocusedTrayIcon((int)newFocusIndex1);
                        break;
                    default:
                        // Handle unknown event types if necessary
                        break;
                }
                Thread.Sleep(100);
            }
            catch (Exception ex)
            {
                System.Console.WriteLine(json);
                Console.WriteLine($"JSON parse error: {ex.Message}");
            }
        }
        process?.Kill();
        
    }

    private static void UpdateTrayIconVisibility(int index, bool isActive)
    {
        if (!TraySlots.TryGetValue(index, out var ts)) return;
        ts.TrayIcon.Visible = isActive;
        
        if (ts.Workspace is null) return;
        ts.Workspace.IsDisplayed = isActive;
        if(ts.Workspace.IsDisplayed)
            ts.Workspace.HasFocus = false;
    }



    private static void MoveWorkspace(int index)
    {
        var startInfo = new ProcessStartInfo()
        {
            FileName = "glazewm",
            Arguments = $"command focus --workspace {index}",
            UseShellExecute = false,
            CreateNoWindow = true
        };
        Process.Start(startInfo);
    }

    private static void InitializeWorkspaces()
    {
        var process = Process.Start(new ProcessStartInfo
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
            TraySlots[ws.Index] = new TraySlot
            {
                TrayIcon = CreateTrayIcon(ws.Index, ws.HasFocus, true),
                Workspace = new Workspace
                {
                    Id = ws.Id,
                    Index = int.Parse(ws.Name),
                    HasFocus = ws.HasFocus,
                    IsDisplayed = true
                }
            };
            System.Console.WriteLine($"Workspace {ws.Index}: Id={ws.Id}, HasFocus={ws.HasFocus}, IsDisplayed={ws.IsDisplayed}");
        }
    }

    private static void UpdateFocusedTrayIcon(int newFocusIndex)
    {
        var currentWorkspace = TraySlots.Values.FirstOrDefault(w => w.Workspace?.HasFocus == true)?.Workspace
                               ?? throw new InvalidOperationException("No current workspace has focus");

        TraySlots[currentWorkspace.Index].Workspace!.HasFocus = false;
        TraySlots[newFocusIndex].Workspace!.HasFocus = true;

        TraySlots[currentWorkspace.Index].TrayIcon.Icon = CreateNumberIcon(currentWorkspace.Index, false);
        TraySlots[newFocusIndex].TrayIcon.Icon = CreateNumberIcon(newFocusIndex, true);
    }

    private static NotifyIcon CreateTrayIcon(int index, bool isFocused = false, bool isVisible = false)
    {
        var icon = CreateNumberIcon(index, isFocused);
        return new NotifyIcon
        {
            Icon = icon,
            Text = $"GlazeWM Workspace: {index} {(!isFocused ? " (Inactive)" : string.Empty)}",
            Visible = isVisible
        };
    }
public static Icon CreateNumberIcon(int number, bool isFocused = false)
    {
        using var bmp = new Bitmap(16, 16);
        using var g = Graphics.FromImage(bmp);
        g.Clear(Color.Transparent);
        using (var font = new Font("Segoe UI", 18, FontStyle.Bold, GraphicsUnit.Pixel))
        using (Brush brush = new SolidBrush(isFocused ? Color.LimeGreen : Color.White))
        using (var format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.DrawString(number.ToString(), font, brush, new RectangleF(0, 0, bmp.Width, bmp.Height), format);
        }

        var hIcon = bmp.GetHicon();
        return Icon.FromHandle(hIcon);
    }
}