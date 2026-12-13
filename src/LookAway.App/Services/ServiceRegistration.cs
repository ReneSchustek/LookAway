using LookAway.Core.Enums;
using LookAway.Core.Interfaces;
using LookAway.Core.Services;
using LookAway.Data.Logging;
using LookAway.Data.Net;
using LookAway.Data.Power;
using LookAway.Data.Repositories;
using LookAway.Data.Services;
using LookAway.Data.Time;
using LookAway.Data.Update;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace LookAway.App.Services;

/// <summary>
/// Baut den DI-Container der Anwendung auf. Die Registrierung aller Dienste steht
/// hier gebündelt, damit die App-Klasse nur den Lebenszyklus verantwortet.
/// </summary>
internal static class ServiceRegistration
{
    private const string LogFolderName = "logs";
    private const string CrashFolderName = "crashes";

    /// <summary>
    /// Registriert alle Dienste (Logging, Persistenz, Timer-Engine, Update,
    /// Pause-Aktionen, Autostart, Erkennung) und liefert den fertigen Provider.
    /// </summary>
    /// <param name="dataDirectory">Datenverzeichnis (Logs, Einstellungen, Historie).</param>
    /// <param name="appVersion">Laufende Anwendungsversion (für den Update-Vergleich).</param>
    /// <param name="debugLogging">Wahr im Debug-Build: ausführlicheres Log-Level.</param>
    public static ServiceProvider Build(string dataDirectory, Version appVersion, bool debugLogging)
    {
        ServiceCollection services = new();
        Register(services, dataDirectory, appVersion, debugLogging);
        return services.BuildServiceProvider();
    }

    /// <summary>
    /// Meldet alle Dienste an, ohne den Provider zu bauen. Getrennt von <see cref="Build"/>, damit
    /// sich prüfen lässt, dass jede angemeldete Dienstart auflösbar ist.
    /// </summary>
    /// <param name="services">Die Dienstsammlung, in die registriert wird.</param>
    /// <param name="dataDirectory">Datenverzeichnis (Logs, Einstellungen, Historie).</param>
    /// <param name="appVersion">Laufende Anwendungsversion (für den Update-Vergleich).</param>
    /// <param name="debugLogging">Wahr im Debug-Build: ausführlicheres Log-Level.</param>
    internal static void Register(IServiceCollection services, string dataDirectory, Version appVersion, bool debugLogging)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        ArgumentNullException.ThrowIfNull(appVersion);

        RegisterLogging(services, dataDirectory, debugLogging);
        _ = services.AddSingleton<ISettingsRepository, JsonSettingsRepository>();

        // Timer-Momentaufnahme: setzt den Countdown nach einem Neustart in derselben
        // Windows-Sitzung (z. B. Aktualisierung) fort.
        _ = services.AddSingleton<ITimerStateStore, JsonTimerStateStore>();

        // Lokalisierung: Deutsch ist die Referenzsprache.
        _ = services.AddSingleton<ILocalizationService>(_ => new JsonLocalizationService(Language.German));

        // Erscheinungsbild (hell, dunkel oder nach Windows)
        _ = services.AddSingleton<ThemeService>();

        // Sound-Optionen
        _ = services.AddSingleton<ISoundService>(sp =>
            new SoundService(sp.GetRequiredService<ILogger<SoundService>>()));

        // Aufgaben des aufgabenbasierten Modells
        _ = services.AddSingleton<IWorkTaskRepository, JsonWorkTaskRepository>();
        _ = services.AddSingleton<CurrentWorkTaskTracker>();

        // Statistiken / History / CSV
        _ = services.AddSingleton<IBreakHistoryRepository, JsonBreakHistoryRepository>();
        _ = services.AddSingleton<CsvExporter>();
        _ = services.AddSingleton<StatisticsService>();

        // Globale Hotkeys
        _ = services.AddSingleton<IHotkeyService, WindowsHotkeyService>();

        // Pause-Aktionen
        _ = services.AddSingleton<ITopmostWindowGuard, WindowsTopmostWindowGuard>();
        _ = services.AddSingleton<IWindowFrameSuppressor, WindowsWindowFrameSuppressor>();
        _ = services.AddSingleton<IScreenDimmer>(sp => new WindowsScreenDimmer(sp.GetRequiredService<ILogger<WindowsScreenDimmer>>()));
        _ = services.AddSingleton<IOverlayImageInspector, WindowsOverlayImageInspector>();
        _ = services.AddSingleton<IMediaController>(sp => new WindowsMediaController(sp.GetRequiredService<ILogger<WindowsMediaController>>()));
        _ = services.AddSingleton<PauseActionService>();

        // Update-Prüfung und automatische Installation
        AddHttpGetClient(services);
        _ = services.AddSingleton<IUpdateChecker>(sp => new GitHubUpdateChecker(
            sp.GetRequiredService<IHttpGetClient>(),
            appVersion,
            sp.GetRequiredService<ILogger<GitHubUpdateChecker>>()));
        _ = services.AddSingleton<UpdateInstallerService>(sp => new UpdateInstallerService(
            sp.GetRequiredService<IHttpGetClient>(),
            sp.GetRequiredService<ILogger<UpdateInstallerService>>()));
        // Schmale Sicht für das Settings-ViewModel (Ein-Klick-Installation).
        _ = services.AddSingleton<IUpdateInstaller>(sp => sp.GetRequiredService<UpdateInstallerService>());
        _ = services.AddSingleton<IUpdateProcess, UpdateProcess>();
        _ = services.AddSingleton<ISetupUpdate>(sp => new SetupUpdate(
            sp.GetRequiredService<IUpdateInstaller>(),
            sp.GetRequiredService<IUpdateProcess>(),
            sp.GetRequiredService<ILogger<SetupUpdate>>()));

        // Autostart
        _ = services.AddSingleton<IAutoStartService, RegistryAutoStartService>();
        _ = services.AddSingleton<AutoStartCoordinator>();

        // Tray-Status
        _ = services.AddSingleton<TrayStatusPresenter>();

        // Idle-/Vollbild-Erkennung
        _ = services.AddSingleton<IIdleDetector, WindowsIdleDetector>();
        _ = services.AddSingleton<IFullscreenDetector, WindowsFullscreenDetector>();
        _ = services.AddSingleton<IdleDetectionService>();
        _ = services.AddSingleton<FullscreenDetectionService>();

        // Timer-Engine
        _ = services.AddSingleton<IClock, SystemClock>();
        _ = services.AddSingleton<IPowerModeWatcher, WindowsPowerModeWatcher>();
        _ = services.AddSingleton<TimerService>();
        _ = services.AddSingleton<ITimerService>(sp => sp.GetRequiredService<TimerService>());
    }

    // Protokoll, Absturzbericht und Protokollansicht. Hier stehen die Pfade und die Protokollstufe,
    // die Register selbst nicht berechnen soll, damit es nur aufzählt.
    private static void RegisterLogging(IServiceCollection services, string dataDirectory, bool debugLogging)
    {
        string logDirectory = Path.Combine(dataDirectory, LogFolderName);
        string crashDirectory = Path.Combine(logDirectory, CrashFolderName);
        LogLevel minimumLevel = debugLogging ? LogLevel.Debug : LogLevel.Information;

        _ = services.AddSingleton(_ => new RollingFileSink(logDirectory));
        _ = services.AddSingleton(sp => new RollingFileLoggerProvider(
            sp.GetRequiredService<RollingFileSink>(),
            minimumLevel,
            ownsSink: false));
        _ = services.AddSingleton<ILoggerProvider>(sp => sp.GetRequiredService<RollingFileLoggerProvider>());

        _ = services.AddLogging(builder =>
        {
            _ = builder.SetMinimumLevel(minimumLevel);
            _ = builder.AddFilter("Microsoft", LogLevel.Warning);
            _ = builder.AddFilter("System", LogLevel.Warning);
        });

        _ = services.AddSingleton<ICrashReporter>(_ => new CrashReporter(crashDirectory));
        _ = services.AddSingleton<LogService>();
        _ = services.AddSingleton<LogService>();

        // Anwendungsprotokoll für die Protokollansicht
        _ = services.AddSingleton<ILogEntryReader>(_ => new RollingFileLogReader(logDirectory));
    }

    /// <summary>
    /// Meldet den Netzwerk-Client der Update-Prüfung an: den <see cref="HttpClient"/> aus der
    /// Factory, darüber den <see cref="HttpGetClient"/> als Singleton.
    /// </summary>
    /// <param name="services">Die Dienstsammlung, in die registriert wird.</param>
    internal static void AddHttpGetClient(IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        // Der Singleton hält seinen Client für die ganze Laufzeit; einen Handler, den die Factory
        // nach Ablauf austauschen wollte, bekäme er nie zu sehen. Die Verbindungsdauer des Handlers
        // erneuert die Verbindungen, die Factory behält ihn darum unbegrenzt.
        _ = services.AddHttpClient(HttpGetClient.ClientName)
            .ConfigurePrimaryHttpMessageHandler(HttpGetClient.CreatePrimaryHandler)
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan);
        _ = services.AddSingleton<IHttpGetClient>(sp => new HttpGetClient(
            sp.GetRequiredService<IHttpClientFactory>().CreateClient(HttpGetClient.ClientName),
            sp.GetRequiredService<ILogger<HttpGetClient>>()));
    }
}
