
using NUnit.Framework;
using System;
using System.IO;
using System.Threading;
using FlaUI.Core.Definitions;

namespace Lively.UI.Tests
{
    [TestFixture]
    public class UnsupportedWallpaperTests : LivelyUITestBase
    {
        private string? TestDataDirectory =>
            Environment.GetEnvironmentVariable("LIVELY_TEST_DATA");

        [TestCase("corrupted.jpg")]
        [TestCase("unsupported.pdf")]
        public void UnsupportedWallpaper_ApplicationDoesNotCrash(
            string fileName)
        {
            Assert.That(Directory.Exists(TestDataDirectory), Is.True,
                "Set LIVELY_TEST_DATA to your test-data directory.");

            string filePath = Path.Combine(
                TestDataDirectory!,
                "InvalidImages",
                fileName);

            Assert.That(File.Exists(filePath), Is.True,
                $"Test file was not found: {filePath}");

            // Open the Add Wallpaper popup.
            OpenAddWallpaper();

            // Find the popup inside the main window.
            var addWindow = MainWindow.FindFirstDescendant(
                cf => cf.ByName("Add Wallpaper")
                    .And(cf.ByControlType(ControlType.Window)));

            Assert.That(addWindow, Is.Not.Null,
                "Add Wallpaper popup was not found.");

            // Find the file-selection button inside the popup.
            var chooseFile = addWindow!.FindFirstDescendant(
                cf => cf.ByName("Choose a file"));

            Assert.That(chooseFile, Is.Not.Null,
                "Choose a file button was not found.");

            chooseFile!.Click();

            // Select the invalid file in the Windows file picker.
            SelectFileInFilePicker(filePath);

            // Verify Lively remains open after attempting the import.
            Assert.That(MainWindow.IsAvailable, Is.True,
                "Lively closed or crashed during the import attempt.");

            Assert.That(MainWindow.IsAvailable, Is.True,
                "Lively closed or crashed during the import attempt.");
        }
    }
}
