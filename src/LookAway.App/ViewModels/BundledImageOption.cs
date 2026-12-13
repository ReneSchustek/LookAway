using CommunityToolkit.Mvvm.ComponentModel;

namespace LookAway.App.ViewModels;

/// <summary>
/// Eine Kachel der Bildauswahl: ein mitgeliefertes Hintergrundbild mit Titel in der aktuellen Sprache,
/// Vorschaubild und dem Vermerk, ob es gerade gewählt ist.
/// </summary>
internal sealed partial class BundledImageOption : ObservableObject
{
    private readonly Func<string> _titleFactory;

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    /// <summary>Erzeugt die Kachel.</summary>
    /// <param name="id">Kennung des Bilds aus <c>BundledOverlayImages</c>.</param>
    /// <param name="titleFactory">Liefert den Titel in der aktuellen Sprache.</param>
    /// <param name="previewPath">Pfad des Bilds für die Vorschau, oder <c>null</c>, wenn die Datei fehlt.</param>
    public BundledImageOption(string id, Func<string> titleFactory, string? previewPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentNullException.ThrowIfNull(titleFactory);

        Id = id;
        _titleFactory = titleFactory;
        Title = titleFactory();
        PreviewUri = previewPath is null ? null : new Uri(previewPath);
    }

    /// <summary>Kennung des Bilds.</summary>
    public string Id { get; }

    /// <summary>Titel in der aktuellen Sprache.</summary>
    public string Title { get; private set; }

    /// <summary>Adresse des Bilds für die Vorschau, oder <c>null</c> ohne Datei.</summary>
    public Uri? PreviewUri { get; }

    /// <summary>Holt den Titel nach einem Sprachwechsel neu.</summary>
    public void RefreshTitle()
    {
        Title = _titleFactory();
        OnPropertyChanged(nameof(Title));
    }
}
