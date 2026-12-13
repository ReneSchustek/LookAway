using LookAway.Core.Domain;

namespace LookAway.Core.Tests;

/// <summary>
/// Der Katalog der mitgelieferten Hintergrundbilder: stabile Kennungen und Dateinamen, denn die
/// Kennung steht in den Einstellungen und der Dateiname im Paket.
/// </summary>
public sealed class BundledOverlayImagesTests
{
    [Fact]
    public void All_ListsFourteenPictures()
        => Assert.Equal(14, BundledOverlayImages.All.Count);

    [Fact]
    public void Ids_AreUniqueAndWrittenInLowerCaseWithHyphens()
    {
        string[] ids = BundledOverlayImages.All.Select(image => image.Id).ToArray();

        Assert.Equal(ids.Length, ids.Distinct(StringComparer.Ordinal).Count());
        Assert.All(ids, id => Assert.Matches("^[a-z]+(-[a-z]+)*$", id));
    }

    [Fact]
    public void FileNames_AreUniqueJpegFilesNamedAfterTheId()
    {
        Assert.All(BundledOverlayImages.All, image => Assert.Equal(image.Id + ".jpg", image.FileName));
    }

    [Fact]
    public void TitleKey_StartsWithThePrefixAndEndsWithTheId()
    {
        BundledOverlayImage image = BundledOverlayImages.All[0];

        Assert.Equal("Settings.PauseActions.BundledImage." + image.Id, image.TitleKey);
    }

    [Fact]
    public void Find_ReturnsThePictureOfAKnownId()
        => Assert.Equal("squirrel.jpg", BundledOverlayImages.Find("squirrel")?.FileName);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("Squirrel")]
    [InlineData("gibt-es-nicht")]
    public void Find_ReturnsNullForNothingOrAnUnknownId(string? id)
        => Assert.Null(BundledOverlayImages.Find(id));
}
