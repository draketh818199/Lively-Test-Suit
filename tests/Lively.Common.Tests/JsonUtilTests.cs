
using NUnit.Framework;
using Lively.Common.Helpers.Storage;
using Newtonsoft.Json.Linq;
using System;
using System.IO;

namespace Lively.Common.Tests
{
    [TestFixture]
    public class JsonUtilTests
    {
        private string testDirectory;

        [SetUp]
        public void Setup()
        {
            // Create a unique temporary directory for each test.
            testDirectory = Path.Combine(
                Path.GetTempPath(),
                "LivelyTests_" + Guid.NewGuid()
            );

            Directory.CreateDirectory(testDirectory);
        }

        [TearDown]
        public void Cleanup()
        {
            // Remove temporary files after each test.
            if (Directory.Exists(testDirectory))
            {
                Directory.Delete(testDirectory, true);
            }
        }

        [Test]
        public void Write_ValidJson_CreatesFile()
        {
            // Arrange
            string filePath = Path.Combine(
                testDirectory,
                "test.json"
            );

            JObject json = new JObject
            {
                ["name"] = "Test Wallpaper",
                ["type"] = "video"
            };

            // Act
            JsonUtil.Write(filePath, json);

            // Assert
            Assert.That(File.Exists(filePath), Is.True);
        }

        [Test]
        public void Write_ValidJson_SavesCorrectData()
        {
            // Arrange
            string filePath = Path.Combine(
                testDirectory,
                "test.json"
            );

            JObject json = new JObject
            {
                ["name"] = "Test Wallpaper",
                ["volume"] = 75
            };

            // Act
            JsonUtil.Write(filePath, json);

            // Assert
            string fileContents = File.ReadAllText(filePath);
            JObject savedJson = JObject.Parse(fileContents);

            Assert.That(
                savedJson["name"]?.ToString(),
                Is.EqualTo("Test Wallpaper")
            );

            Assert.That(
                (int)savedJson["volume"],
                Is.EqualTo(75)
            );
        }

        [Test]
        public void Write_ExistingFile_OverwritesPreviousData()
        {
            // Arrange
            string filePath = Path.Combine(
                testDirectory,
                "test.json"
            );

            File.WriteAllText(
                filePath,
                "{\"name\":\"Old Wallpaper\"}"
            );

            JObject newJson = new JObject
            {
                ["name"] = "New Wallpaper"
            };

            // Act
            JsonUtil.Write(filePath, newJson);

            // Assert
            JObject savedJson = JObject.Parse(
                File.ReadAllText(filePath)
            );

            Assert.That(
                savedJson["name"]?.ToString(),
                Is.EqualTo("New Wallpaper")
            );
        }

        [Test]
        public void Write_NestedJson_PreservesNestedData()
        {
            // Arrange
            string filePath = Path.Combine(
                testDirectory,
                "nested.json"
            );

            JObject json = new JObject
            {
                ["wallpaper"] = new JObject
                {
                    ["name"] = "Wallpaper 1",
                    ["settings"] = new JObject
                    {
                        ["volume"] = 50,
                        ["muted"] = false
                    }
                }
            };

            // Act
            JsonUtil.Write(filePath, json);

            // Assert
            JObject savedJson = JObject.Parse(
                File.ReadAllText(filePath)
            );

            Assert.That(
                (int)savedJson["wallpaper"]["settings"]["volume"],
                Is.EqualTo(50)
            );

            Assert.That(
                (bool)savedJson["wallpaper"]["settings"]["muted"],
                Is.False
            );
        }
    }
}
