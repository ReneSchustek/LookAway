using CommunityToolkit.Mvvm.ComponentModel;
using LookAway.App.Services;
using LookAway.Core.Domain;
using LookAway.Core.Entities;
using LookAway.Core.Enums;
using LookAway.Core.Localization;

namespace LookAway.App.ViewModels;

/// <summary>
/// Aussehen des Pausen-Overlays auf der Seite „Pausen-Aktionen“: Farbe oder eigenes Bild, die
/// Bildwahl und die Abdunklung über dem Bild.
/// </summary>
internal sealed partial class SettingsViewModel
{
    [ObservableProperty]
    public partial string BreakOverlayColor { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsOverlayImageSelected))]
    public partial SettingsOption<OverlayBackground>? SelectedOverlayBackgroundOption { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OverlayImageName))]
    public partial string? BreakOverlayImagePath { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OverlayImageName))]
    public partial string? BreakOverlayBundledImage { get; set; }

    [ObservableProperty]
    public partial int BreakOverlayImageDimPercent { get; set; }

    /// <summary>Die Kacheln der mitgelieferten Bilder in der Reihenfolge des Katalogs.</summary>
    public IReadOnlyList<BundledImageOption> BundledImages { get; private set; } = [];

    /// <summary>Auswählbare Arten des Overlay-Hintergrunds mit lokalisierter Beschriftung.</summary>
    public IReadOnlyList<SettingsOption<OverlayBackground>> OverlayBackgrounds { get; private set; } = [];

    /// <summary>Ist „Eigenes Bild“ gewählt? Steuert, ob Bildwahl und Abdunklung sichtbar sind.</summary>
    public bool IsOverlayImageSelected => SelectedOverlayBackgroundOption?.Value == OverlayBackground.Image;

    /// <summary>
    /// Dateiname des gewählten Bilds, oder der Hinweis, dass noch keines gewählt ist. Der volle
    /// Pfad bliebe in der schmalen Karte unlesbar.
    /// </summary>
    public string OverlayImageName => BundledImages.FirstOrDefault(option => option.Id == BreakOverlayBundledImage)?.Title
        ?? (string.IsNullOrWhiteSpace(BreakOverlayImagePath)
            ? _localization.GetText(SettingsTextKeys.PauseActionsOverlayImageNone)
            : Path.GetFileName(BreakOverlayImagePath));

    /// <summary>Untere Grenze der Abdunklung über dem Bild.</summary>
    public int OverlayImageDimMin => Settings.MinOverlayImageDimPercent;

    /// <summary>Obere Grenze der Abdunklung über dem Bild.</summary>
    public int OverlayImageDimMax => Settings.MaxOverlayImageDimPercent;

    /// <summary>Wählt die Art des Overlay-Hintergrunds anhand ihres Werts (UI/Test-Hilfe).</summary>
    /// <param name="background">Zu wählende Art.</param>
    public void SelectOverlayBackground(OverlayBackground background)
        => SelectedOverlayBackgroundOption = OverlayBackgrounds.First(option => option.Value == background);

    /// <summary>
    /// Übernimmt eine im Dateidialog gewählte Bilddatei und stellt den Hintergrund auf „Bild“.
    /// </summary>
    /// <param name="path">Vollständiger Pfad der gewählten Datei.</param>
    /// <returns>
    /// <c>false</c>, wenn die Datei kein unterstütztes Format hat; dann bleibt alles, wie es war.
    /// Der Dialog filtert bereits, die Prüfung hält aber auch einen anders gewählten Pfad fern.
    /// </returns>
    public bool UseOverlayImage(string path)
    {
        if (!OverlayImage.IsSupported(path))
        {
            return false;
        }

        BreakOverlayImagePath = path;
        BreakOverlayBundledImage = null;
        SelectOverlayBackground(OverlayBackground.Image);
        return true;
    }

    /// <summary>Wählt eines der mitgelieferten Bilder; ein eigenes Bild tritt dafür zurück.</summary>
    /// <param name="id">Kennung des Bilds.</param>
    /// <returns><c>false</c>, wenn es die Kennung im Katalog nicht gibt.</returns>
    public bool UseBundledImage(string id)
    {
        if (BundledOverlayImages.Find(id) is null)
        {
            return false;
        }

        BreakOverlayBundledImage = id;
        BreakOverlayImagePath = null;
        SelectOverlayBackground(OverlayBackground.Image);
        return true;
    }

    /// <summary>
    /// Nimmt einen Fehler des Dateidialogs für das Overlay-Bild entgegen und protokolliert ihn; die
    /// Bildwahl bleibt, wie sie war.
    /// </summary>
    /// <param name="exception">Der Fehler aus dem Dialog.</param>
    public void ReportOverlayImagePickFailed(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);
        SettingsViewModelLog.OverlayImagePickFailed(_logger, exception);
    }

    private void LoadOverlaySettings(Settings settings)
    {
        // Overlay-Farbe deckend übernehmen: WinUI 3 kann einen Alpha-Anteil nicht
        // als Durchsicht umsetzen. Eine gespeicherte halbtransparente Farbe wird
        // deshalb auf ihr sichtbares, opakes Äquivalent umgerechnet, damit sich das
        // Erscheinungsbild nicht ändert.
        BreakOverlayColor = HexColor.FlattenOverWhite(settings.BreakOverlayColor);
        SelectOverlayBackground(settings.BreakOverlayBackground);
        BreakOverlayImagePath = settings.BreakOverlayImagePath;
        BreakOverlayBundledImage = BundledOverlayImages.Find(settings.BreakOverlayBundledImage)?.Id;
        BreakOverlayImageDimPercent = settings.BreakOverlayImageDimPercent;
    }

    private void StoreOverlaySettings(Settings settings)
    {
        settings.BreakOverlayColor = BreakOverlayColor;
        settings.BreakOverlayBackground = SelectedOverlayBackgroundOption?.Value ?? OverlayBackground.Color;
        settings.BreakOverlayImagePath = BreakOverlayImagePath;
        settings.BreakOverlayBundledImage = BreakOverlayBundledImage;
        settings.BreakOverlayImageDimPercent = Math.Clamp(BreakOverlayImageDimPercent, OverlayImageDimMin, OverlayImageDimMax);
    }

    partial void OnBreakOverlayColorChanged(string value) => NotifyPersistCommands();

    partial void OnBreakOverlayBundledImageChanged(string? value)
    {
        foreach (BundledImageOption option in BundledImages)
        {
            option.IsSelected = option.Id == value;
        }
    }

    // Eine Kachel je Bild des Katalogs. Der Titel folgt der Sprache; die Vorschau fehlt nur, wenn die
    // Datei der Installation fehlt, und die Kachel zeigt dann den Titel allein.
    private void BuildBundledImages()
    {
        BundledImages = BundledOverlayImages.All
            .Select(image => new BundledImageOption(
                image.Id,
                () => _localization.GetText(image.TitleKey),
                BundledBackgrounds.PathFor(image.Id)))
            .ToList();
    }
}
