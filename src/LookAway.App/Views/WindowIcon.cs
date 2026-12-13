using System.Diagnostics.CodeAnalysis;
using Microsoft.UI.Windowing;

namespace LookAway.App.Views;

/// <summary>
/// Setzt das LookAway-Logo als Symbol in der Titelleiste und im Fensterkopf. WinUI zeigt für ein
/// Fenster ohne eigenes Symbol das Standardbild, auch wenn die EXE ein Logo trägt.
/// </summary>
[ExcludeFromCodeCoverage(Justification = "Ein Aufruf an AppWindow; braucht ein echtes Fenster.")]
internal static class WindowIcon
{
    private const string IconPath = "Assets/AppIcon.ico";

    /// <summary>Setzt das Logo für <paramref name="window"/>.</summary>
    /// <param name="window">Das Fenster, dessen Titelleiste das Logo zeigen soll.</param>
    public static void Apply(AppWindow window)
    {
        ArgumentNullException.ThrowIfNull(window);
        window.SetIcon(IconPath);
    }
}
