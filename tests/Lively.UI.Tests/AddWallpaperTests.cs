using System;
using System.Threading;
using NUnit.Framework;

namespace Lively.UI.Tests
{
    [TestFixture]
    public class AddWallpaperTests : LivelyUITestBase
    {
        [Test]
        public void AddWallpaper_PageContainsFileBrowseControl()
        {
            var addButton = FindByName("Add Wallpaper");

            Assert.That(addButton, Is.Not.Null,
                "Add Wallpaper button was not found.");

            Assert.That(addButton!.Patterns.Invoke.IsSupported, Is.True,
                "Add Wallpaper button does not support Invoke.");

            addButton.Patterns.Invoke.Pattern.Invoke();

            Thread.Sleep(1000);

            // Search the main window's entire UI Automation tree.
            var addWallpaperWindow = MainWindow.FindFirstDescendant(
                cf => cf.ByName("Add Wallpaper")
                    .And(cf.ByControlType(FlaUI.Core.Definitions.ControlType.Window)));

            Assert.That(addWallpaperWindow, Is.Not.Null,
                "Add Wallpaper popup was not found.");

            var chooseFileButton = addWallpaperWindow!.FindFirstDescendant(
                cf => cf.ByName("Choose a file"));

            Assert.That(chooseFileButton, Is.Not.Null,
                "Choose a file button was not found.");
        }

        [Test]
        public void AddWallpaper_PageContainsUrlInput()
        {
            ClickByName("Add Wallpaper");

            var urlInput = FindByName("Enter URL");

            Assert.That(urlInput, Is.Not.Null);
        }

        [Test]
        public void AddWallpaper_ImportsTestImage()
        {
            ImportTestWallpaper();

            // Print the Library items so we can identify
            // the accessible name assigned to the imported image.
            Thread.Sleep(1000);

            var items = MainWindow.FindAllDescendants(
                cf => cf.ByControlType(
                    FlaUI.Core.Definitions.ControlType.ListItem));

            foreach (var item in items)
            {
                TestContext.Out.WriteLine(
                    $"Wallpaper: {item.Name}");
            }

            Assert.That(items.Length, Is.GreaterThan(0),
                "No wallpapers were found after importing.");
        }
    }
}
