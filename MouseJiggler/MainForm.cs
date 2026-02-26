#region header

// MouseJiggler - MainForm.cs
// 
// Created by: Alistair J R Young (avatar) at 2021/01/24 1:57 AM.
// Updates by: Dimitris Panokostas (midwan)

#endregion

#region using

using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ArkaneSystems.MouseJiggler.Properties;

#endregion

namespace ArkaneSystems.MouseJiggler;

public partial class MainForm : Form
{
    #region Tray hotkey

    private const int WmHotkey = 0x0312;
    private const int TrayHotkeyId = 1;
    private const uint ModControl = 0x0002;
    private const uint ModShift = 0x0004;
    private const uint VkT = 0x54; // 'T'

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    #endregion

    #region Exclude from screen capture

    private const uint WdaNone = 0x00000000;
    private const uint WdaExcludeFromCapture = 0x00000011;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

    private void ApplyExcludeFromCapture()
    {
        if (Handle == IntPtr.Zero) return;
        SetWindowDisplayAffinity(Handle, ExcludeFromCapture ? WdaExcludeFromCapture : WdaNone);
    }

    #endregion
    /// <summary>
    ///     Constructor for use by the form designer.
    /// </summary>
    public MainForm()
        : this(false, false, false, 1)
    {
    }

    public MainForm(bool jiggleOnStartup, bool minimizeOnStartup, bool zenJiggleEnabled, int jigglePeriod)
    {
        InitializeComponent();

        // Jiggling on startup?
        JiggleOnStartup = jiggleOnStartup;

        // Set settings properties
        // We do this by setting the controls, and letting them set the properties.

        cbMinimize.Checked = minimizeOnStartup;
        cbZen.Checked = zenJiggleEnabled;
        cbKeyboard.Checked = Settings.Default.SimulateKeyboard;
        cbExcludeFromCapture.Checked = Settings.Default.ExcludeFromCapture;
        ExcludeFromCapture = Settings.Default.ExcludeFromCapture;

        // Validate jigglePeriod before setting it
        if (jigglePeriod >= tbPeriod.Minimum && jigglePeriod <= tbPeriod.Maximum)
            tbPeriod.Value = jigglePeriod;
        else
            tbPeriod.Value = tbPeriod.Minimum;
        JigglePeriod = jigglePeriod;

        int kbPeriod = Settings.Default.KeyboardInterval;
        if (kbPeriod >= tbKeyboardPeriod.Minimum && kbPeriod <= tbKeyboardPeriod.Maximum)
            tbKeyboardPeriod.Value = kbPeriod;
        else
            tbKeyboardPeriod.Value = tbKeyboardPeriod.Minimum;
        KeyboardInterval = tbKeyboardPeriod.Value;

        // Component initial setting
        trayMenu.Items[1].Visible = !cbJiggling.Checked;
        trayMenu.Items[2].Visible = cbJiggling.Checked;
    }

    public bool JiggleOnStartup { get; }

    private void MainForm_Load(object sender, EventArgs e)
    {
        if (JiggleOnStartup)
            cbJiggling.Checked = true;
    }

    private void UpdateNotificationAreaText()
    {
        string status;
        if (!cbJiggling.Checked)
            status = @"Not jiggling the mouse.";
        else
        {
            var ww = ZenJiggleEnabled ? "with" : "without";
            var kb = SimulateKeyboard ? $", kb every ~{KeyboardInterval} s" : "";
            status = $@"Jiggling mouse every {JigglePeriod} s, {ww} Zen{kb}.";
        }
        niTray.Text = $@"{status}  Ctrl+Shift+T: show/hide.";
    }

    private void cmdAbout_Click(object sender, EventArgs e)
    {
        new AboutBox().ShowDialog(this);
    }

    private void trayMenu_ClickOpen(object sender, EventArgs e)
    {
        niTray_DoubleClick(sender, e);
    }

    private void trayMenu_ClickExit(object sender, EventArgs e)
    {
        Application.Exit();
    }

    private void trayMenu_ClickStartJuggling(object sender, EventArgs e)
    {
        cbJiggling.Checked = true;
        UpdateNotificationAreaText();
    }

    private void trayMenu_ClickStopJuggling(object sender, EventArgs e)
    {
        cbJiggling.Checked = false;
        UpdateNotificationAreaText();
    }

    #region Property synchronization

    private void cbSettings_CheckedChanged(object sender, EventArgs e)
    {
        panelSettings.Visible = cbSettings.Checked;
    }

    private void cbMinimize_CheckedChanged(object sender, EventArgs e)
    {
        MinimizeOnStartup = cbMinimize.Checked;
    }

    private void cbExcludeFromCapture_CheckedChanged(object sender, EventArgs e)
    {
        ExcludeFromCapture = cbExcludeFromCapture.Checked;
    }

    private void cbZen_CheckedChanged(object sender, EventArgs e)
    {
        ZenJiggleEnabled = cbZen.Checked;
    }

    private void tbPeriod_ValueChanged(object sender, EventArgs e)
    {
        JigglePeriod = tbPeriod.Value;
    }

    private void nudJigglePeriod_ValueChanged(object sender, EventArgs e)
    {
        if (nudJigglePeriod != null)
            JigglePeriod = (int)nudJigglePeriod.Value;
    }

    private void nudKeyboardPeriod_ValueChanged(object sender, EventArgs e)
    {
        if (nudKeyboardPeriod != null)
            KeyboardInterval = (int)nudKeyboardPeriod.Value;
    }

    #endregion Property synchronization

    #region Do the Jiggle!

    private void cbJiggling_CheckedChanged(object sender, EventArgs e)
    {
        bool running = cbJiggling.Checked;
        jiggleTimer.Enabled = running;
        if (running && SimulateKeyboard)
            StartKeyboardTimer();
        else
            keyboardTimer.Enabled = false;
        UpdateTrayMenu();
    }

    private void UpdateTrayMenu()
    {
        trayMenu.Items[1].Visible = !cbJiggling.Checked;
        trayMenu.Items[2].Visible = cbJiggling.Checked;
    }

    private void jiggleTimer_Tick(object sender, EventArgs e)
    {
        if (ZenJiggleEnabled)
            Helpers.Jiggle(0);
        else
            Helpers.JiggleLifelike();

        // Reschedule with jitter so the next jiggle isn't exactly on the clock
        int nextSeconds = Helpers.GetJitteredIntervalSeconds(JigglePeriod);
        jiggleTimer.Interval = Math.Max(1000, nextSeconds * 1000);
    }

    private void StartKeyboardTimer()
    {
        int seconds = Helpers.GetJitteredIntervalSeconds(KeyboardInterval);
        keyboardTimer.Interval = Math.Max(1000, seconds * 1000);
        keyboardTimer.Enabled = true;
    }

    private void keyboardTimer_Tick(object sender, EventArgs e)
    {
        Helpers.SendKeyboardActivity();
        if (lbLastKeyboard != null)
            lbLastKeyboard.Text = $@"Last key: {DateTime.Now:HH:mm:ss}";
        // Reschedule with jitter so interval isn't perfectly regular
        int seconds = Helpers.GetJitteredIntervalSeconds(KeyboardInterval);
        keyboardTimer.Interval = Math.Max(1000, seconds * 1000);
    }

    private void cbKeyboard_CheckedChanged(object sender, EventArgs e)
    {
        SimulateKeyboard = cbKeyboard.Checked;
        if (cbJiggling.Checked && SimulateKeyboard)
            StartKeyboardTimer();
        else if (!SimulateKeyboard)
            keyboardTimer.Enabled = false;
        UpdateNotificationAreaText();
    }

    private void tbKeyboardPeriod_ValueChanged(object sender, EventArgs e)
    {
        KeyboardInterval = tbKeyboardPeriod.Value;
    }

    #endregion Do the Jiggle!

    #region Minimize and restore

    private void cmdTrayify_Click(object sender, EventArgs e)
    {
        MinimizeToTray();
    }

    private void niTray_DoubleClick(object sender, EventArgs e)
    {
        RestoreFromTray();
    }

    private void MinimizeToTray()
    {
        // Minimize first so the window leaves the taskbar/foreground, then hide fully
        WindowState = FormWindowState.Minimized;
        ShowInTaskbar = false;
        niTray.Visible = true;
        Visible = false;

        UpdateNotificationAreaText();
    }

    private void RestoreFromTray()
    {
        Visible = true;
        ShowInTaskbar = true;
        niTray.Visible = false;
        WindowState = FormWindowState.Normal;
        Activate();
    }

    private void ToggleTrayWithHotkey()
    {
        if (Visible)
            MinimizeToTray();
        else
            RestoreFromTray();
    }

    #endregion Minimize and restore

    #region Tray hotkey (minimize/restore)

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        if (Handle != IntPtr.Zero)
        {
            RegisterHotKey(Handle, TrayHotkeyId, ModControl | ModShift, VkT);
            ApplyExcludeFromCapture();
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        if (Handle != IntPtr.Zero)
            UnregisterHotKey(Handle, TrayHotkeyId);
        base.OnHandleDestroyed(e);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey && m.WParam == (IntPtr)TrayHotkeyId)
        {
            // Defer so the hotkey message is fully processed before we change visibility
            BeginInvoke(ToggleTrayWithHotkey);
            return;
        }
        base.WndProc(ref m);
    }

    #endregion

    #region Settings property backing fields

    private int _jigglePeriod;

    private bool _minimizeOnStartup;

    private bool _zenJiggleEnabled;

    private bool _simulateKeyboard;

    private int _keyboardInterval;

    private bool _excludeFromCapture;

    #endregion Settings property backing fields

    #region Settings properties

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]

    public bool MinimizeOnStartup
    {
        get => _minimizeOnStartup;
        set
        {
            _minimizeOnStartup = value;
            Settings.Default.MinimizeOnStartup = value;
            Settings.Default.Save();
            OnPropertyChanged(nameof(MinimizeOnStartup));
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ExcludeFromCapture
    {
        get => _excludeFromCapture;
        set
        {
            _excludeFromCapture = value;
            Settings.Default.ExcludeFromCapture = value;
            Settings.Default.Save();
            ApplyExcludeFromCapture();
            OnPropertyChanged(nameof(ExcludeFromCapture));
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]

    public bool ZenJiggleEnabled
    {
        get => _zenJiggleEnabled;
        set
        {
            _zenJiggleEnabled = value;
            Settings.Default.ZenJiggle = value;
            Settings.Default.Save();
            OnPropertyChanged(nameof(ZenJiggleEnabled));
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]

    public int JigglePeriod
    {
        get => _jigglePeriod;
        set
        {
            int clamped = Math.Clamp(value, 1, 10800);
            _jigglePeriod = clamped;
            Settings.Default.JigglePeriod = clamped;
            Settings.Default.Save();

            jiggleTimer.Interval = clamped * 1000;
            if (tbPeriod != null)
                tbPeriod.Value = clamped;
            if (nudJigglePeriod != null)
                nudJigglePeriod.Value = clamped;
            OnPropertyChanged(nameof(JigglePeriod));
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool SimulateKeyboard
    {
        get => _simulateKeyboard;
        set
        {
            _simulateKeyboard = value;
            Settings.Default.SimulateKeyboard = value;
            Settings.Default.Save();
            OnPropertyChanged(nameof(SimulateKeyboard));
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int KeyboardInterval
    {
        get => _keyboardInterval;
        set
        {
            int clamped = Math.Clamp(value, 15, 300);
            _keyboardInterval = clamped;
            Settings.Default.KeyboardInterval = clamped;
            Settings.Default.Save();

            if (tbKeyboardPeriod != null)
                tbKeyboardPeriod.Value = clamped;
            if (nudKeyboardPeriod != null)
                nudKeyboardPeriod.Value = clamped;
            OnPropertyChanged(nameof(KeyboardInterval));
        }
    }

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    #endregion Settings properties

    #region Minimize on start

    private bool _firstShown = true;

    private void MainForm_Shown(object sender, EventArgs e)
    {
        if (_firstShown && MinimizeOnStartup)
            MinimizeToTray();

        _firstShown = false;
    }

    #endregion
}