using LookAway.Core.Entities;
using LookAway.Core.Enums;
using LookAway.Core.ValueObjects;

namespace LookAway.Core.Tests;

/// <summary>
/// Was das Overlay aus den Einstellungen zeigt: Farbe, oder Bild samt Abdunklung, und still die
/// Farbe, solange „Bild“ ohne Datei gewählt ist.
/// </summary>
public sealed class OverlayBackdropTests
{
    private const string Picture = @"C:\Bilder\wald.jpg";

    [Fact]
    public void From_WithColor_HasNoImage()
    {
        Settings settings = new() { BreakOverlayColor = "#123456", BreakOverlayImagePath = Picture };

        OverlayBackdrop backdrop = OverlayBackdrop.From(settings);

        Assert.False(backdrop.HasImage);
        Assert.Null(backdrop.ImagePath);
        Assert.Equal("#123456", backdrop.ColorHex);
    }

    [Fact]
    public void From_WithImage_CarriesPathDimmingAndTheColorAsFallback()
    {
        Settings settings = new()
        {
            BreakOverlayBackground = OverlayBackground.Image,
            BreakOverlayImagePath = Picture,
            BreakOverlayImageDimPercent = 55,
            BreakOverlayColor = "#123456",
        };

        OverlayBackdrop backdrop = OverlayBackdrop.From(settings);

        Assert.True(backdrop.HasImage);
        Assert.Equal(Picture, backdrop.ImagePath);
        Assert.Equal(55, backdrop.ImageDimPercent);
        Assert.Equal("#123456", backdrop.ColorHex);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void From_WithImageButNoFile_ShowsTheColor(string? path)
    {
        Settings settings = new() { BreakOverlayBackground = OverlayBackground.Image, BreakOverlayImagePath = path };

        Assert.False(OverlayBackdrop.From(settings).HasImage);
    }

    [Fact]
    public void From_WithoutSettings_Throws()
        => Assert.Throws<ArgumentNullException>(() => OverlayBackdrop.From(null!));

    /// <remarks>Ein mitgeliefertes Bild geht dem eigenen vor; der Pfad des eigenen bleibt dabei leer.</remarks>
    [Fact]
    public void From_WithABundledPicture_CarriesItsIdAndNoPath()
    {
        Settings settings = new()
        {
            BreakOverlayBackground = OverlayBackground.Image,
            BreakOverlayBundledImage = "forest-fog",
            BreakOverlayImagePath = Picture,
            BreakOverlayImageDimPercent = 30,
        };

        OverlayBackdrop backdrop = OverlayBackdrop.From(settings);

        Assert.True(backdrop.HasImage);
        Assert.Equal("forest-fog", backdrop.BundledImageId);
        Assert.Null(backdrop.ImagePath);
        Assert.Equal(30, backdrop.ImageDimPercent);
    }

    /// <remarks>Eine Kennung, die es nicht mehr gibt, etwa nach einem Rückschritt der Fassung, zählt als keine.</remarks>
    [Fact]
    public void From_WithAnUnknownBundledId_FallsBackToTheOwnPicture()
    {
        Settings settings = new()
        {
            BreakOverlayBackground = OverlayBackground.Image,
            BreakOverlayBundledImage = "gibt-es-nicht",
            BreakOverlayImagePath = Picture,
        };

        OverlayBackdrop backdrop = OverlayBackdrop.From(settings);

        Assert.Null(backdrop.BundledImageId);
        Assert.Equal(Picture, backdrop.ImagePath);
    }

    [Fact]
    public void From_WithColorSelected_IgnoresABundledId()
    {
        Settings settings = new() { BreakOverlayBundledImage = "forest-fog" };

        OverlayBackdrop backdrop = OverlayBackdrop.From(settings);

        Assert.False(backdrop.HasImage);
        Assert.Null(backdrop.BundledImageId);
    }
}
