using LookAway.App.Tests.Fakes;
using LookAway.App.ViewModels;
using LookAway.Core.Domain;
using LookAway.Core.Entities;
using LookAway.Core.Enums;
using LookAway.Core.Localization;
using LookAway.Core.ValueObjects;

namespace LookAway.App.Tests;

/// <summary>
/// Das Aussehen des Overlays in den Einstellungen: Farbe oder Bild, die Bildwahl mit ihrer
/// Formatprüfung, die Abdunklung und das Speichern.
/// </summary>
public sealed class SettingsViewModelOverlayTests : IDisposable
{
    private const string Picture = @"C:\Bilder\wald.jpg";

    private readonly FakeLocalizationService _texts = new();
    private readonly InMemorySettingsRepository _repository;
    private readonly SettingsViewModel _viewModel;

    public SettingsViewModelOverlayTests()
    {
        _repository = new InMemorySettingsRepository(new Settings
        {
            BreakOverlayBackground = OverlayBackground.Image,
            BreakOverlayImagePath = Picture,
            BreakOverlayImageDimPercent = 65,
        });
        _viewModel = TestSettingsViewModels.Create(
            _repository,
            new FakeUpdateChecker(UpdateInfo.NoUpdate(new Version(1, 0, 0))),
            new FakeUpdateInstaller());
    }

    public void Dispose() => _viewModel.Dispose();

    [Fact]
    public async Task Load_ShowsPictureAndDimming()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);

        Assert.True(_viewModel.IsOverlayImageSelected);
        Assert.Equal(Picture, _viewModel.BreakOverlayImagePath);
        Assert.Equal("wald.jpg", _viewModel.OverlayImageName);
        Assert.Equal(65, _viewModel.BreakOverlayImageDimPercent);
    }

    [Fact]
    public async Task Choices_AreColorAndPictureInTheCurrentLanguage()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Equal([OverlayBackground.Color, OverlayBackground.Image], _viewModel.OverlayBackgrounds.Select(option => option.Value));
        Assert.Equal(
            _texts.GetText(SettingsTextKeys.ForOverlayBackground(OverlayBackground.Image)),
            _viewModel.OverlayBackgrounds[1].Label);
    }

    [Fact]
    public async Task WithoutPicture_SaysSo()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);

        _viewModel.BreakOverlayImagePath = null;

        Assert.Equal(_texts.GetText(SettingsTextKeys.PauseActionsOverlayImageNone), _viewModel.OverlayImageName);
    }

    [Fact]
    public async Task UseOverlayImage_TakesThePictureAndSwitchesToPicture()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);
        _viewModel.SelectOverlayBackground(OverlayBackground.Color);

        bool taken = _viewModel.UseOverlayImage(@"D:\Fotos\see.PNG");

        Assert.True(taken);
        Assert.True(_viewModel.IsOverlayImageSelected);
        Assert.Equal(@"D:\Fotos\see.PNG", _viewModel.BreakOverlayImagePath);
    }

    [Fact]
    public async Task UseOverlayImage_WithAnUnsupportedFile_ChangesNothing()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);

        bool taken = _viewModel.UseOverlayImage(@"D:\Fotos\see.gif");

        Assert.False(taken);
        Assert.Equal(Picture, _viewModel.BreakOverlayImagePath);
    }

    [Fact]
    public async Task Save_StoresBackgroundPictureAndDimming()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);
        _ = _viewModel.UseOverlayImage(@"D:\Fotos\see.png");
        _viewModel.BreakOverlayImageDimPercent = 20;

        await _viewModel.SaveCommand.ExecuteAsync(null);

        Settings saved = await _repository.LoadAsync(TestContext.Current.CancellationToken);
        Assert.Equal(OverlayBackground.Image, saved.BreakOverlayBackground);
        Assert.Equal(@"D:\Fotos\see.png", saved.BreakOverlayImagePath);
        Assert.Equal(20, saved.BreakOverlayImageDimPercent);
    }

    /// <remarks>Der Regler ist begrenzt; ein Wert von außerhalb landet an der Grenze statt im Fehler.</remarks>
    [Fact]
    public async Task Save_KeepsTheDimmingInsideItsLimits()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);
        _viewModel.BreakOverlayImageDimPercent = 95;

        await _viewModel.SaveCommand.ExecuteAsync(null);

        Settings saved = await _repository.LoadAsync(TestContext.Current.CancellationToken);
        Assert.Equal(Settings.MaxOverlayImageDimPercent, saved.BreakOverlayImageDimPercent);
    }

    /// <remarks>Zurück auf „Farbe“ behält den Bildpfad: Ein späterer Wechsel zurück findet ihn wieder.</remarks>
    [Fact]
    public async Task Save_WithColor_KeepsThePictureForLater()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);
        _viewModel.SelectOverlayBackground(OverlayBackground.Color);

        await _viewModel.SaveCommand.ExecuteAsync(null);

        Settings saved = await _repository.LoadAsync(TestContext.Current.CancellationToken);
        Assert.Equal(OverlayBackground.Color, saved.BreakOverlayBackground);
        Assert.Equal(Picture, saved.BreakOverlayImagePath);
    }

    [Fact]
    public void Limits_ComeFromTheSettings()
    {
        Assert.Equal(Settings.MinOverlayImageDimPercent, _viewModel.OverlayImageDimMin);
        Assert.Equal(Settings.MaxOverlayImageDimPercent, _viewModel.OverlayImageDimMax);
    }

    [Fact]
    public void ReportOverlayImagePickFailed_WithoutException_Throws()
        => Assert.Throws<ArgumentNullException>(() => _viewModel.ReportOverlayImagePickFailed(null!));

    [Fact]
    public void ReportOverlayImagePickFailed_OnlyLogs()
    {
        _viewModel.ReportOverlayImagePickFailed(new InvalidOperationException("Dialog gescheitert"));

        Assert.Null(_viewModel.BreakOverlayImagePath);
    }

    [Fact]
    public async Task BundledImages_ListsEveryPictureOfTheCatalogWithItsTitle()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Equal(BundledOverlayImages.All.Select(image => image.Id), _viewModel.BundledImages.Select(option => option.Id));
        Assert.All(_viewModel.BundledImages, option => Assert.Equal(_texts.GetText(BundledOverlayImages.TitleKeyPrefix + option.Id), option.Title));
    }

    /// <remarks>Ein mitgeliefertes Bild ersetzt das eigene: Der Pfad wird leer, die Kachel gilt als gewählt.</remarks>
    [Fact]
    public async Task UseBundledImage_ReplacesTheOwnPictureAndMarksTheTile()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);
        _viewModel.SelectOverlayBackground(OverlayBackground.Color);

        bool taken = _viewModel.UseBundledImage("squirrel");

        Assert.True(taken);
        Assert.True(_viewModel.IsOverlayImageSelected);
        Assert.Null(_viewModel.BreakOverlayImagePath);
        Assert.Equal("squirrel", _viewModel.BreakOverlayBundledImage);
        Assert.Equal(["squirrel"], _viewModel.BundledImages.Where(option => option.IsSelected).Select(option => option.Id));
        Assert.Equal(_texts.GetText(BundledOverlayImages.TitleKeyPrefix + "squirrel"), _viewModel.OverlayImageName);
    }

    [Fact]
    public async Task UseBundledImage_WithAnUnknownId_ChangesNothing()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);

        bool taken = _viewModel.UseBundledImage("gibt-es-nicht");

        Assert.False(taken);
        Assert.Null(_viewModel.BreakOverlayBundledImage);
        Assert.Equal(Picture, _viewModel.BreakOverlayImagePath);
    }

    [Fact]
    public async Task UseOverlayImage_AfterABundledOne_TakesTheOwnPictureAndClearsTheTile()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);
        _ = _viewModel.UseBundledImage("squirrel");

        _ = _viewModel.UseOverlayImage(@"D:\Fotos\see.png");

        Assert.Null(_viewModel.BreakOverlayBundledImage);
        Assert.DoesNotContain(_viewModel.BundledImages, option => option.IsSelected);
        Assert.Equal("see.png", _viewModel.OverlayImageName);
    }

    [Fact]
    public async Task Save_StoresTheBundledPictureByItsId()
    {
        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);
        _ = _viewModel.UseBundledImage("sea-waves");

        await _viewModel.SaveCommand.ExecuteAsync(null);

        Settings saved = await _repository.LoadAsync(TestContext.Current.CancellationToken);
        Assert.Equal(OverlayBackground.Image, saved.BreakOverlayBackground);
        Assert.Equal("sea-waves", saved.BreakOverlayBundledImage);
        Assert.Null(saved.BreakOverlayImagePath);
    }

    /// <remarks>Eine gespeicherte Kennung, die es im Katalog nicht gibt, wird beim Laden verworfen.</remarks>
    [Fact]
    public async Task Load_DropsABundledIdThatIsNotInTheCatalog()
    {
        Settings settings = await _repository.LoadAsync(TestContext.Current.CancellationToken);
        settings.BreakOverlayBundledImage = "gibt-es-nicht";
        await _repository.SaveAsync(settings, TestContext.Current.CancellationToken);

        await _viewModel.LoadAsync(TestContext.Current.CancellationToken);

        Assert.Null(_viewModel.BreakOverlayBundledImage);
        Assert.Equal(Picture, _viewModel.BreakOverlayImagePath);
    }

    /// <remarks>Das Modell der Klasse bekommt eine eigene Übersetzung; nur so lässt sich die Sprache wechseln.</remarks>
    [Fact]
    public async Task ChangingTheLanguage_RefreshesTheTitlesOfTheTiles()
    {
        FakeLocalizationService texts = new();
        using SettingsViewModel viewModel = TestSettingsViewModels.Create(
            new SettingsFakes(_repository, new FakeAutoStartService(), texts, new FakeSoundService()),
            new FakeUpdateChecker(UpdateInfo.NoUpdate(new Version(1, 0, 0))),
            new FakeUpdateInstaller());
        await viewModel.LoadAsync(TestContext.Current.CancellationToken);
        string before = viewModel.BundledImages[0].Title;

        texts.SetLanguage(Language.English);

        Assert.NotEqual(before, viewModel.BundledImages[0].Title);
        Assert.Equal(texts.GetText(BundledOverlayImages.All[0].TitleKey), viewModel.BundledImages[0].Title);
    }
}
