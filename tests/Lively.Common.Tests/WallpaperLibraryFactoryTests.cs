
using NUnit.Framework;
using Lively.Common.Factories;
using Lively.Models;
using System;
using System.IO;

namespace Lively.Common.Tests
{
    [TestFixture]
    public class WallpaperLibraryFactoryTests
    {
        private string testDirectory;
        private WallpaperLibraryFactory factory;

        [SetUp]
        public void Setup()
        {
            testDirectory = Path.Combine(
                Path.GetTempPath(),
                "LivelyFactoryTests_" + Guid.NewGuid()
            );

            Directory.CreateDirectory(testDirectory);

            factory = new WallpaperLibraryFactory();
        }

        [TearDown]
        public void Cleanup()
        {
            if (Directory.Exists(testDirectory))
                Directory.Delete(testDirectory, true);
        }

        [Test]
        public void GetMetadata_MissingMetadataFile_ThrowsException()
        {
            // Arrange
            string wallpaperDirectory = Path.Combine(
                testDirectory,
                "wallpaper"
            );

            Directory.CreateDirectory(wallpaperDirectory);

            // Act and Assert
            Assert.Throws<FileNotFoundException>(
                () => factory.GetMetadata(wallpaperDirectory)
            );
        }

        [Test]
        public void CreateFromDirectory_MissingMetadata_ThrowsException()
        {
            // Arrange
            string wallpaperDirectory = Path.Combine(
                testDirectory,
                "wallpaper"
            );

            Directory.CreateDirectory(wallpaperDirectory);

            // Act and Assert
            Assert.Throws<FileNotFoundException>(
                () => factory.CreateFromDirectory(wallpaperDirectory)
            );
        }

        [Test]
        public void CreateFromMetadata_ValidMetadata_CopiesProperties()
        {
            // Arrange
            LivelyInfoModel metadata = new LivelyInfoModel
            {
                Title = "Test Wallpaper",
                Desc = "Wallpaper description",
                Author = "Test Author",
                Preview = "missing-preview.jpg",
                Thumbnail = "thumbnail.jpg"
            };

            // Act
            var result = factory.CreateFromMetadata(metadata);

            // Assert
            Assert.That(result.Title, Is.EqualTo("Test Wallpaper"));
            Assert.That(result.Desc, Is.EqualTo("Wallpaper description"));
            Assert.That(result.Author, Is.EqualTo("Test Author"));

            // Preview does not exist, so the thumbnail is used.
            Assert.That(result.ImagePath, Is.EqualTo("thumbnail.jpg"));
        }
    }
}
