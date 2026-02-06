using System;
using System.IO;
using System.Threading;
using NUnit.Framework;
using WpfPilot;

namespace SimpleWpfApp.Tests;

[TestFixture]
[NonParallelizable] // UI automation tests should not run concurrently by default.
[Apartment(ApartmentState.STA)]
public class UiTests
{
    [Test]
    public void Clicking_OK_sets_result_label()
    {
        // WPF Pilot requires the test TargetFramework to match the app TargetFramework.
        // Build the app first so the exe exists in bin/{Debug|Release}/net8.0-windows/.
        var exePath = GetAppExePath();

        using var appDriver = AppDriver.Launch(exePath);

        // Clear and type a name.
        appDriver.GetElement(x => x["Name"] == "UserNameTextBox")
            .SetProperty("Text", "")
            .Type("Meowcat");

        // Click OK.
        appDriver.GetElement(x => x["Name"] == "OkButton").Click();

        // Assert the result text.
        var el = appDriver.GetElement(x => x["Name"] == "ResultLabel");
        var result = el["Content"].To<string>();
        Assert.AreEqual("Hello, Meowcat!", result);

    }


    private static string GetAppExePath()
    {
        // Test assembly output: .../SimpleWpfApp.Tests/bin/{Config}/net8.0-windows/
        // App output:          .../SimpleWpfApp/bin/{Config}/net8.0-windows/SimpleWpfApp.exe
        var baseDir = AppContext.BaseDirectory;

        var config = baseDir.Contains($"{Path.DirectorySeparatorChar}Release{Path.DirectorySeparatorChar}", StringComparison.OrdinalIgnoreCase)
            ? "Release"
            : "Debug";

        var exePath = Path.GetFullPath(Path.Combine(
            baseDir,
            "..", "..", "..", "..",
            "SimpleWpfApp",
            "bin", config, "net8.0-windows",
            "SimpleWpfApp.exe"));

        if (!File.Exists(exePath))
        {
            throw new FileNotFoundException(
                $"Could not find app exe at '{exePath}'. Build SimpleWpfApp ({config}) before running tests.",
                exePath);
        }

        return exePath;
    }
}
