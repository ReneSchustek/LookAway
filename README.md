<div align="center">

<img src="src/LookAway.App/Assets/LookAwayLogo.png" alt="LookAway" width="120" />

# LookAway

**Erinnert an Bildschirmpausen, ohne zu stören.**

[![CI](https://github.com/ReneSchustek/LookAway/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/ReneSchustek/LookAway/actions/workflows/ci.yml)
[![Release](https://img.shields.io/github/v/release/ReneSchustek/LookAway?sort=semver)](https://github.com/ReneSchustek/LookAway/releases/latest)

**Deutsch** · [English](README.en.md) · [Français](README.fr.md)

![Erinnerung an eine Pause mit den Aktionen „Pause starten“, „5 Min später“ und „Überspringen“](docs/screenshots/reminder.png)

</div>

LookAway ist eine schlanke Windows-Tray-Anwendung für alle, die viel am Bildschirm arbeiten. Sie läuft
im Hintergrund, erinnert nach einem einstellbaren Rhythmus an eine Pause und blendet den Bildschirm
während der Pause ruhig ab. Sieben Pausenmodelle stehen zur Wahl, und jeder Windows-Benutzer stellt
sich sein eigenes ein. Alle Daten bleiben auf dem eigenen Rechner.

## Funktionen

- **Sieben Pausenmodelle:** Pomodoro, Modifiziertes Pomodoro, Ultradianer Rhythmus, Physical Counter,
  Kurze Pausen, Aufgabenbasiert und gesetzliche Empfehlung, dazu eigene Intervalle
- **Abgedunkelter Pausen-Bildschirm:** Ein ruhiges Vollbild zeigt Countdown und Übung und endet
  jederzeit mit **ESC**. Wahlweise auf allen Monitoren, in frei wählbarer Farbe, mit einem eigenen Bild
  oder mit einem von vierzehn mitgelieferten Bildern (Wald, Tiere, Meer, Sonnenuntergang, Berge, Seen)
- **Zurückhaltend:** pausiert bei Inaktivität, hält Erinnerungen zurück, solange Vollbild-Anwendungen
  laufen, und beginnt die Arbeitszeit nach einer längeren Abwesenheit von vorn
- **Pause-Aktionen:** Bildschirm dimmen (DDC/CI) und Medienwiedergabe anhalten
- **Statistik und CSV-Export:** Pausen pro Tag, Woche und Jahr
- **Globale Hotkeys:** Pause starten, überspringen, „Nicht stören“ umschalten, frei belegbar
- **Helles und dunkles Erscheinungsbild**, dreisprachig (Deutsch, Englisch, Französisch), live
  umschaltbar
- **Signierte Updates:** Jedes Paket wird vor dem Einspielen gegen eine Signatur geprüft

## Screenshots

Die Aufnahmen zeigen die deutsche Oberfläche mit einer Beispielbelegung, nicht mit echten Daten.

![Pausenmodelle als Kacheln mit Suche und Filter](docs/screenshots/break-models.png)

![Statistik mit Tages-, Wochen- und Jahresansicht](docs/screenshots/statistics.png)

Weitere Ansichten (Pausen-Bildschirm, Einstellungen, Hotkeys) liegen unter
[`docs/screenshots/`](docs/screenshots/).

## Voraussetzungen

- Windows 10 (Version 1809) oder neuer, auch Windows 11
- Für die Entwicklung zusätzlich das .NET-10-SDK, siehe [Entwicklung](#entwicklung)

## Installation

Aktuelle Version: **[v1.6.0](https://github.com/ReneSchustek/LookAway/releases/latest)**. Die fertige Anwendung liegt auf der
[Releases-Seite](https://github.com/ReneSchustek/LookAway/releases/latest), als **Setup.exe** und als
**portables ZIP**.

**Setup.exe**

1. `LookAway-Setup-<Version>.exe` herunterladen und ausführen.
2. Der Installer fragt nach Administratorrechten und installiert unter `C:\Program Files\LookAway`,
   mit Startmenü-Eintrag und optionalem Autostart. Eine frühere Installation im Benutzerprofil löst er
   ab; Einstellungen und Verlauf bleiben erhalten. Deinstalliert wird über „Apps & Features“.

**Portable**

1. `LookAway-Portable-<Version>.zip` herunterladen und in einen beliebigen Ordner entpacken.
2. `LookAway.exe` starten. Im Portable-Modus liegen alle Daten neben der EXE, passend für den USB-Stick.

> Die Builds sind nicht mit einem CA-Zertifikat signiert, deshalb kann Windows SmartScreen beim ersten
> Start warnen („Weitere Informationen“ → „Trotzdem ausführen“). Der Release-Text nennt zu jeder Datei
> den SHA-256; damit lässt sich ein Download vor dem Start prüfen:
> `Get-FileHash .\LookAway-Setup-<Version>.exe -Algorithm SHA256`.

Beim ersten Start führt ein Assistent in drei Schritten durch Sprache, Pausenmodell und Autostart.
Danach sitzt LookAway im Tray: Ein Klick öffnet das Menü, ein Doppelklick die Einstellungen.

## Bedienung

### Pausenmodelle

| Modell | Arbeit | Pause | Empfohlen für |
|---|---|---|---|
| Kurze Pausen | 60 min | 5 min | Lange, ruhige Arbeitsphasen |
| Klassisches Pomodoro | 25 min | 5 min | Fokussiertes Arbeiten in Etappen |
| Modifiziertes Pomodoro | 50 min | 10 min | Längere Konzentrationsblöcke |
| Ultradianer Rhythmus | 90 min | 20 min | Tiefe Arbeit nach dem natürlichen Rhythmus |
| Physical Counter | 40 min | 2 min | Haltung und Mikropausen |
| Aufgabenbasiert | bis 120 min | 10 min | Arbeiten bis zum Meilenstein |
| Gesetzliche Empfehlung | 120 min | 15 min | Bildschirmarbeit nach Vorgabe |

### Hotkeys (Standard)

| Aktion | Tastenkombination |
|---|---|
| Pause starten | `Strg + Alt + P` |
| Überspringen / Snooze | `Strg + Alt + S` |
| Nicht stören umschalten | `Strg + Alt + D` |

Die Belegung lässt sich in den Einstellungen ändern. Läuft gerade eine Pause, beendet „Überspringen /
Snooze“ sie; das ist neben **ESC** der zweite Weg aus dem Vollbild.

### Updates

Ist die Update-Prüfung aktiv und eine neue Version verfügbar, erscheint im Tray der Eintrag „Update“.
Eine installierte Kopie lädt das neue Setup und startet es auf Klick; eine portable Kopie ersetzt ihre
Programmdateien und startet neu. Setup und ZIP tragen je eine Signatur, die LookAway vor dem Einspielen
prüft, und der Download läuft ausschließlich über HTTPS von GitHub.

## Datenschutz

LookAway arbeitet vollständig lokal. Einstellungen, Pausen-Historie und Protokoll liegen ausschließlich
auf dem eigenen Gerät unter `%APPDATA%\LookAway` (im Portable-Modus neben der EXE). Es werden keine
Nutzungsdaten und keine Telemetrie gesendet. Die einzige Netzwerkverbindung ist die optionale
Update-Prüfung gegen die öffentliche GitHub-Releases-API; sie lässt sich abschalten.

## Entwicklung

Voraussetzung ist das .NET-10-SDK mit dem Windows App SDK (WinUI 3).

```powershell
dotnet build LookAway.slnx
dotnet test
dotnet run --project src/LookAway.App
```

Es läuft immer nur eine Instanz je Benutzer. Eine installierte LookAway-Instanz vor dem Start aus dem
Quelltext beenden; ist der Autostart eingeschaltet, trägt jeder Start seinen eigenen Pfad ein, und die
installierte Fassung danach einmal starten.

Setup, Portable-ZIP und MSIX-Paket entstehen lokal mit den Skripten unter `tools\` (das Setup braucht
Inno Setup):

```powershell
tools\publish.ps1                         # Programmordner und Setup.exe
tools\publish-portable.ps1 -Version <Version>
tools\publish-setup.ps1 -Version <Version>
```

Aufbau, Release, Signatur und Messungen beschreibt [`docs/DEVELOPMENT.md`](docs/DEVELOPMENT.md); die
Versionshistorie steht in [`CHANGELOG.md`](CHANGELOG.md).

## Weiterarbeiten

Wer das Projekt wieder aufnimmt, geht so vor:

1. Das Repository klonen und `dotnet build LookAway.slnx` ausführen. Die Tests laufen mit `dotnet test`; ein
   sauberer Stand baut ohne Warnungen und besteht alle Tests.
2. Vor dem Start aus dem Quelltext die installierte LookAway-Instanz beenden (siehe [Entwicklung](#entwicklung)).
3. Aufbau, Release, Signatur und Messungen stehen in [`docs/DEVELOPMENT.md`](docs/DEVELOPMENT.md), der Verlauf
   in [`CHANGELOG.md`](CHANGELOG.md). Die veröffentlichten Fassungen liegen auf der
   [Releases-Seite](https://github.com/ReneSchustek/LookAway/releases/latest); installierte Kopien
   aktualisieren sich von dort.

## Grenzen

- Nur Windows; unter macOS und Linux läuft LookAway nicht.
- Die Medienwiedergabe lässt sich nur bei Playern mit Windows-Mediensteuerung anhalten (Spotify, Musik-App,
  Chrome, Edge, Firefox). VLC wird nicht unterstützt.
- Das Abdunkeln des Bildschirms per DDC/CI hängt davon ab, dass der Monitor es unterstützt.
- Die Builds sind selbst signiert und nicht von einer Zertifizierungsstelle beglaubigt; SmartScreen kann
  deshalb warnen.

## Lizenz

MIT-Lizenz, siehe [LICENSE](LICENSE).

Die mitgelieferten Hintergrundbilder sind gemeinfrei oder stehen unter CC0; Quelle, Urheber und Lizenz je Bild
nennt [`docs/bildnachweis.md`](docs/bildnachweis.md).

Die mitgelieferten Schriften **Roboto Flex** und **Roboto Mono** stehen unter der SIL Open Font
License 1.1; die Lizenztexte liegen bei den Schriftdateien unter `src/LookAway.App/Assets/Fonts/`
(`OFL-roboto-flex.txt`, `OFL-roboto-mono.txt`). Zur Laufzeit lädt LookAway keine Schrift aus dem Netz.
