
using NUnit.Framework;
using FlaUI.Core.Definitions;
using FlaUI.Core.Input;
using FlaUI.Core.WindowsAPI;
using FlaUI.Core.AutomationElements;
using System;
using System.Threading;

namespace Lively.UI.Tests
{
    [TestFixture]
    public class RemoveWallpaperTests : LivelyUITestBase
    {
        private static string GetSafeName(AutomationElement element)
        {
            try
            {
                return element.Name;
            }
            catch
            {
                return "<Name not supported>";
            }
        }

        [Test]
        public void RemoveWallpaper_ContextMenuContainsDelete()
        {
            // Bring Lively to the foreground before interacting with it.
            MainWindow.SetForeground();
            Thread.Sleep(1000);

            // Find an existing wallpaper.
            var wallpaper = FindByName("Fluids");

            Assert.That(wallpaper, Is.Not.Null,
                "The Fluids wallpaper was not found.");

            // Open its context menu.
            wallpaper!.RightClick();
            Thread.Sleep(1000);

            // Search the desktop for the Delete option.
            var desktop = Automation.GetDesktop();

            var deleteOption = desktop.FindFirstDescendant(
                cf => cf.ByName("Delete"));

            if (deleteOption == null)
            {
                TestContext.Out.WriteLine(
                    "Delete was not found. Inspecting desktop windows:");

                var windows = desktop.FindAllChildren(
                    cf => cf.ByControlType(ControlType.Window));

                foreach (var window in windows)
                {
                    TestContext.Out.WriteLine(
                        $"Window: '{GetSafeName(window)}'");

                    foreach (var element in window.FindAllDescendants())
                    {
                        TestContext.Out.WriteLine(
                            $"  {element.ControlType} | " +
                            $"'{GetSafeName(element)}'");
                    }
                }
            }

            Assert.That(deleteOption, Is.Not.Null,
                "The wallpaper context menu did not contain Delete.");

            // Close the context menu without deleting anything.
            Keyboard.Press(VirtualKeyShort.ESC);
        }
    }
}
