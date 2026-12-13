# Changelog

**Deutsch** · [English](CHANGELOG.en.md) · [Français](CHANGELOG.fr.md)

Alle nennenswerten Änderungen an LookAway werden hier dokumentiert.
Das Format orientiert sich an [Keep a Changelog](https://keepachangelog.com/de/1.1.0/),
die Versionierung an [Semantic Versioning](https://semver.org/lang/de/).

## [Unveröffentlicht]

## [1.6.0] – 2026-12-13

### Hinzugefügt

- **Vierzehn mitgelieferte Hintergrundbilder für die Pause.** In den Einstellungen unter „Pause-Aktionen“ lässt sich neben dem eigenen
  Foto eines von vierzehn Bildern wählen: Wald, Tiere, Meer, Sonnenuntergang, Berge und Seen, alle ohne Menschen und ohne Zäune.
  Gespeichert wird nur die Auswahl, kein Pfad; fehlt die Datei, zeigt die Pause die Farbe. Quelle und Lizenz je Bild:
  `docs/bildnachweis.md`. Setup und ZIP werden dadurch um rund 22 MB größer.

## [1.5.2] – 2026-12-13

### Behoben

- **Protokolldatei mit Größengrenze.** Eine Fehlerschleife konnte die Tagesdatei beliebig anwachsen lassen. Sie nimmt jetzt
  höchstens 20 MB auf; danach steht ein Vermerk in der Datei, und weitere Meldungen entfallen bis Mitternacht.
- **Logo in der Titelleiste.** Erinnerung, Einstellungen und Willkommensfenster zeigten oben links das
  Standardsymbol statt des LookAway-Logos.
- **Autostart-Eintrag der installierten Fassung bleibt erhalten.** Startete eine zweite Kopie, etwa eine
  portable neben der installierten, schrieb sie den Eintrag auf ihren eigenen Ordner um. Ein Eintrag, dessen
  Ziel noch existiert, bleibt jetzt unberührt; korrigiert wird nur ein Eintrag mit fehlendem Ziel.

### Geändert

- **Aktuelle Bausteine.** Die Microsoft-Bibliotheken stehen auf Fassung 10.0.16, das Windows App SDK auf 2.7.2.
  Am Verhalten ändert sich nichts.

## [1.5.1] – 2026-11-23

### Geändert

- **Aktuelle .NET-Bausteine.** Die Microsoft-Bibliotheken für Dienste, Protokoll, Netzzugriff und
  Systemereignisse stehen auf dem neuesten Stand 10.0.15. Am Verhalten ändert sich nichts.

## [1.5.0] – 2026-11-21

### Hinzugefügt

- **Eigenes Bild für den Pausen-Bildschirm.** Statt der Farbe kann die Pause ein eigenes Foto zeigen,
  etwa einen Wald. Es füllt jeden Monitor, eine einstellbare Abdunklung hält die Schrift lesbar.
  Fehlt die Datei oder lässt sie sich nicht lesen, zeigt die Pause die Farbe.

- **Startbild beim Programmstart.** Solange LookAway Einstellungen liest und den Timer
  einrichtet, zeigt es Logo und Version, mindestens anderthalb Sekunden lang.

### Behoben

- **Das Erinnerungsfenster zeigt den Hinweis vollständig.** Ein längerer Hinweis, etwa beim
  Pausenmodell nach Aufgaben, war am rechten Rand abgeschnitten; er bricht jetzt um.

- **Im Pausen-Overlay erscheint kein „Esc“ mehr unter dem Mauszeiger.** Wo die Maus während der
  Pause anhielt, blendete Windows einen kleinen Hinweis mit der Taste ein. Esc beendet die Pause
  weiterhin.

- **Die Statistik zählt die tatsächlich gemachte Pausenzeit.** Eine Pause, die per Esc oder
  Strg+Alt+S früher endete, ging bisher mit ihrer vollen geplanten Länge ein.

- **Der CSV-Export meldet, ob die Datei gespeichert wurde.** Scheiterte das Speichern, etwa
  mangels Schreibrechten am Zielort, blieb das bisher ohne jedes Zeichen.

### Geändert

- **LookAway installiert sich unter `C:\Program Files`.** Das Setup fragt dafür nach
  Administratorrechten und löst eine frühere Installation im Benutzerprofil ab; Einstellungen,
  Verlauf und der Autostart bleiben erhalten. Eine installierte Kopie aktualisiert sich über das
  signierte Setup: Windows fragt dabei nach Administratorrechten, und installiert wird erst auf
  Klick, nie ungefragt beim Start.

- **Neue Schrift: Roboto Flex, im Protokoll Roboto Mono.** Beide liegen dem Programm bei, auch
  Schaltflächen und Auswahlfelder nutzen sie jetzt.

- Kommentare im Quelltext überarbeitet und, wo sie nicht mehr stimmten, berichtigt. Am Verhalten
  des Programms ändert sich nichts.

- Die Oberfläche läuft auf einer neueren Version des Windows App SDK. Sichtbar ändert sich
  dadurch nichts.

## [1.4.1] – 2026-08-19

### Behoben

- **Das Pausen-Overlay deckt den Bildschirm jetzt bis zum äußersten Bildpunkt ab.** Um jeden
  Monitor lag eine helle Linie, und an den abgerundeten Ecken schaute der Desktop durch. Bei
  dunklen Overlay-Farben fiel beides deutlich auf. Gemessen wurde nach: Rand und Ecken tragen
  jetzt die eingestellte Farbe.

- **Die Schriftfarbe im Overlay passt jetzt auch zu mittleren Farbtönen.** Auf einem mittleren
  Grau stand heller Text auf hellem Grund; entschieden wird das nun am tatsächlichen Kontrast.

- **Das Pausen-Overlay bleibt jetzt auf jedem Monitor vorn.** Auf den Nebenmonitoren konnte es sich
  hinter andere Fenster schieben, die Windows-Taskleiste blieb dort sichtbar, und eine Titelleiste
  tauchte auf. Das Overlay liegt nun für die gesamte Pause über allem anderen, auch über der
  Taskleiste, und deckt jeden Monitor vollständig ab. Schiebt sich ein Fenster von sich aus nach
  vorn, ist die Pause spätestens nach einer Sekunde wieder vollständig zu sehen.

- **LookAway erscheint während der Pause nicht mehr in Taskleiste und Alt-Tab.** Bei mehreren
  Monitoren stand dort je Monitor ein Eintrag.

### Geändert

- **Der Hotkey „Überspringen/Snooze" (Standard `Strg + Alt + S`) beendet eine laufende Pause.**
  Neben **ESC** gibt es damit einen zweiten Weg aus dem bildschirmfüllenden Overlay. Helligkeit und
  Medienwiedergabe kehren dabei genauso zurück wie am regulären Pausenende.

## [1.4.0] – 2026-08-11

### Hinzugefügt

- **Aufgaben für das aufgabenbasierte Pausenmodell.** Ein neuer Bereich führt die Aufgaben, an
  denen gerade gearbeitet wird. Anlegen, umbenennen, abhaken und löschen geschieht an der
  Aufgabe selbst, dazu gibt es eine Suche im Aufgabentext und Filter nach offen und erledigt.

- **Die Pause merkt sich, woran sie hing.** Beim aufgabenbasierten Modell wird jede Pause der
  laufenden Aufgabe zugeordnet; jede Aufgabe zeigt, wie viele Pausen aus ihr entstanden sind.
  Der Kurztext im Infobereich nennt die laufende Aufgabe.

### Behoben

- **Wird die Anwendung kurz nach dem Start beendet, bricht die Update-Prüfung nun ab.** Vorher lief
  sie weiter, während das Programm sich bereits schloss.

### Sicherheit

- **Die Schaltfläche zur Release-Seite öffnet nur noch Web-Adressen.** Die Adresse stammt aus der
  Antwort des Release-Dienstes; ohne diese Prüfung hätte dort auch etwas anderes als eine Webseite
  stehen können. Für die Verweise auf der Über-Seite galt die Prüfung bereits.

## [1.3.0] – 2026-08-11

### Hinzugefügt

- **Helles und dunkles Erscheinungsbild.** Unter „Allgemein" lässt sich wählen, ob die Fenster hell
  oder dunkel erscheinen; „Wie Windows" folgt der Einstellung des Systems. Die Wahl wirkt sofort im
  offenen Fenster.

- **Protokoll im Programm.** Ein neuer Bereich zeigt, was die Anwendung zuletzt festgehalten hat,
  mit Suche im Meldungstext und Filtern nach Stufe und Zeitraum. Bisher lagen diese Meldungen nur
  als Datei im Datenverzeichnis, das man erst finden musste.

- **Suche und Filter bei den Pausenmodellen.** Die Modelle stehen als Kacheln mit Suchfeld und
  Filterleiste. Jede Kachel nennt, was in dieser Pause zu tun ist, und wie viele Pausen daraus
  bereits entstanden sind.

### Geändert

- **Durchgängiges Erscheinungsbild.** Fenster, Karten, Schaltflächen, Kontrollkästchen und
  Schieberegler folgen jetzt einer gemeinsamen Farbgebung. Vorher zogen einige Bedienelemente die
  in Windows eingestellte Akzentfarbe, je nach Rechner also eine andere.

- **Verweise sind unterstrichen** und dadurch auch dann als solche erkennbar, wenn Farben schwer zu
  unterscheiden sind.

- **Neues Programmzeichen** in Seitenleiste, Fenster- und Programmsymbol.

- Leere Listen sagen jetzt, ob nichts vorhanden ist oder die Eingabe nichts trifft. Im zweiten Fall
  gibt es eine Schaltfläche, die Suche und Filter zurücksetzt.

## [1.2.9] – 2026-08-02

### Hinzugefügt

- **Freiwilliger Spenden-Einstieg:** Die Über-Seite der Einstellungen zeigt unter Version, Lizenz
  und Dokumentation einen Link, über den sich das Projekt mit einem Kaffee unterstützen lässt.
  Vollkommen freiwillig, ohne Einfluss auf den Funktionsumfang.

- **Setup.exe liegt wieder an jedem Release:** Seit 1.2.5 enthielten die Releases nur noch die
  portable ZIP; der Installer musste selbst kompiliert werden. Er entsteht jetzt im Release-Lauf
  und wird mit hochgeladen. Der Release-Text nennt zu beiden Dateien den SHA-256. Signiert wird
  weiterhin ausschließlich die ZIP. Der Updater greift sich die erste Signatur eines Releases;
  eine zweite könnte er dem Paket zuordnen und die Prüfung fehlschlagen lassen.

## [1.2.8] – 2026-07-11

### Behoben

- **Vermerk eines eingespielten Updates blieb stehen:** Nach dem Einspielen behielten die
  Einstellungen Version und Prüfsumme des Updates. Folgenlos, aber bei jedem Start wurde
  erneut nach einem längst abgeräumten Paket gesucht. Der Vermerk wird jetzt verworfen,
  sobald kein einspielbares Paket mehr dazu gehört.

## [1.2.7] – 2026-07-11

### Behoben

- **Automatische Aktualisierung installierte das Paket nicht.** Das Update wurde geprüft und
  heruntergeladen, aber nie eingespielt, und die alte Version blieb installiert. Der Hilfsprozess,
  der die Programmdateien austauscht, startet aus dem Zwischenspeicher und leitete daraus zwei
  Dinge falsch ab:
  - **Seinen Datenort:** Weil das Paket eine Portable-Markierung enthält, hielt er sich für eine
    portable Installation und suchte die Einstellungen neben sich. Dort fand er den vermerkten
    Datei-Hash nicht, mit dem er das Paket gegenprüft, und lehnte sein eigenes Update ab. Er
    verwendet jetzt den Datenort der Installation, die er bedient. Zusätzlich wird die
    Portable-Markierung gar nicht mehr mit zwischengespeichert.
  - **Sein Ziel:** Er nahm seinen eigenen Programmordner (also den Zwischenspeicher) als Ziel
    und kopierte damit auf sich selbst. Er verwendet jetzt den übergebenen Installationsordner
    und prüft ihn vorher (vorhandene, beschreibbare Installation außerhalb des
    Zwischenspeichers).

## [1.2.6] – 2026-07-10

### Hinzugefügt

- **Automatischer Pausenstart:** Die Pause startet nach einer einstellbaren Verzögerung
  (Standard 15 Sekunden, in 5-Sekunden-Schritten bis zu 3 Minuten) automatisch, wenn die
  Erinnerung nicht bedient wird. Ein Countdown im Erinnerungsfenster zeigt die verbleibende
  Zeit an. Über die Einstellungen an- oder abschaltbar. Ist er deaktiviert, bleibt die Erinnerung
  offen, bis eine Aktion gewählt wird.

## [1.2.5] – 2026-07-02

### Geändert

- **Hinweis zur Medienpause:** In den Pause-Aktionen erklärt ein Hinweistext nun, welche
  Player automatisch pausiert werden. Nur Anwendungen, die sich in die Windows-Mediensteuerung
  (SMTC) einklinken, lassen sich steuern (z. B. Spotify, die Musik-App sowie Wiedergabe in
  Chrome, Edge und Firefox). **VLC unterstützt dies nicht** und wird nicht pausiert.

## [1.2.4] – 2026-07-01

### Geändert

- **Overlay-Transparenz entfernt:** Der Alpha-/Deckkraft-Regler beim Overlay-Farbwähler
  entfällt, ebenso der irreführende Hinweis („wie stark der Bildschirm durchscheint").
  Echte Fenster-Transparenz ist in WinUI 3 nicht zuverlässig umsetzbar; das Overlay
  überdeckt den Bildschirm deckend. Eine bisher halbtransparent eingestellte Farbe wird
  automatisch auf ihr optisch gleiches, deckendes Äquivalent migriert; das Aussehen
  ändert sich dadurch nicht.

## [1.2.3] – 2026-07-01

### Behoben

- **Pausen-Overlay erscheint wieder:** Beim Pausenbeginn mit aktivem „alle
  Bildschirme abdunkeln" (Standard) wurde das Overlay nicht angezeigt. Ursache war
  ein `InvalidCastException` beim Aufzählen der Monitorliste aus
  `DisplayArea.FindAll()` (WinRT-Projektion, fehlschlagende `IIterable`-Abfrage in
  CsWinRT). Auf älteren Ständen führte das sogar zum Absturz beim Klick auf
  „Pause starten". Die Monitorliste wird jetzt per Index in ein verwaltetes Array
  übernommen; das Overlay deckt wieder alle Monitore ab. (Die in 1.2.2 ergänzte
  Absicherung fängt einen etwaigen Fehler weiterhin ab, statt die App hängen zu lassen.)

### Geändert

- **Pausen-Inhalt nur auf dem Hauptmonitor:** Titel, Hinweis und Countdown werden
  bei „alle Bildschirme abdunkeln" nur noch auf dem Hauptmonitor angezeigt; weitere
  Monitore werden lediglich abgedunkelt (leeres Overlay). Der ESC-Kurzbefehl beendet
  die Pause weiterhin von jedem Monitor aus.
- **Bessere automatische Textfarbe im Overlay:** Die kontrastreiche Textfarbe richtet
  sich jetzt nach der tatsächlich sichtbaren Overlay-Farbe (halbtransparente Farbe
  über hellem Grund zusammengesetzt, wahrgenommene Helligkeit). Ein halbtransparentes
  Schwarz, das als Grau erscheint, bekommt dadurch dunklen statt hellem, schlecht
  lesbarem Text.

## [1.2.2] – 2026-07-01

### Behoben

- **Automatische Aktualisierung bleibt nicht mehr hängen:** Ein bereits
  heruntergeladenes, signatur- und hash-geprüftes Update-Paket wird bei jedem
  Start **nicht erneut geladen und entpackt**. Bisher überschrieb der Startlauf die
  entpackte `LookAway.exe` jedes Mal neu; eine frisch geschriebene, noch nicht
  signierte Datei wird beim ersten Ausführen vom Virenscanner geprüft, was den
  Helfer-Start kurzzeitig mit „Zugriff verweigert" blockieren kann. Dadurch wurde
  das Paket immer wieder „kalt" und das Update nie eingespielt. Jetzt bleibt das
  einmal bereitgestellte Paket liegen und wird beim nächsten Start eingespielt.
- **Robusterer Pausenbeginn:** Schlägt der Aufbau des Pausen-Overlays oder des
  Erinnerungsfensters fehl, bleibt die App bedienbar: der Zustand wird sauber
  zurückgesetzt, Helligkeit/Medien werden wiederhergestellt und der Timer läuft
  weiter, statt mit gesetztem „Pause läuft"-Zustand hängenzubleiben.

## [1.2.1] – 2026-06-30

### Behoben

- **Timer wird nicht mehr unnötig zurückgesetzt:** Das Speichern unveränderter
  Einstellungen (Sprache, Ton, Overlay-Farbe, Update-Häufigkeit …) startet den
  laufenden Arbeits-Countdown nicht mehr neu. Zudem überdauert der Countdown einen
  Neustart **innerhalb derselben Windows-Sitzung** (z. B. eine Aktualisierung) und
  läuft dort weiter, statt von vorn zu beginnen. Ein Windows-Neustart (neue Sitzung)
  setzt regulär zurück; der Reset nach Standby/Bildschirm-Aus bleibt unverändert.

### Hinzugefügt

- **Ein-Klick-Installation:** „Auf Updates prüfen" bietet bei einem gefundenen Paket
  jetzt direkt einen **„Jetzt installieren"**-Button. Das Update wird geladen,
  signaturgeprüft und beim nächsten Start eingespielt. Der Umweg über die
  GitHub-Release-Seite entfällt (sie bleibt als manueller Ausweg sichtbar).

### Geändert

- Interner Feinschliff: Kommentare in allen Schichten durchgesehen, toter Code entfernt,
  durchgängig korrekte Umlaute auch in Projekt-Kommentaren.

## [1.2.0] – 2026-06-30

### Hinzugefügt

- **Echtheit von Updates (Release-Signatur):** Update-Pakete werden vor dem
  Entpacken/Einspielen gegen eine losgelöste **ECDSA-P-256/SHA-256-Signatur**
  geprüft (`*.sig`-Asset gegen eingebetteten öffentlichen Schlüssel, fail-closed).
  Ein übernommener Release-Kanal kann ohne den offline gehaltenen privaten Schlüssel
  keine gültige Signatur erzeugen. Werkzeuge `tools/new-signing-key.ps1` und
  `tools/sign-release.ps1`; die CI signiert mit dem Secret `LOOKAWAY_SIGNING_KEY`.

### Geändert

- **Schichtreinheit:** Single-Instance-Sperre hinter das Core-Interface
  `ISingleInstanceLock` gelegt und samt der Windows-Adapter
  (`WindowsScreenDimmer`, `WindowsMediaController`) in die Data-Schicht verschoben;
  `LookAway.Application` ist dadurch plattformneutral (`net10.0`).
- Beide JSON-Repositories nutzen einen gemeinsamen `JsonFileStore`; beschädigte
  `settings.json`/`history.json` werden vor dem Ersetzen als `*.corrupt` gesichert.
- Hotkey-Anzeige wird über `ILocalizationService` lokalisiert (Strg/Ctrl, Umschalt/
  Shift/Maj); `SettingsViewModel` nach Belang (Hotkeys/Updates) aufgeteilt.

### Behoben

- Durchgängig korrekte Umlaute (ä/ö/ü/ß) in Kommentaren, Texten und Test-Namen.

## [1.1.1] – 2026-06-30

### Behoben

- In-App-Lizenzanzeige (Über-Bereich) zeigt nun korrekt **MIT** statt „Proprietär".
- **Sicherheit:** Ein ausstehendes Update wird vor dem Einspielen über Version
  **und SHA-256 der Programmdatei** verifiziert. Ein einfach untergeschobener
  Ordner unter `%LOCALAPPDATA%\…\updates\` wird nicht mehr ausgeführt. Der
  Zip-Bomben-Schutz begrenzt jetzt die **tatsächlich geschriebenen** Bytes statt
  der im ZIP angegebenen Größe.
- Keine doppelten Pausen-Erinnerungen mehr, wenn Timer und Benutzeraktion
  gleichzeitig auslösen (die Anzeige läuft thread-sicher auf dem UI-Thread).
- Robustheit: Der Timer-Loop nutzt ein lokal festgehaltenes Abbruch-Token,
  die Overlay-Sichtbarkeit ist `volatile`, abgebrochene Teil-Downloads werden
  aufgeräumt, kollidierende Log-Event-IDs wurden neu vergeben.

## [1.1.0] – 2026-06-30

### Hinzugefügt

- Pausen-Screen auf **mehreren Monitoren**: Auf Wunsch wird während der Pause
  jeder angeschlossene Bildschirm mit einem eigenen Overlay abgedeckt (Option
  „Alle Bildschirme abdunkeln", Standard: an). Funktioniert unabhängig von
  DDC/CI, also auch auf Notebooks.
- **Frei wählbare Farbe des Pausen-Screens** inklusive Transparenz (Deckkraft-/
  Alpha-Regler) über einen Farbwähler in den Einstellungen.
- **Automatische Aktualisierung**: Ist eine neue Version verfügbar, kann LookAway
  sie selbst installieren: Das neue Portable-Paket wird heruntergeladen, die
  Programmdateien werden nach dem Beenden ausgetauscht und die App startet neu.
  Neue Einstellung **„Automatisch aktualisieren"**: lädt die neueste Version im
  Hintergrund und installiert sie beim nächsten Start ohne Zutun. Ohne diese
  Option genügt ein Klick auf den Tray-Eintrag „Update".

### Geändert

- Modernisierte Einstellungen: Das Menü oben (Registerkarten) wurde durch ein
  ein-/ausklappbares **Seitenmenü** (NavigationView mit Hamburger-Button) ersetzt.
- Neues helles **Mint/Teal-Theme** (augenfreundlich) für die gesamte Oberfläche.
- Nach **Standby oder Inaktivität** (z. B. Telefonat) startet der Arbeits-Timer
  frisch, wenn die Abwesenheit mindestens so lang wie eine Pause war. Die Augen
  haben dann ohnehin bereits geruht. Kurze Unterbrechungen laufen wie bisher mit
  der Restzeit weiter; eine manuelle Pause bleibt unverändert.
- Der Tray-Eintrag „Update" öffnet nicht mehr nur die Release-Seite, sondern
  lädt die neue Version herunter und installiert sie automatisch.

## [1.0.2] – 2026-06-29

### Behoben

- Startabsturz im unpackaged-Betrieb behoben: Das Tray-Icon wurde als PNG an
  H.NotifyIcon übergeben und warf eine Ausnahme; jetzt als DIB-ICO. Zudem
  fehlten beim Publish der Ressourcen-Index (PRI) und lose Asset-Dateien
  (XamlParseException / DirectoryNotFoundException). Die App startet nun
  zuverlässig. Portable-ZIP und MSIX sind damit erstmals voll lauffähig.

### Hinzugefügt

- Setup.exe-Installer (Inno Setup): frei wählbarer Speicherort, Installation
  für den aktuellen oder alle Benutzer, Startmenü-/optionale Desktop-Verknüpfung,
  optionaler Autostart und Uninstaller. Self-contained, eine vorinstallierte
  .NET-/Windows-App-SDK-Runtime ist nicht nötig.

### Geändert

- Verteilbare Builds sind self-contained (Windows App SDK), CI-Pipeline gehärtet
  (grüner Lauf, SHA-gepinnte Actions, node24) und die Git-Historie bereinigt.

## [1.0.1] – 2026-06-29

### Hinzugefügt

- Abgedunkelter Vollbild-Pausen-Screen: verdeckt während der Pause den Bildschirm, zeigt den
  Countdown und das Übungs-Ziel und lässt sich mit **ESC** vorzeitig beenden
- EXE-Anwendungsicon (Explorer, Taskleiste, Alt+Tab) aus dem LookAway-Logo

### Geändert

- Kachel- und Store-Logos (MSIX) aus dem LookAway-Logo neu erzeugt

## [1.0.0] – 2026-06-28

Erste vollständige Version.

### Hinzugefügt

- Tray-Anwendung mit Single-Instance-Sperre und Status-Icon samt Live-Tooltip
- Timer-Engine mit sieben Pausenmodellen und Sleep-resilientem Zustand
- Pause-Erinnerung als dezentes Overlay-Fenster (Pause starten / verschieben / überspringen)
- Auto-Pause bei Inaktivität und Nicht-stören-Modus bei Vollbild-Apps
- Einstellungsfenster (Allgemein, Pausenmodell, eigene Intervalle, Sound, Pause-Aktionen,
  Hotkeys, Statistik, Update, Über)
- First-Run-Wizard für die Erstkonfiguration
- Dreisprachigkeit (Deutsch, Englisch, Französisch) mit Laufzeit-Sprachwechsel
- Zentrales Theme (Farbpalette, Typografie, Button-Styles)
- Optionaler Erinnerungston mit Auswahl, Lautstärke und Vorhören
- Statistiken (heute, Woche, Jahr) mit CSV-Export
- Globale Hotkeys für Pause, Snooze und Nicht stören
- Update-Prüfung über die GitHub-Releases-API
- Pause-Aktionen: Bildschirm dimmen und Medienwiedergabe pausieren
- Autostart mit Windows über den benutzerspezifischen Run-Eintrag
- Distribution als portable ZIP und MSIX-Paket

[Unveröffentlicht]: https://github.com/ReneSchustek/LookAway/compare/v1.6.0...HEAD
[1.6.0]: https://github.com/ReneSchustek/LookAway/compare/v1.5.2...v1.6.0
[1.5.2]: https://github.com/ReneSchustek/LookAway/compare/v1.5.1...v1.5.2
[1.5.1]: https://github.com/ReneSchustek/LookAway/compare/v1.5.0...v1.5.1
[1.5.0]: https://github.com/ReneSchustek/LookAway/compare/v1.4.1...v1.5.0
[1.4.1]: https://github.com/ReneSchustek/LookAway/compare/v1.4.0...v1.4.1
[1.4.0]: https://github.com/ReneSchustek/LookAway/compare/v1.3.0...v1.4.0
[1.3.0]: https://github.com/ReneSchustek/LookAway/compare/v1.2.9...v1.3.0
[1.2.9]: https://github.com/ReneSchustek/LookAway/compare/v1.2.8...v1.2.9
[1.2.8]: https://github.com/ReneSchustek/LookAway/compare/v1.2.7...v1.2.8
[1.2.7]: https://github.com/ReneSchustek/LookAway/compare/v1.2.6...v1.2.7
[1.2.6]: https://github.com/ReneSchustek/LookAway/compare/v1.2.5...v1.2.6
[1.2.5]: https://github.com/ReneSchustek/LookAway/compare/v1.2.4...v1.2.5
[1.2.4]: https://github.com/ReneSchustek/LookAway/compare/v1.2.3...v1.2.4
[1.2.3]: https://github.com/ReneSchustek/LookAway/compare/v1.2.2...v1.2.3
[1.2.2]: https://github.com/ReneSchustek/LookAway/compare/v1.2.1...v1.2.2
[1.2.1]: https://github.com/ReneSchustek/LookAway/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/ReneSchustek/LookAway/compare/v1.1.1...v1.2.0
[1.1.1]: https://github.com/ReneSchustek/LookAway/compare/v1.1.0...v1.1.1
[1.1.0]: https://github.com/ReneSchustek/LookAway/compare/v1.0.2...v1.1.0
[1.0.2]: https://github.com/ReneSchustek/LookAway/compare/v1.0.1...v1.0.2
[1.0.1]: https://github.com/ReneSchustek/LookAway/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/ReneSchustek/LookAway/releases/tag/v1.0.0
