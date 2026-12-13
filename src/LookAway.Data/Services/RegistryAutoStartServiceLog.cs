using Microsoft.Extensions.Logging;

namespace LookAway.Data.Services;

/// <summary>
/// Source-generierte Logging-Methoden für den
/// <see cref="RegistryAutoStartService"/>.
/// </summary>
/// <remarks>
/// Source-generierte <c>LoggerMessage</c>-Methoden vermeiden Boxing und
/// String-Allocation (CA1848) und liefern strukturierte Properties.
/// </remarks>
internal static partial class RegistryAutoStartServiceLog
{
    [LoggerMessage(
        EventId = 3050,
        Level = LogLevel.Information,
        Message = "Autostart-Eintrag {ValueName} geschrieben.")]
    public static partial void Enabled(ILogger logger, string valueName);

    [LoggerMessage(
        EventId = 3051,
        Level = LogLevel.Information,
        Message = "Autostart-Eintrag {ValueName} entfernt.")]
    public static partial void Disabled(ILogger logger, string valueName);

    [LoggerMessage(
        EventId = 3052,
        Level = LogLevel.Debug,
        Message = "Autostart-Eintrag {ValueName} ist bereits aktuell; kein Schreibvorgang nötig.")]
    public static partial void AlreadyCurrent(ILogger logger, string valueName);

    [LoggerMessage(
        EventId = 3053,
        Level = LogLevel.Debug,
        Message = "Autostart-Eintrag {ValueName} zeigt auf eine vorhandene Datei; Pfad bleibt unverändert.")]
    public static partial void TargetExists(ILogger logger, string valueName);
}
