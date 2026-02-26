using System;
using System.Windows.Forms;

namespace ArkaneSystems.MouseJiggler;

public sealed class HotkeyCaptureForm : Form
{
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint ModShift = 0x0004;

    public uint Modifiers { get; private set; }
    public uint Key { get; private set; }

    public HotkeyCaptureForm(string actionName)
    {
        Text = "Set hotkey";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterParent;
        KeyPreview = true;
        MaximizeBox = false;
        MinimizeBox = false;
        Size = new System.Drawing.Size(320, 100);
        var label = new Label
        {
            Text = $"Press the key combination for:\r\n{actionName}\r\n(Escape to cancel)",
            AutoSize = true,
            Location = new System.Drawing.Point(12, 12)
        };
        Controls.Add(label);
        KeyDown += OnKeyDown;
    }

    private static bool IsModifierKey(Keys key)
    {
        return key == Keys.ControlKey || key == Keys.ShiftKey || key == Keys.Menu
               || key == Keys.LWin || key == Keys.RWin;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
            return;
        }
        // Ignore modifier-only or empty key (wait for the actual key like O, B, H)
        if (e.KeyCode == Keys.None || e.KeyCode == (Keys)0 || IsModifierKey(e.KeyCode))
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
            return;
        }
        uint mod = 0;
        if ((e.Modifiers & Keys.Alt) != 0) mod |= ModAlt;
        if ((e.Modifiers & Keys.Control) != 0) mod |= ModControl;
        if ((e.Modifiers & Keys.Shift) != 0) mod |= ModShift;
        Modifiers = mod;
        Key = (uint)(int)e.KeyCode;
        e.Handled = true;
        e.SuppressKeyPress = true;
        DialogResult = DialogResult.OK;
        Close();
    }
}
