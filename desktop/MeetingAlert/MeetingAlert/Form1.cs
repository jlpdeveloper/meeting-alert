using System.Drawing;
using System.Windows.Forms;

namespace MeetingAlert;

public partial class Form1 : Form
{
    private readonly MicActivityMonitor micMonitor;
    private readonly MeetingAlertClient apiClient;
    private readonly NotifyIcon trayIcon;

    public Form1()
    {
        InitializeComponent();

        micMonitor = new MicActivityMonitor();
        apiClient = new MeetingAlertClient();

        trayIcon = new NotifyIcon
        {
            Icon = SystemIcons.Application,
            Text = "Meeting Alert Monitor",
            Visible = true,
            ContextMenuStrip = CreateContextMenu()
        };

        trayIcon.DoubleClick += (s, e) => { ShowForm(); };

        micMonitor.MicActiveChanged += OnMicActiveChanged;

        // Start minimized
        WindowState = FormWindowState.Minimized;
        ShowInTaskbar = false;
        
        // Initial state sync
        SyncWithServer();
        OnMicActiveChanged(micMonitor.IsMicActive);
    }

    private ContextMenuStrip CreateContextMenu()
    {
        var menu = new ContextMenuStrip();
        
        menu.Items.Add("Sync with Server", null, (s, e) => SyncWithServer());
        menu.Items.Add(new ToolStripSeparator());
        
        var manualMenu = new ToolStripMenuItem("Manual Color");
        manualMenu.DropDownItems.Add("Red (Active)", null, (s, e) => SetColor("red"));
        manualMenu.DropDownItems.Add("Green (Available)", null, (s, e) => SetColor("green"));
        manualMenu.DropDownItems.Add("Off", null, (s, e) => SetColor("off"));
        menu.Items.Add(manualMenu);

        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, (s, e) => {
            trayIcon.Visible = false;
            Application.Exit();
        });

        return menu;
    }

    private void OnMicActiveChanged(bool active)
    {
        SetColor(active ? "red" : "green");
    }

    private async void SetColor(string color)
    {
        await apiClient.SetColorAsync(color);
    }

    private async void SyncWithServer()
    {
        var color = await apiClient.GetColorAsync();
        if (color != null)
        {
            trayIcon.ShowBalloonTip(3000, "Synced", $"Server status: {color}", ToolTipIcon.Info);
        }
        else
        {
            trayIcon.ShowBalloonTip(3000, "Sync Failed", "Could not connect to server.", ToolTipIcon.Error);
        }
    }

    private void ShowForm()
    {
        Show();
        WindowState = FormWindowState.Normal;
        ShowInTaskbar = true;
        BringToFront();
    }

    protected override void OnResize(EventArgs e)
    {
        if (WindowState == FormWindowState.Minimized)
        {
            Hide();
            ShowInTaskbar = false;
        }
        base.OnResize(e);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            WindowState = FormWindowState.Minimized;
        }
        else
        {
            trayIcon.Dispose();
            micMonitor.Dispose();
            apiClient.Dispose();
        }
        base.OnFormClosing(e);
    }
}