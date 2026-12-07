
using NUnit.Framework;
using Lively.Common.Extensions;
using System.Runtime.Serialization;

namespace Lively.Common.Tests
{
    [TestFixture]
    public class EnumExtensionsTests
    {
        private enum TestWallpaperType
        {
            [EnumMember(Value = "video_wallpaper")]
            Video,

            [EnumMember(Value = "image_wallpaper")]
            Image,

            Unknown
        }

        [Test]
        public void GetAttrValue_EnumWithAttribute_ReturnsAttributeValue()
        {
            // Arrange
            var value = TestWallpaperType.Video;

            // Act
            string result = value.GetAttrValue();

            // Assert
            Assert.That(result, Is.EqualTo("video_wallpaper"));
        }

        [Test]
        public void GetAttrValue_EnumWithoutAttribute_ReturnsNull()
        {
            // Arrange
            var value = TestWallpaperType.Unknown;

            // Act
            string result = value.GetAttrValue();

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public void GetAttrValue_DifferentAttribute_ReturnsCorrectValue()
        {
            // Arrange
            var value = TestWallpaperType.Image;

            // Act
            string result = value.GetAttrValue();

            // Assert
            Assert.That(result, Is.EqualTo("image_wallpaper"));
        }
    }
}
