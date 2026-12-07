
using NUnit.Framework;

namespace Lively.UI.Tests
{
    [TestFixture]
    public class ApplicationLaunchTests : LivelyUITestBase
    {
        [Test]
        public void ApplicationLaunch_MainWindowExists()
        {
            Assert.That(MainWindow, Is.Not.Null);
            Assert.That(MainWindow.IsAvailable, Is.True);
        }

        [Test]
        public void ApplicationLaunch_MainWindowHasContent()
        {
            var elements = MainWindow.FindAllDescendants();

            Assert.That(elements.Length, Is.GreaterThan(0),
                "The main window appears to be empty.");
        }

        
        [Test]
        public void PrintMainWindowControls()
        {
            var windows = App.GetAllTopLevelWindows(Automation);

            TestContext.Out.WriteLine(
                $"Number of top-level windows: {windows.Length}");

            for (int i = 0; i < windows.Length; i++)
            {
                var window = windows[i];

                TestContext.Out.WriteLine($"\nWINDOW {i}");

                PrintElement(window, 0);

                var descendants = window.FindAllDescendants();

                foreach (var element in descendants)
                {
                    PrintElement(element, 1);
                }
            }
        }

        private void PrintElement(
            FlaUI.Core.AutomationElements.AutomationElement element,
            int depth)
        {
            string indentation = new string(' ', depth * 2);

            string controlType;
            string name;

            try
            {
                controlType = element.ControlType.ToString();
            }
            catch (Exception)
            {
                controlType = "<unsupported>";
            }

            try
            {
                name = element.Name ?? "";
            }
            catch (FlaUI.Core.Exceptions.PropertyNotSupportedException)
            {
                name = "<Name unsupported>";
            }

            TestContext.Out.WriteLine(
                $"{indentation}{controlType} | {name}");
        }

    }
}
