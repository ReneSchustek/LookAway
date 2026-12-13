using LookAway.Data.Logging;

namespace LookAway.Data.Tests;

/// <summary>
/// Integrationstests für den <see cref="CrashReporter"/> auf einem echten Verzeichnis. Sie
/// verhindern zweierlei: dass ein Absturz unbemerkt bleibt, weil die Erkennung „ungelesen“
/// falsch rechnet, und dass der Bericht den Benutzernamen enthält oder beim Schreiben selbst
/// einen zweiten Absturz auslöst.
/// </summary>
public sealed class CrashReporterTests : IDisposable
{
    private readonly string _crashDirectory;

    /// <summary>
    /// Legt für jeden Test ein eigenes Temp-Verzeichnis an.
    /// </summary>
    public CrashReporterTests()
    {
        _crashDirectory = Path.Combine(Path.GetTempPath(), "LookAway.Crashes.IT." + Guid.NewGuid().ToString("N"));
    }

    /// <summary>
    /// Räumt das Temp-Verzeichnis nach dem Test wieder ab.
    /// </summary>
    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_crashDirectory))
            {
                Directory.Delete(_crashDirectory, recursive: true);
            }
        }
        catch (IOException)
        {
        }
    }

    // Verlegt alle bisherigen Absturzdateien in die Vergangenheit; ersetzt das Warten auf die Dateizeit.
    private void BackdateCrashFiles(TimeSpan by)
    {
        foreach (string file in Directory.EnumerateFiles(_crashDirectory, "crash-*.json"))
        {
            File.SetLastWriteTimeUtc(file, File.GetLastWriteTimeUtc(file) - by);
        }
    }

    [Fact]
    public void Report_CreatesJsonFileInDirectory()
    {
        CrashReporter reporter = new(_crashDirectory);
        InvalidOperationException ex = new("kapow");

        reporter.Report(ex, "TestSource");

        string[] files = Directory.GetFiles(_crashDirectory, "crash-*.json");
        _ = Assert.Single(files);
    }

    [Fact]
    public void Report_PersistsEssentialFields()
    {
        CrashReporter reporter = new(_crashDirectory);
        InvalidOperationException ex = new("kapow");

        reporter.Report(ex, "TestSource");

        string file = Directory.GetFiles(_crashDirectory, "crash-*.json").Single();
        string json = File.ReadAllText(file);

        Assert.Contains("\"source\": \"TestSource\"", json, StringComparison.Ordinal);
        Assert.Contains("\"exceptionType\":", json, StringComparison.Ordinal);
        Assert.Contains("InvalidOperationException", json, StringComparison.Ordinal);
        Assert.Contains("\"managedThreadId\":", json, StringComparison.Ordinal);
        Assert.Contains("\"osVersion\":", json, StringComparison.Ordinal);
        Assert.Contains("\"runtimeVersion\":", json, StringComparison.Ordinal);
        Assert.Contains("\"timestamp\":", json, StringComparison.Ordinal);
    }

    [Fact]
    public void Report_SanitizesUserNameInStackTrace()
    {
        LogMessageSanitizer sanitizer = new(
            @"C:\Users\testuser\AppData\Local",
            @"C:\Users\testuser\AppData\Roaming",
            @"C:\Users\testuser",
            "testuser");
        CrashReporter reporter = new(_crashDirectory, sanitizer);
        InvalidOperationException ex = new(@"User testuser im Pfad C:\Users\testuser\Documents");

        reporter.Report(ex, "TestSource");

        string json = File.ReadAllText(Directory.GetFiles(_crashDirectory, "crash-*.json").Single());
        Assert.DoesNotContain("testuser", json, StringComparison.Ordinal);
        Assert.Contains("<user>", json, StringComparison.Ordinal);
    }

    [Fact]
    public void HasUnresolvedCrashes_ReturnsFalseWhenNoCrashesExist()
    {
        CrashReporter reporter = new(_crashDirectory);

        Assert.False(reporter.HasUnresolvedCrashes());
    }

    [Fact]
    public void HasUnresolvedCrashes_ReturnsTrueAfterReport()
    {
        CrashReporter reporter = new(_crashDirectory);
        reporter.Report(new InvalidOperationException("x"), "TestSource");

        Assert.True(reporter.HasUnresolvedCrashes());
    }

    [Fact]
    public void MarkResolved_HidesExistingCrashes()
    {
        CrashReporter reporter = new(_crashDirectory);
        reporter.Report(new InvalidOperationException("x"), "TestSource");
        Assert.True(reporter.HasUnresolvedCrashes());

        // Statt auf die Auflösung der Dateizeit zu warten, liegt der Absturz eine Minute zurück.
        BackdateCrashFiles(TimeSpan.FromMinutes(1));
        reporter.MarkResolved();

        Assert.False(reporter.HasUnresolvedCrashes());
    }

    [Fact]
    public void NewCrashAfterMarkResolved_BecomesUnresolved()
    {
        CrashReporter reporter = new(_crashDirectory);
        reporter.Report(new InvalidOperationException("x"), "FirstSource");
        BackdateCrashFiles(TimeSpan.FromMinutes(2));
        reporter.MarkResolved();
        string ackPath = Path.Combine(_crashDirectory, ".acknowledged");
        File.SetLastWriteTimeUtc(ackPath, File.GetLastWriteTimeUtc(ackPath).AddMinutes(-1));
        Assert.False(reporter.HasUnresolvedCrashes());

        reporter.Report(new InvalidOperationException("y"), "SecondSource");

        Assert.True(reporter.HasUnresolvedCrashes());
    }

    [Fact]
    public void Report_RejectsNullException()
    {
        CrashReporter reporter = new(_crashDirectory);

        _ = Assert.Throws<ArgumentNullException>(
            () => reporter.Report(null!, "TestSource"));
    }

    [Fact]
    public void Report_RejectsBlankSource()
    {
        CrashReporter reporter = new(_crashDirectory);

        _ = Assert.Throws<ArgumentException>(
            () => reporter.Report(new InvalidOperationException("x"), "  "));
    }

    [Fact]
    public void Report_DoesNotCrashWhenDirectoryIsInvalid()
    {
        // Pfad mit ungültigen Zeichen — Directory.CreateDirectory wirft, was geschluckt werden muss.
        CrashReporter reporter = new(@"C:\This\Path\Does\Not\Exist\__InvalidChar__\\?invalid?");

        // Test-Erwartung: Methode wirft NICHT.
        reporter.Report(new InvalidOperationException("x"), "TestSource");
    }

    /// <remarks>
    /// Das Verzeichnis bleibt bestehen, nachdem der letzte Bericht von Hand gelöscht
    /// wurde. Ein leeres Verzeichnis ist kein offener Absturz.
    /// </remarks>
    [Fact]
    public void HasUnresolvedCrashes_WithEmptyDirectory_ReturnsFalse()
    {
        _ = Directory.CreateDirectory(_crashDirectory);
        CrashReporter reporter = new(_crashDirectory);

        Assert.False(reporter.HasUnresolvedCrashes());
    }

    /// <remarks>
    /// Beim Berichten wird der Bestätigungsvermerk gelöscht, sodass der Vergleich der
    /// Zeitstempel im eigenen Ablauf nie greift. Er greift, wenn der Absturz von
    /// woanders kommt — von einer zweiten Instanz oder aus einer gesicherten Ablage.
    /// Ohne diesen Vergleich bliebe ein solcher Absturz unbemerkt.
    /// </remarks>
    [Fact]
    public void HasUnresolvedCrashes_WithForeignCrashNewerThanMarker_ReturnsTrue()
    {
        _ = Directory.CreateDirectory(_crashDirectory);
        DateTime marker = new(2026, 8, 11, 12, 0, 0, DateTimeKind.Utc);

        string ackPath = Path.Combine(_crashDirectory, ".acknowledged");
        File.WriteAllText(ackPath, "bestätigt");
        File.SetLastWriteTimeUtc(ackPath, marker);

        string crashPath = Path.Combine(_crashDirectory, "crash-20260811-120000-000.json");
        File.WriteAllText(crashPath, "{}");
        File.SetLastWriteTimeUtc(crashPath, marker.AddMinutes(5));

        Assert.True(new CrashReporter(_crashDirectory).HasUnresolvedCrashes());
    }

    /// <remarks>
    /// Umgekehrt: Ein Absturz, der älter ist als der Vermerk, wurde bereits gesehen.
    /// </remarks>
    [Fact]
    public void HasUnresolvedCrashes_WithForeignCrashOlderThanMarker_ReturnsFalse()
    {
        _ = Directory.CreateDirectory(_crashDirectory);
        DateTime marker = new(2026, 8, 11, 12, 0, 0, DateTimeKind.Utc);

        string crashPath = Path.Combine(_crashDirectory, "crash-20260811-120000-000.json");
        File.WriteAllText(crashPath, "{}");
        File.SetLastWriteTimeUtc(crashPath, marker.AddMinutes(-5));

        string ackPath = Path.Combine(_crashDirectory, ".acknowledged");
        File.WriteAllText(ackPath, "bestätigt");
        File.SetLastWriteTimeUtc(ackPath, marker);

        Assert.False(new CrashReporter(_crashDirectory).HasUnresolvedCrashes());
    }

    /// <remarks>
    /// Ohne Verzeichnis gab es nie einen Absturz — es dafür anzulegen wäre verkehrt.
    /// </remarks>
    [Fact]
    public void MarkResolved_WithoutDirectory_CreatesNothing()
    {
        new CrashReporter(_crashDirectory).MarkResolved();

        Assert.False(Directory.Exists(_crashDirectory));
    }

    [Fact]
    public void MarkResolved_WithLockedMarker_IsIgnored()
    {
        _ = Directory.CreateDirectory(_crashDirectory);
        CrashReporter reporter = new(_crashDirectory);
        using LockedFile locked = new(Path.Combine(_crashDirectory, ".acknowledged"));

        Exception? thrown = Record.Exception(reporter.MarkResolved);

        Assert.Null(thrown);
    }
}
