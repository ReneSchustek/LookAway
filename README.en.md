<div align="center">

<img src="src/LookAway.App/Assets/LookAwayLogo.png" alt="LookAway" width="120" />

# LookAway

**Reminds you to take screen breaks, without getting in the way.**

[![CI](https://github.com/ReneSchustek/LookAway/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ReneSchustek/LookAway/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/ReneSchustek/LookAway?sort=semver)](https://github.com/ReneSchustek/LookAway/releases/latest)

[Deutsch](README.md) · **English** · [Français](README.fr.md)

![Break reminder with the actions "Pause starten", "5 Min später" and "Überspringen"](docs/screenshots/reminder.png)

</div>

LookAway is a lightweight Windows tray application for everyone who works a lot at a screen. It runs
in the background, reminds you of a break at a rhythm you set, and dims the screen calmly during the
break. Seven break models are available, and every Windows user configures their own. All data stays
on your own computer.

## Features

- **Seven break models:** Pomodoro, Modified Pomodoro, Ultradian Rhythm, Physical Counter, Short
  Breaks, Task-based and the legal recommendation, plus custom intervals
- **Dimmed break screen:** a calm full-screen overlay shows the countdown and the exercise and ends at
  any time with **ESC**. Optionally on all monitors, in a freely chosen colour, with a picture of your
  own or with one of fourteen bundled pictures (forest, animals, sea, sunset, mountains, lakes)
- **Unobtrusive:** pauses on inactivity, holds back reminders while full-screen applications run, and
  restarts the work timer after a longer absence
- **Break actions:** dim the screen (DDC/CI) and pause media playback
- **Statistics and CSV export:** breaks per day, week and year
- **Global hotkeys:** start a break, skip it, toggle "Do Not Disturb", freely assignable
- **Light and dark appearance**, trilingual (German, English, French), switchable at runtime
- **Signed updates:** every package is checked against a signature before it is applied

## Screenshots

The captures show the German interface with sample data, not real data.

![Break models as cards with search and filters](docs/screenshots/break-models.png)

![Statistics with day, week and year views](docs/screenshots/statistics.png)

Further views (break screen, settings, hotkeys) are in [`docs/screenshots/`](docs/screenshots/).

## Requirements

- Windows 10 (version 1809) or newer, including Windows 11
- For development additionally the .NET 10 SDK, see [Development](#development)

## Installation

Current version: **[v1.6.0](https://github.com/ReneSchustek/LookAway/releases/latest)**. The ready-to-run application is on the
[releases page](https://github.com/ReneSchustek/LookAway/releases/latest), as a **Setup.exe** and as a
**portable ZIP**.

**Setup.exe**

1. Download `LookAway-Setup-<version>.exe` and run it.
2. The installer asks for administrator rights and installs to `C:\Program Files\LookAway`, with a
   Start-menu entry and optional autostart. It replaces an earlier installation in the user profile;
   settings and history are kept. Uninstall via "Apps & features".

**Portable**

1. Download `LookAway-Portable-<version>.zip` and extract it into any folder.
2. Run `LookAway.exe`. In portable mode all data lives next to the EXE, handy for a USB stick.

> The builds are not signed with a CA certificate, so Windows SmartScreen may warn on first run
> ("More info" → "Run anyway"). The release text lists the SHA-256 of every file, so a download can be
> checked before running it: `Get-FileHash .\LookAway-Setup-<version>.exe -Algorithm SHA256`.

On first launch a wizard guides you through language, break model and autostart in three steps. After
that LookAway lives in the tray: a click opens the menu, a double click opens the settings.

## Usage

### Break models

| Model | Work | Break | Recommended for |
|---|---|---|---|
| Short Breaks | 60 min | 5 min | Long, calm work phases |
| Classic Pomodoro | 25 min | 5 min | Focused work in stages |
| Modified Pomodoro | 50 min | 10 min | Longer concentration blocks |
| Ultradian Rhythm | 90 min | 20 min | Deep work following the natural rhythm |
| Physical Counter | 40 min | 2 min | Posture and micro-breaks |
| Task-based | up to 120 min | 10 min | Working until a milestone |
| Legal recommendation | 120 min | 15 min | Screen work per regulation |

### Hotkeys (default)

| Action | Shortcut |
|---|---|
| Start break | `Ctrl + Alt + P` |
| Skip / Snooze | `Ctrl + Alt + S` |
| Toggle Do Not Disturb | `Ctrl + Alt + D` |

The assignment can be changed in the settings. While a break is running, "Skip / Snooze" ends it; next
to **ESC** that is the second way out of the full-screen overlay.

### Updates

When the update check is enabled and a new version is available, the tray shows an "Update" entry. An
installed copy downloads the new setup and starts it on a click; a portable copy replaces its program
files and restarts. Setup and ZIP each carry a signature that LookAway verifies before applying them,
and the download runs over HTTPS from GitHub only.

## Privacy

LookAway works entirely locally. Settings, break history and log live only on your own device under
`%APPDATA%\LookAway` (next to the EXE in portable mode). No usage data and no telemetry are sent. The
only network connection is the optional update check against the public GitHub releases API; it can be
switched off.

## Development

You need the .NET 10 SDK with the Windows App SDK (WinUI 3).

```powershell
dotnet build LookAway.slnx
dotnet test
dotnet run --project src/LookAway.App
```

Only one instance runs per user. Quit an installed LookAway instance before starting from source; with
autostart switched on every start writes its own path into it, so start the installed version once
afterwards.

Setup, portable ZIP and MSIX package are built locally with the scripts under `tools\` (the setup
needs Inno Setup):

```powershell
tools\publish.ps1                         # program folder and Setup.exe
tools\publish-portable.ps1 -Version <version>
tools\publish-setup.ps1 -Version <version>
```

Architecture, release, signature and measurements are described in
[`docs/DEVELOPMENT.en.md`](docs/DEVELOPMENT.en.md); the version history is in
[`CHANGELOG.en.md`](CHANGELOG.en.md).

## Continuing development

To pick the project up again:

1. Clone the repository and run `dotnet build LookAway.slnx`. The tests run with `dotnet test`; a clean state
   builds without warnings and passes every test.
2. Quit the installed LookAway instance before starting from source (see [Development](#development)).
3. Architecture, release, signature and measurements are in [`docs/DEVELOPMENT.en.md`](docs/DEVELOPMENT.en.md),
   the history in [`CHANGELOG.en.md`](CHANGELOG.en.md). Released versions are on the
   [releases page](https://github.com/ReneSchustek/LookAway/releases/latest); installed copies update from there.

## Limitations

- Windows only; LookAway does not run on macOS or Linux.
- Media playback can only be paused for players with Windows media controls (Spotify, the Music app,
  Chrome, Edge, Firefox). VLC is not supported.
- Dimming the screen via DDC/CI depends on the monitor supporting it.
- The builds are self-signed and not certified by a certificate authority, so SmartScreen may warn.

## License

MIT License, see [LICENSE](LICENSE).

The bundled background pictures are in the public domain or under CC0; source, author and licence of each are
listed in [`docs/bildnachweis.md`](docs/bildnachweis.md).

The bundled typefaces **Roboto Flex** and **Roboto Mono** are licensed under the SIL Open Font
License 1.1; the licence texts sit next to the font files in `src/LookAway.App/Assets/Fonts/`
(`OFL-roboto-flex.txt`, `OFL-roboto-mono.txt`). LookAway loads no font from the network at runtime.
