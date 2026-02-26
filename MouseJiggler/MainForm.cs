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

    #region Window hotkey IDs

    private const int HotkeyIdHideShow = 2;
    private const int HotkeyIdTopmost = 3;
    private const int HotkeyIdResizeBigger = 4;
    private const int HotkeyIdResizeSmaller = 5;

    #endregion

    #region Window actions (P/Invoke)

    private const int SwHide = 0;
    private const int SwShow = 5;
    private static readonly IntPtr HwndTopmost = new(-1);
    private static readonly IntPtr HwndNotopmost = new(-2);
    private const uint SwpNomove = 0x0002;
    private const uint SwpNosize = 0x0001;
    private const int GwlExstyle = -20;
    private const int WsExTopmost = 0x00000008;
    private const int ResizeStep = 50;

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll")]
    private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

    [DllImport("user32.dll")]
    private static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [ComImport]
    [Guid("a5cd92ff-29be-454c-8d04-d82879fb3f1b")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IVirtualDesktopManager
    {
        [PreserveSig]
        int IsWindowOnCurrentVirtualDesktop(IntPtr topLevelWindow, out int onCurrentDesktop);

        [PreserveSig]
        int GetWindowDesktopId(IntPtr topLevelWindow, out Guid desktopId);

        [PreserveSig]
        int MoveWindowToDesktop(IntPtr topLevelWindow, [In] ref Guid desktopId);
    }

    [ComImport]
    [Guid("aa509086-5ca9-4c25-8f95-589d3c07b48a")]
    private class CVirtualDesktopManager
    {
    }

    private IntPtr _hiddenWindow = IntPtr.Zero;
    private int _predefinedTextCharIndex;
    private readonly System.Collections.Generic.List<IntPtr> _otherWindowsList = new();

    private bool EnumWindowsCallback(IntPtr hWnd, IntPtr lParam)
    {
        if (hWnd == IntPtr.Zero || hWnd == Handle) return true;
        if (IsWindowVisible(hWnd))
            _otherWindowsList.Add(hWnd);
        return true;
    }

    private System.Collections.Generic.List<IntPtr> GetOtherVisibleWindows()
    {
        _otherWindowsList.Clear();
        EnumWindows(EnumWindowsCallback, IntPtr.Zero);
        FilterToCurrentVirtualDesktop();
        return _otherWindowsList;
    }

    /// <summary>Keeps only windows on the current virtual desktop (Windows 10+). On Windows 7/8 the API is absent; we keep the full list and do not throw.</summary>
    private void FilterToCurrentVirtualDesktop()
    {
        if (_otherWindowsList.Count == 0) return;
        try
        {
            var vdm = (IVirtualDesktopManager)new CVirtualDesktopManager();
            var filtered = new System.Collections.Generic.List<IntPtr>();
            foreach (IntPtr hwnd in _otherWindowsList)
            {
                if (vdm.IsWindowOnCurrentVirtualDesktop(hwnd, out int onCurrent) >= 0 && onCurrent != 0)
                    filtered.Add(hwnd);
            }
            _otherWindowsList.Clear();
            _otherWindowsList.AddRange(filtered);
        }
        catch (COMException)
        {
            // Virtual Desktop API not available (Windows 7, 8, or Server without feature); use full list
        }
        catch
        {
            // Any other failure (e.g. API changed); use full list so we never throw on older systems
        }
    }

    private void ApplyJigglingWindowState()
    {
        if (Handle == IntPtr.Zero) return;
        bool jiggling = cbJiggling != null && cbJiggling.Checked;
        bool exclude = jiggling || ExcludeFromCapture;
        SetWindowDisplayAffinity(Handle, exclude ? WdaExcludeFromCapture : WdaNone);
        bool topmost = jiggling && SimulateKeyboard;
        SetWindowPos(Handle, topmost ? HwndTopmost : HwndNotopmost, 0, 0, 0, 0, SwpNomove | SwpNosize);
    }

    private void HotkeyActionHideShow()
    {
        if (_hiddenWindow != IntPtr.Zero)
        {
            ShowWindow(_hiddenWindow, SwShow);
            SetWindowPos(_hiddenWindow, IntPtr.Zero, 0, 0, 0, 0, SwpNomove | SwpNosize);
            _hiddenWindow = IntPtr.Zero;
        }
        else
        {
            IntPtr hwnd = GetForegroundWindow();
            if (hwnd != IntPtr.Zero && hwnd != Handle)
            {
                ShowWindow(hwnd, SwHide);
                _hiddenWindow = hwnd;
            }
        }
    }

    private void HotkeyActionToggleTopmost()
    {
        IntPtr hwnd = GetForegroundWindow();
        if (hwnd == IntPtr.Zero) return;
        bool isTopmost = (GetWindowLong(hwnd, GwlExstyle) & WsExTopmost) != 0;
        SetWindowPos(hwnd, isTopmost ? HwndNotopmost : HwndTopmost, 0, 0, 0, 0, SwpNomove | SwpNosize);
    }

    private void HotkeyActionResize(bool bigger)
    {
        IntPtr hwnd = GetForegroundWindow();
        if (hwnd == IntPtr.Zero) return;
        if (!GetWindowRect(hwnd, out RECT r)) return;
        int w = r.Right - r.Left;
        int h = r.Bottom - r.Top;
        int delta = bigger ? ResizeStep : -ResizeStep;
        w = Math.Max(100, w + delta);
        h = Math.Max(80, h + delta);
        SetWindowPos(hwnd, IntPtr.Zero, r.Left, r.Top, w, h, 0);
    }

    #endregion

    #region Exclude from screen capture

    private const uint WdaNone = 0x00000000;
    private const uint WdaExcludeFromCapture = 0x00000011;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

    private void ApplyExcludeFromCapture()
    {
        ApplyJigglingWindowState();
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
        cbKeyboardPredefinedText.Checked = Settings.Default.KeyboardUsePredefinedText;
        txtKeyboardPredefinedText.Text = Settings.Default.KeyboardPredefinedText ?? "";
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

        cbTrayHotkeyEnabled.Checked = Settings.Default.TrayHotkeyEnabled;
        cbHotkeyHideEnabled.Checked = Settings.Default.HotkeyHideEnabled;
        cbHotkeyTopmostEnabled.Checked = Settings.Default.HotkeyTopmostEnabled;
        cbHotkeyResizeBiggerEnabled.Checked = Settings.Default.HotkeyResizeBiggerEnabled;
        cbHotkeyResizeSmallerEnabled.Checked = Settings.Default.HotkeyResizeSmallerEnabled;

        // Component initial setting
        trayMenu.Items[1].Visible = !cbJiggling.Checked;
        trayMenu.Items[2].Visible = cbJiggling.Checked;
    }

    public bool JiggleOnStartup { get; }

    private void MainForm_Load(object sender, EventArgs e)
    {
        if (JiggleOnStartup)
            cbJiggling.Checked = true;
        RefreshHotkeyLabels();
    }

    private void UpdateNotificationAreaText()
    {
        string status;
        if (!cbJiggling.Checked)
            status = @"Activity simulation off.";
        else
        {
            var ww = ZenJiggleEnabled ? "with" : "without";
            var kb = SimulateKeyboard ? $", kb every ~{KeyboardInterval} s" : "";
            status = $@"Simulating activity: mouse every {JigglePeriod} s, {ww} Zen{kb}.";
        }
        var trayHotkey = Settings.Default.TrayHotkeyEnabled
            ? $"  {FormatHotkey(Settings.Default.TrayHotkeyModifiers, Settings.Default.TrayHotkeyKey)}: show/hide."
            : "";
        niTray.Text = $@"{status}{trayHotkey}";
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
        ApplyJigglingWindowState();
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
        IntPtr prevForeground = GetForegroundWindow();
        bool didSwitchToOther = false;
        bool usedOurSink = false;
        try
        {
            string? desc = null;
            // Occasionally switch to another visible window (low chance, makes activity look more natural)
            if (Helpers.RollSwitchWindowChance())
            {
                var list = GetOtherVisibleWindows();
                if (list.Count > 0)
                {
                    IntPtr picked = list[Helpers.Next(list.Count)];
                    SetForegroundWindow(picked);
                    didSwitchToOther = true;
                    desc = "Switched window";
                }
            }
            if (!didSwitchToOther)
            {
                usedOurSink = true;
                SetForegroundWindow(Handle);
                Activate();
                if (txtKeyboardSink != null)
                {
                    txtKeyboardSink.Focus();
                    txtKeyboardSink.Clear();
                }
                if (Settings.Default.KeyboardUsePredefinedText && !string.IsNullOrWhiteSpace(Settings.Default.KeyboardPredefinedText))
                {
                    string text = Settings.Default.KeyboardPredefinedText;
                    int len = text.Length;
                    if (len > 0)
                    {
                        char c = text[_predefinedTextCharIndex % len];
                        desc = Helpers.SendSinglePredefinedChar(c);
                        _predefinedTextCharIndex = (_predefinedTextCharIndex + 1) % len;
                    }
                    else
                        desc = Helpers.SendKeyboardActivity();
                }
                else
                    desc = Helpers.SendKeyboardActivity();
            }
            if (lbLastKeyboard != null && desc != null)
                lbLastKeyboard.Text = $@"Last: '{desc}' at {DateTime.Now:HH:mm:ss}";
        }
        finally
        {
            if (!didSwitchToOther && usedOurSink && prevForeground != IntPtr.Zero && prevForeground != Handle)
                SetForegroundWindow(prevForeground);
        }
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
        ApplyJigglingWindowState();
        UpdateNotificationAreaText();
    }

    private void tbKeyboardPeriod_ValueChanged(object sender, EventArgs e)
    {
        KeyboardInterval = tbKeyboardPeriod.Value;
    }

    private void CbKeyboardPredefinedText_CheckedChanged(object sender, EventArgs e)
    {
        Settings.Default.KeyboardUsePredefinedText = cbKeyboardPredefinedText.Checked;
        Settings.Default.Save();
    }

    private void TxtKeyboardPredefinedText_TextChanged(object sender, EventArgs e)
    {
        Settings.Default.KeyboardPredefinedText = txtKeyboardPredefinedText.Text ?? "";
        Settings.Default.Save();
        _predefinedTextCharIndex = 0;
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
            RegisterAllHotkeys();
            ApplyExcludeFromCapture();
        }
    }

    protected override void OnHandleDestroyed(EventArgs e)
    {
        if (Handle != IntPtr.Zero)
        {
            UnregisterHotKey(Handle, TrayHotkeyId);
            UnregisterHotKey(Handle, HotkeyIdHideShow);
            UnregisterHotKey(Handle, HotkeyIdTopmost);
            UnregisterHotKey(Handle, HotkeyIdResizeBigger);
            UnregisterHotKey(Handle, HotkeyIdResizeSmaller);
        }
        base.OnHandleDestroyed(e);
    }

    private void RegisterAllHotkeys()
    {
        if (Settings.Default.TrayHotkeyEnabled)
            RegisterHotKey(Handle, TrayHotkeyId, (uint)Settings.Default.TrayHotkeyModifiers, (uint)Settings.Default.TrayHotkeyKey);
        if (Settings.Default.HotkeyHideEnabled)
            RegisterHotKey(Handle, HotkeyIdHideShow, (uint)Settings.Default.HotkeyHideModifiers, (uint)Settings.Default.HotkeyHideKey);
        if (Settings.Default.HotkeyTopmostEnabled)
            RegisterHotKey(Handle, HotkeyIdTopmost, (uint)Settings.Default.HotkeyTopmostModifiers, (uint)Settings.Default.HotkeyTopmostKey);
        if (Settings.Default.HotkeyResizeBiggerEnabled)
            RegisterHotKey(Handle, HotkeyIdResizeBigger, (uint)Settings.Default.HotkeyResizeBiggerModifiers, (uint)Settings.Default.HotkeyResizeBiggerKey);
        if (Settings.Default.HotkeyResizeSmallerEnabled)
            RegisterHotKey(Handle, HotkeyIdResizeSmaller, (uint)Settings.Default.HotkeyResizeSmallerModifiers, (uint)Settings.Default.HotkeyResizeSmallerKey);
    }

    internal void ReregisterWindowHotkeys()
    {
        if (Handle == IntPtr.Zero) return;
        UnregisterHotKey(Handle, TrayHotkeyId);
        if (Settings.Default.TrayHotkeyEnabled)
            RegisterHotKey(Handle, TrayHotkeyId, (uint)Settings.Default.TrayHotkeyModifiers, (uint)Settings.Default.TrayHotkeyKey);
        UnregisterHotKey(Handle, HotkeyIdHideShow);
        if (Settings.Default.HotkeyHideEnabled)
            RegisterHotKey(Handle, HotkeyIdHideShow, (uint)Settings.Default.HotkeyHideModifiers, (uint)Settings.Default.HotkeyHideKey);
        UnregisterHotKey(Handle, HotkeyIdTopmost);
        if (Settings.Default.HotkeyTopmostEnabled)
            RegisterHotKey(Handle, HotkeyIdTopmost, (uint)Settings.Default.HotkeyTopmostModifiers, (uint)Settings.Default.HotkeyTopmostKey);
        UnregisterHotKey(Handle, HotkeyIdResizeBigger);
        if (Settings.Default.HotkeyResizeBiggerEnabled)
            RegisterHotKey(Handle, HotkeyIdResizeBigger, (uint)Settings.Default.HotkeyResizeBiggerModifiers, (uint)Settings.Default.HotkeyResizeBiggerKey);
        UnregisterHotKey(Handle, HotkeyIdResizeSmaller);
        if (Settings.Default.HotkeyResizeSmallerEnabled)
            RegisterHotKey(Handle, HotkeyIdResizeSmaller, (uint)Settings.Default.HotkeyResizeSmallerModifiers, (uint)Settings.Default.HotkeyResizeSmallerKey);
    }

    private static string FormatHotkey(int modifiers, int key)
    {
        var parts = new System.Collections.Generic.List<string>();
        if ((modifiers & 2) != 0) parts.Add("Ctrl");
        if ((modifiers & 4) != 0) parts.Add("Shift");
        if ((modifiers & 1) != 0) parts.Add("Alt");
        parts.Add(((Keys)key).ToString());
        return string.Join("+", parts);
    }

    private void RefreshHotkeyLabels()
    {
        if (lbHotkeyTray != null) lbHotkeyTray.Text = FormatHotkey(Settings.Default.TrayHotkeyModifiers, Settings.Default.TrayHotkeyKey);
        if (lbHotkeyHide != null) lbHotkeyHide.Text = FormatHotkey(Settings.Default.HotkeyHideModifiers, Settings.Default.HotkeyHideKey);
        if (lbHotkeyTopmost != null) lbHotkeyTopmost.Text = FormatHotkey(Settings.Default.HotkeyTopmostModifiers, Settings.Default.HotkeyTopmostKey);
        if (lbHotkeyResizeBigger != null) lbHotkeyResizeBigger.Text = FormatHotkey(Settings.Default.HotkeyResizeBiggerModifiers, Settings.Default.HotkeyResizeBiggerKey);
        if (lbHotkeyResizeSmaller != null) lbHotkeyResizeSmaller.Text = FormatHotkey(Settings.Default.HotkeyResizeSmallerModifiers, Settings.Default.HotkeyResizeSmallerKey);
    }

    private void BtnSetHotkeyTray_Click(object sender, EventArgs e)
    {
        using var f = new HotkeyCaptureForm("Minimize to tray / Show window");
        if (f.ShowDialog(this) != DialogResult.OK) return;
        Settings.Default.TrayHotkeyModifiers = (int)f.Modifiers;
        Settings.Default.TrayHotkeyKey = (int)f.Key;
        Settings.Default.Save();
        RefreshHotkeyLabels();
        ReregisterWindowHotkeys();
    }

    private void CbTrayHotkeyEnabled_CheckedChanged(object sender, EventArgs e)
    {
        Settings.Default.TrayHotkeyEnabled = cbTrayHotkeyEnabled.Checked;
        Settings.Default.Save();
        ReregisterWindowHotkeys();
    }

    private void CbHotkeyHideEnabled_CheckedChanged(object sender, EventArgs e)
    {
        Settings.Default.HotkeyHideEnabled = cbHotkeyHideEnabled.Checked;
        Settings.Default.Save();
        ReregisterWindowHotkeys();
    }

    private void CbHotkeyTopmostEnabled_CheckedChanged(object sender, EventArgs e)
    {
        Settings.Default.HotkeyTopmostEnabled = cbHotkeyTopmostEnabled.Checked;
        Settings.Default.Save();
        ReregisterWindowHotkeys();
    }

    private void CbHotkeyResizeBiggerEnabled_CheckedChanged(object sender, EventArgs e)
    {
        Settings.Default.HotkeyResizeBiggerEnabled = cbHotkeyResizeBiggerEnabled.Checked;
        Settings.Default.Save();
        ReregisterWindowHotkeys();
    }

    private void CbHotkeyResizeSmallerEnabled_CheckedChanged(object sender, EventArgs e)
    {
        Settings.Default.HotkeyResizeSmallerEnabled = cbHotkeyResizeSmallerEnabled.Checked;
        Settings.Default.Save();
        ReregisterWindowHotkeys();
    }

    private void BtnSetHotkeyHide_Click(object sender, EventArgs e)
    {
        using var f = new HotkeyCaptureForm("Hide / Show window");
        if (f.ShowDialog(this) != DialogResult.OK) return;
        Settings.Default.HotkeyHideModifiers = (int)f.Modifiers;
        Settings.Default.HotkeyHideKey = (int)f.Key;
        Settings.Default.Save();
        RefreshHotkeyLabels();
        ReregisterWindowHotkeys();
    }

    private void BtnSetHotkeyTopmost_Click(object sender, EventArgs e)
    {
        using var f = new HotkeyCaptureForm("Toggle always on top");
        if (f.ShowDialog(this) != DialogResult.OK) return;
        Settings.Default.HotkeyTopmostModifiers = (int)f.Modifiers;
        Settings.Default.HotkeyTopmostKey = (int)f.Key;
        Settings.Default.Save();
        RefreshHotkeyLabels();
        ReregisterWindowHotkeys();
    }

    private void BtnSetHotkeyResizeBigger_Click(object sender, EventArgs e)
    {
        using var f = new HotkeyCaptureForm("Resize window bigger");
        if (f.ShowDialog(this) != DialogResult.OK) return;
        Settings.Default.HotkeyResizeBiggerModifiers = (int)f.Modifiers;
        Settings.Default.HotkeyResizeBiggerKey = (int)f.Key;
        Settings.Default.Save();
        RefreshHotkeyLabels();
        ReregisterWindowHotkeys();
    }

    private void BtnSetHotkeyResizeSmaller_Click(object sender, EventArgs e)
    {
        using var f = new HotkeyCaptureForm("Resize window smaller");
        if (f.ShowDialog(this) != DialogResult.OK) return;
        Settings.Default.HotkeyResizeSmallerModifiers = (int)f.Modifiers;
        Settings.Default.HotkeyResizeSmallerKey = (int)f.Key;
        Settings.Default.Save();
        RefreshHotkeyLabels();
        ReregisterWindowHotkeys();
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WmHotkey)
        {
            int id = m.WParam.ToInt32();
            switch (id)
            {
                case TrayHotkeyId:
                    BeginInvoke(ToggleTrayWithHotkey);
                    return;
                case HotkeyIdHideShow:
                    BeginInvoke(HotkeyActionHideShow);
                    return;
                case HotkeyIdTopmost:
                    BeginInvoke(HotkeyActionToggleTopmost);
                    return;
                case HotkeyIdResizeBigger:
                    BeginInvoke(() => HotkeyActionResize(true));
                    return;
                case HotkeyIdResizeSmaller:
                    BeginInvoke(() => HotkeyActionResize(false));
                    return;
            }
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
            int clamped = Math.Clamp(value, 3, 300);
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