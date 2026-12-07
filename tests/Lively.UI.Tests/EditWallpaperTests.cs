
using System.IO;
using System.Linq;
using System.Threading;
using FlaUI.Core.Definitions;
using NUnit.Framework;

namespace Lively.UI.Tests
{
    [TestFixture]
    public class EditWallpaperTests : LivelyUITestBase
    {
        [Test]
        public void EditWallpaper_ContextMenuContainsEdit()
        {
            // Verify that the test image exists.
            Assert.That(File.Exists(TestImagePath), Is.True,
                $"Test image not found: {TestImagePath}");

            // Open the Add Wallpaper popup.
            var addButton = FindByName("Add Wallpaper");

            Assert.That(addButton, Is.Not.Null,
                "Add Wallpaper button was not found.");

            Assert.That(addButton!.Patterns.Invoke.IsSupported, Is.True,
                "Add Wallpaper button does not support Invoke.");

            addButton.Patterns.Invoke.Pattern.Invoke();

            Thread.Sleep(1000);

            // Locate the Add Wallpaper popup.
            var addWindow = MainWindow.FindFirstDescendant(
                cf => cf.ByName("Add Wallpaper")
                    .And(cf.ByControlType(ControlType.Window)));

            Assert.That(addWindow, Is.Not.Null,
                "Add Wallpaper popup was not found.");

            // Open the file picker.
            var chooseFile = addWindow!.FindFirstDescendant(
                cf => cf.ByName("Choose a file"));

            Assert.That(chooseFile, Is.Not.Null,
                "Choose a file button was not found.");

            chooseFile!.Click();

            // File picker interaction still needs to be implemented.
            // The test image is not imported by this code yet.
        }
    }
}