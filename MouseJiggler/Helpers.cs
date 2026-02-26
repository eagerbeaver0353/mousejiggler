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

    /// <summary>
    /// Sends one key down then key up with a random hold duration to look less synthetic.
    /// Uses a random key from a safe set and optional second stroke for variation.
    /// </summary>
    internal static void SendKeyboardActivity()
    {
        ushort vk = SafeVirtualKeys[Rnd.Next(SafeVirtualKeys.Length)];
        int holdMs = 40 + Rnd.Next(81); // 40–120 ms
        SendKeyDownUp(vk, holdMs);

        // Occasionally send a second key (10% chance) with a short delay to vary pattern
        if (Rnd.Next(100) < 10)
        {
            Thread.Sleep(100 + Rnd.Next(151));
            vk = SafeVirtualKeys[Rnd.Next(SafeVirtualKeys.Length)];
            holdMs = 30 + Rnd.Next(71);
            SendKeyDownUp(vk, holdMs);
        }
    }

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