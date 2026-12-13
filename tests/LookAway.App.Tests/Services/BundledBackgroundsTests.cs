using LookAway.App.Services;
using LookAway.Core.Domain;

namespace LookAway.App.Tests;

/// <summary>
/// Aus der Kennung eines mitgelieferten Bilds wird der Dateipfad neben der Programmdatei, und nur dann,
/// wenn es die Kennung und die Datei gibt.
/// </summary>
public sealed class BundledBackgroundsTests : IDisposable
{
    private readonly string _baseDirectory = Path.Combine(Path.GetTempPath(), "LookAway.Backgrounds.IT." + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_baseDirectory))
        {
            Directory.Delete(_baseDirectory, recursive: true);
        }
    }

    [Fact]
    public void PathFor_WithTheFilePresent_ReturnsThePathBelowAssetsBackgrounds()
    {
        string folder = Path.Combine(_baseDirectory, "Assets", "Backgrounds");
        _ = Directory.CreateDirectory(folder);
        string file = Path.Combine(folder, "forest-fog.jpg");
        File.WriteAllBytes(file, [0xFF, 0xD8]);

        Assert.Equal(file, BundledBackgrounds.PathFor("forest-fog", _baseDirectory));
    }

    /// <remarks>Fehlt die Datei, etwa nach einer beschädigten Installation, gibt es keinen Pfad: Das Overlay zeigt die Farbe.</remarks>
    [Fact]
    public void PathFor_WithoutTheFile_ReturnsNull()
        => Assert.Null(BundledBackgrounds.PathFor("forest-fog", _baseDirectory));

    [Theory]
    [InlineData(null)]
    [InlineData("gibt-es-nicht")]
    public void PathFor_WithNoOrAnUnknownId_ReturnsNull(string? id)
        => Assert.Null(BundledBackgrounds.PathFor(id, _baseDirectory));

    [Fact]
    public void PathFor_RejectsAnEmptyBaseDirectory()
        => _ = Assert.Throws<ArgumentException>(() => BundledBackgrounds.PathFor("forest-fog", " "));

    /// <remarks>
    /// Jedes Bild des Katalogs liegt im Quelltext des Programms, ist eine JPEG-Datei und reicht für einen
    /// breiten Monitor. Ohne Datei zeigte die Auswahl eine leere Kachel.
    /// </remarks>
    [Fact]
    public void EveryCatalogPicture_ExistsInTheSourceTreeAsALargeJpeg()
    {
        string root = FindSolutionRoot();

        foreach (BundledOverlayImage image in BundledOverlayImages.All)
        {
            string path = Path.Combine(root, "src", "LookAway.App", "Assets", "Backgrounds", image.FileName);
            Assert.True(File.Exists(path), $"Es fehlt {path}.");

            byte[] head = new byte[2];
            using FileStream stream = File.OpenRead(path);
            _ = stream.Read(head, 0, head.Length);
            Assert.Equal(new byte[] { 0xFF, 0xD8 }, head);
            Assert.True(new FileInfo(path).Length > 100_000, $"{image.FileName} ist verdächtig klein.");
        }
    }

    private static string FindSolutionRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "LookAway.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new InvalidOperationException("LookAway.slnx nicht gefunden.");
    }
}
