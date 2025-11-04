namespace TrayIcons;

using Microsoft.Extensions.Logging;
using System.Runtime.InteropServices;
using TraySpaces.Interfaces;
using TraySpaces.Shared.Models;
using WorkspaceTrayManager.Interfaces;

public class TrayIconHandler : ITrayIconHandler
{
    private readonly ILogger<TrayIconHandler> _logger;
    private readonly IEventBus _eventBus;
    private readonly IWorkspaceHandler _handler;
    private readonly Dictionary<int, TraySlot> TraySlots;
    private readonly NotifyIcon TrayIcon = new()
    {
        Icon = TraySpaces.Properties.Resources.TraySpacesIcon,
        Visible = true,
    };
    private bool _allVisible = false;

    public TrayIconHandler(IEventBus eventbus, IWorkspaceHandler workspaceHandler, ILogger<TrayIconHandler> logger)
    {
        _logger = logger;
        _eventBus = eventbus;
        _handler = workspaceHandler;

        _eventBus.Subscribe<UpdateTrayIconVisibilityEvent>(UpdateTrayIconVisibility);
        _eventBus.Subscribe<UpdateFocusedTrayIconEvent>(UpdateFocusedTrayIcon);

        _logger.LogDebug("[TrayIcons] Initializing");
        TraySlots = new()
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
        InitializeContextMenu();
    }

    private void InitializeContextMenu()
    {
        var showAllIcons = new ToolStripMenuItem
        {
            Text = "Show all icons",
            Checked = false
        };
        showAllIcons.Click += (_, _) =>
        {
            ShowAllIcons();
            showAllIcons.Checked = _allVisible;
        };

        var reinitialize = new ToolStripMenuItem
        {
            Text = "Reinitialize Workspaces",
        };
        reinitialize.Click += (_, _) =>
        {
            _eventBus.Publish(new InitializeWorkspacesEvent());
        };

        var exit = new ToolStripMenuItem
        {
            Text = "Exit"
        };
        exit.Click += (_, _) =>
        {
            _eventBus.Publish(new ShutdownApplicationEvent());
            // Just env exit for now.
            Environment.Exit(0);
        };
        
        var menu = new ContextMenuStrip
        {
            
        };
        menu.Items.AddRange([
            reinitialize,
            showAllIcons,
            new ToolStripSeparator(),
            exit
        ]);
        TrayIcon.ContextMenuStrip = menu;
    }



    private void UpdateFocusedTrayIcon(UpdateFocusedTrayIconEvent @event)
    {

        foreach (var focusedTraySlot in TraySlots.Where(t => t.Value.IsFocused).Select(t => t.Key))
        {
            TraySlots[focusedTraySlot].IsFocused = false;
            TraySlots[focusedTraySlot].TrayIcon.Icon = CreateNumberIcon(focusedTraySlot, false);
            TraySlots[focusedTraySlot].TrayIcon.Text = $"GlazeWM Workspace {focusedTraySlot} (Inactive)";
        }

        if (TraySlots[@event.FocusedtrayIconIndex].IsFocused) return;

        if (_logger.IsEnabled(LogLevel.Debug))
            _logger.LogDebug("[TrayIcons] Updated icon for {Index}", @event.FocusedtrayIconIndex);

        TraySlots[@event.FocusedtrayIconIndex].TrayIcon.Icon = CreateNumberIcon(@event.FocusedtrayIconIndex, @event.IsFocused);
        TraySlots[@event.FocusedtrayIconIndex].IsFocused = @event.IsFocused;
        TraySlots[@event.FocusedtrayIconIndex].TrayIcon.Text = $"GlazeWM Workspace {@event.FocusedtrayIconIndex}";


    }

    private void UpdateTrayIconVisibility(UpdateTrayIconVisibilityEvent @event)
    {
        if (_allVisible) return;
        if(_logger.IsEnabled(LogLevel.Debug))
            _logger.LogDebug("[TrayIcons] Updating visiblity for {Index} to {IsVisible}", @event.Index, @event.Visible);
        TraySlots[@event.Index].TrayIcon.Visible = @event.Visible;
    }

  public NotifyIcon CreateTrayIcon(int index, bool isFocused = false, bool isVisible = false)
  {
    var icon = new NotifyIcon
    {
      Icon = CreateNumberIcon(index, isFocused),
      Text = $"GlazeWM Workspace {index}{(!isFocused ? " (Inactive)" : string.Empty)}",
      Visible = isVisible
    };
        icon.MouseClick += (_, e) =>
        {
            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug("[TrayIcons] Clicked Tray Icon {Index}", index);
            if (e.Button == MouseButtons.Left)
                _eventBus.Publish(new FocusWorkspaceEvent { Index = index });
        };
        return icon;
  }

  public static Icon CreateNumberIcon(int index, bool isFocused = false)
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
      g.DrawString(index.ToString(), font, brush, new RectangleF(0, 0, bmp.Width, bmp.Height), format);
    }

    var hIcon = bmp.GetHicon();
    var icon = Icon.FromHandle(hIcon).Clone();

    DestroyIcon(hIcon);
    return (Icon)icon;
  }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool DestroyIcon(IntPtr hIcon);

  private void ShowAllIcons()
    {
        _allVisible = !_allVisible;
        foreach (var item in TraySlots.Values)
        {
            item.TrayIcon.Visible = _allVisible;
        }

        if(!_allVisible)
        {
            _eventBus.Publish(new InitializeWorkspacesEvent());
        }
    }
}
