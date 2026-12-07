
using NUnit.Framework;
using Lively.Common.Helpers;
using System;
using System.IO;

namespace Lively.Common.Tests
{
    [TestFixture]
    public class LivelyInfoUtilTests
    {
        private string tempDirectory;

        [SetUp]
        public void Setup()
        {
            tempDirectory = Path.Combine(
                Path.GetTempPath(),
                Guid.NewGuid().ToString());

            Directory.CreateDirectory(tempDirectory);
        }

        [TearDown]
        public void Cleanup()
        {
            if (Directory.Exists(tempDirectory))
                Directory.Delete(tempDirectory, true);
        }

        private string CreateLocalizationFile(string json)
        {
            string path = Path.Combine(
                tempDirectory, "LivelyInfo.loc.json");

            File.WriteAllText(path, json);
            return path;
        }

        [Test]
        public void GetLocalized_ExistingLanguage_ReturnsCorrectTitle()
        {
            string path = CreateLocalizationFile(
                """
                {
                    "Languages": {
                        "en-US": {
                            "Title": "English Title"
                        },
                        "fr": {
                            "Title": "French Title"
                        }
                    }
                }
                """);

            var result = LivelyInfoUtil.GetLocalized(path, "en-US");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Title, Is.EqualTo("English Title"));
        }

        [Test]
        public void GetLocalized_BaseLanguageFallback_ReturnsLanguage()
        {
            string path = CreateLocalizationFile(
                """
                {
                    "Languages": {
                        "en": {
                            "Title": "English Title"
                        }
                    }
                }
                """);

            var result = LivelyInfoUtil.GetLocalized(path, "en-US");

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Title, Is.EqualTo("English Title"));
        }

        [Test]
        public void GetLocalized_MissingLanguage_ReturnsNull()
        {
            string path = CreateLocalizationFile(
                """
                {
                    "Languages": {
                        "en-US": {
                            "Title": "English Title"
                        }
                    }
                }
                """);

            var result = LivelyInfoUtil.GetLocalized(path, "de-DE");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetLocalized_MissingFile_ReturnsNull()
        {
            string path = Path.Combine(
                tempDirectory, "missing.json");

            var result = LivelyInfoUtil.GetLocalized(path, "en-US");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetLocalized_InvalidJson_ReturnsNull()
        {
            string path = CreateLocalizationFile(
                "{ invalid json }");

            var result = LivelyInfoUtil.GetLocalized(path, "en-US");

            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetLocalized_MissingLanguages_ReturnsNull()
        {
            string path = CreateLocalizationFile(
                """
                {
                    "OtherProperty": "value"
                }
                """);

            var result = LivelyInfoUtil.GetLocalized(path, "en-US");

            Assert.That(result, Is.Null);
        }
    }
}
