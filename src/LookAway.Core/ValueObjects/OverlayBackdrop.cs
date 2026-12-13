using LookAway.Core.Domain;
using LookAway.Core.Entities;
using LookAway.Core.Enums;

namespace LookAway.Core.ValueObjects;

/// <summary>
/// Was das Pausen-Overlay zeigen soll: die Farbe und, falls gewählt, ein Bild mit seiner
/// Abdunklung.
/// </summary>
/// <param name="ColorHex">
/// Overlay-Farbe als <c>#RRGGBB</c>/<c>#AARRGGBB</c>. Sie gilt auch mit Bild: als Rückfall, wenn
/// das Bild nicht lesbar ist.
/// </param>
/// <param name="ImagePath">Pfad des Bilds, oder <c>null</c> für ein reines Farb-Overlay.</param>
/// <param name="ImageDimPercent">Abdunklung über dem Bild in Prozent.</param>
/// <param name="BundledImageId">
/// Kennung eines mitgelieferten Bilds, oder <c>null</c>. Die Anzeige macht daraus den Dateipfad; der
/// Pfad eines eigenen Bilds steht in <paramref name="ImagePath"/>, und beide zugleich gibt es nicht.
/// </param>
public sealed record OverlayBackdrop(string ColorHex, string? ImagePath, int ImageDimPercent, string? BundledImageId = null)
{
    /// <summary>Soll ein Bild gezeigt werden?</summary>
    public bool HasImage => ImagePath is not null || BundledImageId is not null;

    /// <summary>Liest das Aussehen des Overlays aus den Einstellungen.</summary>
    /// <param name="settings">Aktuelle Einstellungen.</param>
    /// <returns>Das Aussehen des Overlays.</returns>
    /// <remarks>
    /// „Bild“ ohne gewählte Datei ist ein Zwischenstand der Einstellungen, kein Fehler: Das
    /// Overlay zeigt dann still die Farbe, statt bei jeder Pause einen Fehlschlag zu protokollieren.
    /// </remarks>
    public static OverlayBackdrop From(Settings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        if (settings.BreakOverlayBackground != OverlayBackground.Image)
        {
            return new OverlayBackdrop(settings.BreakOverlayColor, null, settings.BreakOverlayImageDimPercent);
        }

        // Ein mitgeliefertes Bild geht dem eigenen vor; eine Kennung, die es nicht mehr gibt, zählt als keine.
        if (BundledOverlayImages.Find(settings.BreakOverlayBundledImage) is { } bundled)
        {
            return new OverlayBackdrop(settings.BreakOverlayColor, null, settings.BreakOverlayImageDimPercent, bundled.Id);
        }

        string? imagePath = string.IsNullOrWhiteSpace(settings.BreakOverlayImagePath) ? null : settings.BreakOverlayImagePath;
        return new OverlayBackdrop(settings.BreakOverlayColor, imagePath, settings.BreakOverlayImageDimPercent);
    }
}
