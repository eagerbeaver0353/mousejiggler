# Activity Simulator

Activity Simulator is a utility that simulates mouse and keyboard activity so Windows (and some applications) do not treat the PC as idle. It can prevent screensavers, lock screens, or idle timers from activating when you need the computer to stay "active."

Useful for avoiding screensavers or other things triggered by idle detection that you can't turn off otherwise; or as a quick way to stop a screensaver during an installation or when monitoring a long operation.

## Features

- **Activity simulation** — Check **"Simulate activity?"** at the top to start; it controls both mouse and keyboard simulation. When on, the mouse is jiggled at the interval set in the **Mouse** group.
- **Zen jiggle** — "Virtual" jiggle: the system believes the pointer is moving (idle timers reset) but the pointer does not visibly move. May not work with all applications.
- **Keyboard simulation** — Optionally sends simulated key activity (F13–F16 or predefined text) at a separate interval so the PC appears to have both mouse and keyboard activity.
- **Predefined text** — When "Type predefined text?" is enabled, one character from your text is sent per interval (cycling through the string). Events are sent to the app’s own hidden control so other windows are not affected.
- **Exclude from capture** — When activity simulation is on, the app window can be excluded from screen capture/recording (e.g. Teams, Zoom). The "Hide from screen capture / share?" checkbox in **Window** also controls this when simulation is off.
- **Always on top** — When both activity simulation and Simulate keyboard are on, the app window is set always-on-top automatically.
- **Random window switch** — With keyboard simulation on, there is a 30% chance each interval to switch focus to a random other visible window (on the current virtual desktop only on Windows 10+).
- **Hotkeys** — Configurable global hotkeys (each can be enabled/disabled):
  - **Minimize to tray / Show** — Default: Ctrl+Shift+T. Minimizes the window to the notification area or restores it.
  - **Hide window / Show** — Hide the focused window; press again to show it.
  - **Always on top** — Toggle the focused window’s always-on-top state.
  - **Resize bigger / Resize smaller** — Resize the focused window by a step.
- **Minimize to tray** — Use the window’s minimize button or the tray hotkey to put the app in the notification area. Double-click the tray icon or use the tray hotkey to restore.

## Installation

The easiest way to install is with Chocolatey:

```bash
choco install mouse-jiggler
```

Bare releases are also available for installation without admin rights. The **.NET 8 Desktop runtime** is required.

If you use the Chocolatey shim, command-line help and version may not show when using `-h` / `--help` / `--version`. Run the executable directly from the install directory for full CLI support.

## Operation

1. Run **MouseJiggler.exe** (or **Activity Simulator** from the Start Menu if installed via Chocolatey).
2. Check **"Simulate activity?"** at the top to start mouse (and optionally keyboard) simulation; uncheck to stop.
3. In the **Mouse** group, optionally enable **Zen jiggle?** for invisible jiggling, and adjust the **interval** (slider or number, seconds).
4. In the **Keyboard** group, check **Simulate keyboard?** to send key activity at the set interval. Optionally enable **Type predefined text?** and enter the text to type (one character per interval).
5. Use **Window** options: **Minimize on start?**, **Hide from screen capture / share?**.
6. In **Hotkeys**, use **Use** and **Set** to enable and assign each hotkey.
7. Click the window’s **minimize** button or use the tray hotkey to minimize to the notification area. Double-click the tray icon or press the tray hotkey again to restore.

Settings are saved between sessions.

## Command-line options

```text
Usage:
  MouseJiggler [options]

Options:
  -j, --jiggle               Start with activity simulation enabled.
  -m, --minimized            Start minimized (sets persistent option). [default: False]
  -z, --zen                  Start with zen (invisible) jiggling enabled (sets persistent option). [default: False]
  -s, --seconds <seconds>   Set number of seconds for the jiggle interval (sets persistent option). [default: 60]
  --version                  Show version information.
  -?, -h, --help             Show help and usage information.
```

The `-j` switch starts activity simulation as soon as the app launches.

## Technical notes

- **Virtual desktops (Windows 10+):** The "switch to other window" feature only considers windows on the **current virtual desktop**. On Windows 7/8 the filter is skipped and all visible windows are eligible.
- **Keyboard target:** Simulated keyboard input is sent to the app’s own hidden control, not to other applications, so focus is not stolen and other windows are safe.

## Bugs

When installed via Chocolatey, command-line help may not appear when using the shim. Run the executable directly (see Installation) to use `--help` and `--version`.

## Support

Activity Simulator is provided free of charge without warranty or formal support.
