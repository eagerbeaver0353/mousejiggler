#region header

// MouseJiggler - Helpers.cs
// 
// Created by: Alistair J R Young (avatar) at 2021/01/20 7:40 PM.
// Updates by: Dimitris Panokostas (midwan)

#endregion

#region using

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using Windows.Win32;
using Windows.Win32.UI.Input.KeyboardAndMouse;

#endregion

namespace ArkaneSystems.MouseJiggler;

internal static class Helpers
{
    #region Console management

    /// <summary>
    ///     Constant value signifying a request to attach to the console of the parent process.
    /// </summary>
    internal const uint AttachParentProcess = uint.MaxValue;

    #endregion Console management

    #region Jiggling

    /// <summary>
    ///     Jiggle the mouse; i.e., fake a mouse movement event.
    /// </summary>
    /// <param name="delta">The mouse will be moved by delta pixels along both X and Y.</param>
    internal static void Jiggle(int delta)
    {
        Jiggle(delta, delta);
    }

    /// <summary>
    ///     Jiggle the mouse by (dx, dy) pixels. Used for Zen (0,0) or lifelike (dx, dy).
    /// </summary>
    internal static void Jiggle(int dx, int dy)
    {
        var inp = new INPUT
        {
            type = INPUT_TYPE.INPUT_MOUSE,
            Anonymous = new INPUT._Anonymous_e__Union
            {
                mi = new MOUSEINPUT
                {
                    dx = dx,
                    dy = dy,
                    mouseData = 0,
                    dwFlags = MOUSE_EVENT_FLAGS.MOUSEEVENTF_MOVE,
                    time = 0,
                    dwExtraInfo = 0
                }
            }
        };

        var returnValue = PInvoke.SendInput(new ReadOnlySpan<INPUT>(in inp), Marshal.SizeOf<INPUT>());

        if (returnValue == 1) return;
        var errorCode = Marshal.GetLastWin32Error();

        Debugger.Log(1,
            "Jiggle",
            $"failed to insert event to input stream; retval={returnValue}, errcode=0x{errorCode:x8}\n");
    }

    /// <summary>
    ///     Move the mouse by a random amount in a random direction so it looks more human.
    ///     Usually 8–22 px; occasionally a larger “reposition” move (25–45 px).
    /// </summary>
    internal static void JiggleLifelike()
    {
        int dx, dy;
        if (Rnd.Next(100) < 15)
        {
            // Occasional larger move (reposition)
            int dist = 25 + Rnd.Next(21); // 25–45 px
            double angle = Rnd.NextDouble() * Math.PI * 2;
            dx = (int)Math.Round(Math.Cos(angle) * dist);
            dy = (int)Math.Round(Math.Sin(angle) * dist);
            if (dx == 0 && dy == 0) { dx = 1; dy = 0; }
        }
        else
        {
            // Normal random move: 8–22 px in a random direction
            int dist = 8 + Rnd.Next(15); // 8–22 px
            double angle = Rnd.NextDouble() * Math.PI * 2;
            dx = (int)Math.Round(Math.Cos(angle) * dist);
            dy = (int)Math.Round(Math.Sin(angle) * dist);
            if (dx == 0 && dy == 0) { dx = 1; }
        }
        Jiggle(dx, dy);
    }

    #endregion Jiggling

    #region Keyboard activity (time-track bypass)

    private static readonly Random Rnd = new(); // shared with JiggleLifelike

    /// <summary>Virtual key codes for F13–F16 (rarely used, safe to simulate).</summary>
    private static readonly ushort[] SafeVirtualKeys = { 0x7C, 0x7D, 0x7E, 0x7F }; // VK_F13–VK_F16

    private static readonly string[] SafeKeyNames = { "F13", "F14", "F15", "F16" };

    /// <summary>Picks one random F13–F16 key; returns (virtual key code, display name).</summary>
    internal static (ushort vk, string name) PickRandomSafeKey()
    {
        int idx = Rnd.Next(SafeVirtualKeys.Length);
        return (SafeVirtualKeys[idx], SafeKeyNames[idx]);
    }

    /// <summary>
    /// Sends one key down then key up with a random hold duration to look less synthetic.
    /// Uses a random key from a safe set and optional second stroke for variation.
    /// Returns a short description of the key(s) sent (e.g. "F14").
    /// </summary>
    internal static string SendKeyboardActivity()
    {
        int idx = Rnd.Next(SafeVirtualKeys.Length);
        ushort vk = SafeVirtualKeys[idx];
        string keyName = SafeKeyNames[idx];
        int holdMs = 40 + Rnd.Next(81); // 40–120 ms
        SendKeyDownUp(vk, holdMs);

        // Occasionally send a second key (10% chance) with a short delay to vary pattern
        if (Rnd.Next(100) < 10)
        {
            Thread.Sleep(100 + Rnd.Next(151));
            idx = Rnd.Next(SafeVirtualKeys.Length);
            vk = SafeVirtualKeys[idx];
            keyName += "+" + SafeKeyNames[idx];
            holdMs = 30 + Rnd.Next(71);
            SendKeyDownUp(vk, holdMs);
        }
        return keyName;
    }

    private const uint KEYEVENTF_UNICODE = 0x0004;
    private const uint KEYEVENTF_KEYUP = 0x0002;

    /// <summary>
    /// Sends a single character as one keyboard stroke (key down + key up) to the foreground window.
    /// Returns a short description for the label (the character, or e.g. "Enter" for \r/\n).
    /// </summary>
    internal static string SendSinglePredefinedChar(char c)
    {
        var size = Marshal.SizeOf<INPUT>();
        var keyDown = new INPUT
        {
            type = INPUT_TYPE.INPUT_KEYBOARD,
            Anonymous = new INPUT._Anonymous_e__Union
            {
                ki = new KEYBDINPUT
                {
                    wVk = 0,
                    wScan = (ushort)c,
                    dwFlags = (KEYBD_EVENT_FLAGS)KEYEVENTF_UNICODE,
                    time = 0,
                    dwExtraInfo = 0
                }
            }
        };
        var keyUp = new INPUT
        {
            type = INPUT_TYPE.INPUT_KEYBOARD,
            Anonymous = new INPUT._Anonymous_e__Union
            {
                ki = new KEYBDINPUT
                {
                    wVk = 0,
                    wScan = (ushort)c,
                    dwFlags = (KEYBD_EVENT_FLAGS)(KEYEVENTF_UNICODE | KEYEVENTF_KEYUP),
                    time = 0,
                    dwExtraInfo = 0
                }
            }
        };

        _ = PInvoke.SendInput(new ReadOnlySpan<INPUT>(in keyDown), size);
        Thread.Sleep(25 + Rnd.Next(76)); // 25–100 ms hold
        _ = PInvoke.SendInput(new ReadOnlySpan<INPUT>(in keyUp), size);

        if (c == '\r' || c == '\n') return "↵";
        if (char.IsControl(c)) return $"U+{(ushort)c:X2}";
        return c.ToString();
    }

    /// <summary>Returns true with 30% probability; use to occasionally switch to another window.</summary>
    internal static bool RollSwitchWindowChance() => Rnd.Next(100) < 30;

    /// <summary>Returns random value in [0, max).</summary>
    internal static int Next(int max) => Rnd.Next(max);

    /// <summary>Key down, hold, key up. Hold duration makes the stroke look less robotic.</summary>
    private static void SendKeyDownUp(ushort wVk, int holdMs)
    {
        var size = Marshal.SizeOf<INPUT>();

        var keyDown = new INPUT
        {
            type = INPUT_TYPE.INPUT_KEYBOARD,
            Anonymous = new INPUT._Anonymous_e__Union
            {
                ki = new KEYBDINPUT
                {
                    wVk = (VIRTUAL_KEY)wVk,
                    wScan = 0,
                    dwFlags = 0,
                    time = 0,
                    dwExtraInfo = 0
                }
            }
        };
        var keyUp = new INPUT
        {
            type = INPUT_TYPE.INPUT_KEYBOARD,
            Anonymous = new INPUT._Anonymous_e__Union
            {
                ki = new KEYBDINPUT
                {
                    wVk = (VIRTUAL_KEY)wVk,
                    wScan = 0,
                    dwFlags = (KEYBD_EVENT_FLAGS)2, // KEYEVENTF_KEYUP
                    time = 0,
                    dwExtraInfo = 0
                }
            }
        };

        _ = PInvoke.SendInput(new ReadOnlySpan<INPUT>(in keyDown), size);
        if (holdMs > 0)
            Thread.Sleep(holdMs);
        _ = PInvoke.SendInput(new ReadOnlySpan<INPUT>(in keyUp), size);
    }

    /// <summary>Returns baseSeconds with ±15% jitter so interval isn't perfectly regular.</summary>
    internal static int GetJitteredIntervalSeconds(int baseSeconds)
    {
        if (baseSeconds <= 0) return baseSeconds;
        double jitter = 0.85 + (Rnd.NextDouble() * 0.30); // 0.85 to 1.15
        int result = (int)Math.Round(baseSeconds * jitter);
        return Math.Max(1, result);
    }

    #endregion Keyboard activity
}