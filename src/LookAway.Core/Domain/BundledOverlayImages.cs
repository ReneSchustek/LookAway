namespace LookAway.Core.Domain;

/// <summary>Ein mitgeliefertes Hintergrundbild für den Pausen-Bildschirm.</summary>
/// <param name="Id">Stabile Kennung; sie steht in den Einstellungen statt eines Pfads.</param>
/// <param name="FileName">Dateiname im Ordner <c>Assets\Backgrounds</c> neben der Programmdatei.</param>
public sealed record BundledOverlayImage(string Id, string FileName)
{
    /// <summary>Schlüssel der Beschriftung in den Sprachtabellen.</summary>
    public string TitleKey => BundledOverlayImages.TitleKeyPrefix + Id;
}

/// <summary>
/// Die Vorauswahl an Hintergrundbildern, die mit dem Programm ausgeliefert wird: Wald, Tiere,
/// Meer, Sonnenuntergang, Berge und Seen, ohne Menschen und ohne Zäune im Bild.
/// </summary>
/// <remarks>
/// Gespeichert wird die Kennung, nie ein Pfad: Der Ordner der Installation wandert mit einem
/// Umzug, einer neuen Fassung oder einer portablen Kopie. Aus der Kennung macht erst die
/// Anzeige den Dateipfad.
/// </remarks>
public static class BundledOverlayImages
{
    /// <summary>Beginn der Sprachschlüssel aller Bildtitel.</summary>
    public const string TitleKeyPrefix = "Settings.PauseActions.BundledImage.";

    /// <summary>Alle Bilder in der Reihenfolge, in der die Auswahl sie zeigt.</summary>
    public static IReadOnlyList<BundledOverlayImage> All { get; } =
    [
        new("forest-fog", "forest-fog.jpg"),
        new("forest-ferns", "forest-ferns.jpg"),
        new("squirrel", "squirrel.jpg"),
        new("deer-shade", "deer-shade.jpg"),
        new("deer-stump", "deer-stump.jpg"),
        new("sea-waves", "sea-waves.jpg"),
        new("sunset-rocks", "sunset-rocks.jpg"),
        new("sunset-clouds", "sunset-clouds.jpg"),
        new("sunset-sand", "sunset-sand.jpg"),
        new("mountain-snow", "mountain-snow.jpg"),
        new("mountain-fuji", "mountain-fuji.jpg"),
        new("lake-matheson", "lake-matheson.jpg"),
        new("lake-gunn", "lake-gunn.jpg"),
        new("lake-panorama", "lake-panorama.jpg"),
    ];

    /// <summary>Sucht ein Bild über seine Kennung.</summary>
    /// <param name="id">Kennung aus den Einstellungen; <c>null</c> oder unbekannt ergibt <c>null</c>.</param>
    /// <returns>Das Bild, sonst <c>null</c>. Eine Kennung, die es nicht mehr gibt, ist kein Fehler.</returns>
    public static BundledOverlayImage? Find(string? id)
        => id is null ? null : All.FirstOrDefault(image => string.Equals(image.Id, id, StringComparison.Ordinal));
}
