
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.UIA3;
using NUnit.Framework;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
// Add inside LivelyUITestBase

namespace Lively.UI.Tests
{
    public abstract class LivelyUITestBase
    {
        private const string CoreMutexName =
            "LIVELY:DESKTOPWALLPAPERSYSTEM";

        protected Application App = null!;
        protected UIA3Automation Automation = null!;
        protected Window MainWindow = null!;

        private Process? CoreProcess;

        protected string? ExePath =>
            Environment.GetEnvironmentVariable("LIVELY_UI_EXE");

        protected string? CoreExePath =>
            Environment.GetEnvironmentVariable("LIVELY_CORE_EXE");

        [OneTimeTearDown]
        public void StopCoreApplication()
        {
            // Dispose the Process object to release its resources.
            // This does NOT terminate the Lively core process.
            CoreProcess?.Dispose();
            CoreProcess = null;
        }

        [OneTimeSetUp]
        public void StartCoreApplication()
        {
            // Reuse an existing core instance if available.
            if (IsCoreRunning())
            {
                TestContext.Out.WriteLine(
                    "Lively core is already running.");
                return;
            }

            if (string.IsNullOrWhiteSpace(CoreExePath) ||
                !File.Exists(CoreExePath))
            {
                Assert.Fail(
                    "Set LIVELY_CORE_EXE to the full path of Lively.exe.");
            }

            CoreProcess = Process.Start(CoreExePath!);

            Assert.That(CoreProcess, Is.Not.Null,
                "Could not start Lively core.");

            var stopwatch = Stopwatch.StartNew();

            while (stopwatch.Elapsed < TimeSpan.FromSeconds(30))
            {
                if (IsCoreRunning())
                {
                    TestContext.Out.WriteLine(
                        "Lively core started successfully.");
                    return;
                }

                if (CoreProcess.HasExited)
                {
                    Assert.Fail(
                        "Lively core exited before creating its mutex.");
                }

                Thread.Sleep(200);
            }

            Assert.Fail(
                "Timed out waiting for Lively core to start.");
        }

        private static bool IsCoreRunning()
        {
            Mutex? mutex = null;

            try
            {
                return Mutex.TryOpenExisting(
                    CoreMutexName, out mutex);
            }
            finally
            {
                mutex?.Dispose();
            }
        }

        [SetUp]
        public void StartApplication()
        {
            if (string.IsNullOrWhiteSpace(ExePath) ||
                !File.Exists(ExePath))
            {
                Assert.Fail(
                    "Set LIVELY_UI_EXE to the full path of " +
                    "Lively.UI.WinUI.exe.");
            }

            Automation = new UIA3Automation();

            App = Application.Launch(ExePath!);

            App.WaitWhileMainHandleIsMissing(
                TimeSpan.FromSeconds(30));

            MainWindow = App.GetMainWindow(Automation)!;

            Assert.That(MainWindow, Is.Not.Null,
                "Lively's main window did not appear.");
        }

        [TearDown]
        public void StopApplication()
        {
            try
            {
                if (App != null && !App.HasExited)
                {
                    App.Close();
                }
            }
            catch (InvalidOperationException)
            {
                // Application already exited.
            }
            finally
            {
                Automation?.Dispose();
            }
        }

        protected AutomationElement? FindByName(string name)
        {
            return MainWindow.FindFirstDescendant(
                cf => cf.ByName(name));
        }

        protected void ClickByName(string name)
        {
            var element = FindByName(name);

            Assert.That(element, Is.Not.Null,
                $"Could not find UI element named '{name}'.");

            element!.Click();
        }

                
        protected string TestImagePath =>
            Path.GetFullPath(
                Path.Combine(
                    TestContext.CurrentContext.TestDirectory,
                    "..", "..", "..", "..",
                    "TestData",
                    "ValidImages",
                    "test.jpg"));

        protected void OpenAddWallpaper()
        {
            MainWindow.SetForeground();
            Thread.Sleep(500);

            var addButton = FindByName("Add Wallpaper");

            Assert.That(addButton, Is.Not.Null,
                "Add Wallpaper button was not found.");

            addButton!.Patterns.Invoke.Pattern.Invoke();

            Thread.Sleep(1000);
        }


                
        protected void ImportTestWallpaper()
        {
            Assert.That(File.Exists(TestImagePath), Is.True,
                $"Test image not found: {TestImagePath}");

            OpenAddWallpaper();

            var addWindow = MainWindow.FindFirstDescendant(
                cf => cf.ByName("Add Wallpaper")
                    .And(cf.ByControlType(ControlType.Window)));

            Assert.That(addWindow, Is.Not.Null,
                "Add Wallpaper popup was not found.");

            var chooseFile = addWindow!.FindFirstDescendant(
                cf => cf.ByName("Choose a file"));

            Assert.That(chooseFile, Is.Not.Null,
                "Choose a file button was not found.");

            MainWindow.SetForeground();
            chooseFile!.Click();

            Thread.Sleep(3000);

            // Select the test image in the Windows file picker.
            SelectTestImageInFilePicker();

            Thread.Sleep(2000);

            // Check whether the Add Wallpaper dialog is still open.
            var dialogStillOpen = MainWindow.FindFirstDescendant(
                cf => cf.ByName("Add Wallpaper")
                    .And(cf.ByControlType(ControlType.Window)));

            TestContext.Out.WriteLine(
                $"Add Wallpaper dialog still open: {dialogStillOpen != null}");

            if (dialogStillOpen != null)
            {
                foreach (var element in dialogStillOpen.FindAllDescendants())
                {
                    TestContext.Out.WriteLine(
                        $"{element.ControlType} | '{element.Name}'");
                }
            }
        }


        protected void RemoveTestWallpaper()
        {
            var wallpaper = FindByName("test.jpg");

            if (wallpaper == null)
                return;

            wallpaper.RightClick();

            Thread.Sleep(500);

            var deleteOption = MainWindow.FindFirstDescendant(
                cf => cf.ByName("Delete"));

            if (deleteOption != null)
            {
                deleteOption.Click();
                Thread.Sleep(500);
            }
        }

        
        protected void SelectTestImageInFilePicker()
        {
            Thread.Sleep(1500);

            // Focus the filename field.
            Keyboard.Press(VirtualKeyShort.ALT);
            Keyboard.Type("n");
            Keyboard.Release(VirtualKeyShort.ALT);

            Thread.Sleep(500);

            // Select and clear existing text.
            Keyboard.Press(VirtualKeyShort.CONTROL);
            Keyboard.Type("a");
            Keyboard.Release(VirtualKeyShort.CONTROL);

            Thread.Sleep(300);

            // Enter the test image path.
            Keyboard.Type(TestImagePath);

            Thread.Sleep(1000);

            TestContext.Out.WriteLine(
                $"Attempted filename: {TestImagePath}");

            // Submit the file selection.
            Keyboard.Press(VirtualKeyShort.ENTER);

            Thread.Sleep(4000);
        }


        protected void SelectFileInFilePicker(string filePath)
        {
            Assert.That(File.Exists(filePath), Is.True,
                $"File not found: {filePath}");

            Thread.Sleep(1500);

            // Focus the file name field.
            Keyboard.TypeSimultaneously(
                VirtualKeyShort.ALT,
                VirtualKeyShort.KEY_N);

            // Enter the requested file path.
            Keyboard.Type(filePath);

            // Submit the selection.
            Keyboard.Press(VirtualKeyShort.RETURN);

            Thread.Sleep(3000);
        }
    }
}
