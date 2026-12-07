
using NUnit.Framework;
using Lively.Common.Helpers;
using Lively.Models.LivelyControls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Lively.Common.Tests
{
    [TestFixture]
    public class LivelyPropertyUtilTests
    {
        private string testDirectory;

        [SetUp]
        public void Setup()
        {
            testDirectory = Path.Combine(
                Path.GetTempPath(),
                "LivelyPropertyTests_" + Guid.NewGuid()
            );

            Directory.CreateDirectory(testDirectory);
        }

        [TearDown]
        public void Cleanup()
        {
            if (Directory.Exists(testDirectory))
                Directory.Delete(testDirectory, true);
        }

        [Test]
        public void LoadProperty_MissingFile_DoesNotExecuteCallback()
        {
            // Arrange
            string path = Path.Combine(
                testDirectory,
                "missing.json"
            );

            bool callbackExecuted = false;

            // Act
            LivelyPropertyUtil.LoadProperty(
                path,
                control => callbackExecuted = true
            );

            // Assert
            Assert.That(callbackExecuted, Is.False);
        }

        [Test]
        public async Task LoadPropertyAsync_MissingFile_DoesNotExecuteCallback()
        {
            // Arrange
            string path = Path.Combine(
                testDirectory,
                "missing.json"
            );

            bool callbackExecuted = false;

            // Act
            await LivelyPropertyUtil.LoadProperty(
                path,
                testDirectory,
                (key, value) =>
                {
                    callbackExecuted = true;
                    return Task.CompletedTask;
                }
            );

            // Assert
            Assert.That(callbackExecuted, Is.False);
        }

        [Test]
        public void GetControls_MissingFile_ThrowsFileNotFoundException()
        {
            // Arrange
            string path = Path.Combine(
                testDirectory,
                "missing.json"
            );

            // Act and Assert
            Assert.Throws<FileNotFoundException>(
                () => LivelyPropertyUtil.GetControls(path)
            );
        }

        [Test]
        public void LocalizeControls_MissingFile_DoesNotThrow()
        {
            // Arrange
            string path = Path.Combine(
                testDirectory,
                "missing-localization.json"
            );

            Dictionary<string, ControlModel> controls = new();

            // Act and Assert
            Assert.DoesNotThrow(
                () => LivelyPropertyUtil.LocalizeControls(
                    path,
                    controls,
                    "en-US"
                )
            );
        }
    }
}
