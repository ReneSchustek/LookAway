using LookAway.Core.Domain;

namespace LookAway.App.Services;

/// <summary>
/// Macht aus der Kennung eines mitgelieferten Hintergrundbilds den Dateipfad neben der Programmdatei.
/// </summary>
/// <remarks>
/// Die Bilder liegen lose unter <c>Assets\Backgrounds</c>, weil das Overlay jedes Bild über einen
/// Dateipfad lädt. Fehlt die Datei, etwa nach einer beschädigten Installation, gibt es keinen Pfad,
/// und das Overlay zeigt die Farbe.
/// </remarks>
internal static class BundledBackgrounds
{
    private const string AssetsFolder = "Assets";
    private const string BackgroundsFolder = "Backgrounds";

    /// <summary>Pfad des Bilds neben der laufenden Programmdatei.</summary>
    /// <param name="id">Kennung des Bilds.</param>
    /// <returns>Der Pfad, oder <c>null</c>, wenn es die Kennung oder die Datei nicht gibt.</returns>
    public static string? PathFor(string? id) => PathFor(id, AppContext.BaseDirectory);

    /// <summary>Pfad des Bilds unterhalb von <paramref name="baseDirectory"/>.</summary>
    /// <param name="id">Kennung des Bilds.</param>
    /// <param name="baseDirectory">Ordner mit dem Unterordner <c>Assets</c>.</param>
    /// <returns>Der Pfad, oder <c>null</c>, wenn es die Kennung oder die Datei nicht gibt.</returns>
    public static string? PathFor(string? id, string baseDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(baseDirectory);

        if (BundledOverlayImages.Find(id) is not { } image)
        {
            return null;
        }

        string path = Path.Combine(baseDirectory, AssetsFolder, BackgroundsFolder, image.FileName);
        return File.Exists(path) ? path : null;
    }
}
