
using NUnit.Framework;
using Lively.Common.Extensions;
using Lively.Models.Enums;

namespace Lively.Common.Tests
{
    [TestFixture]
    public class WallpaperExtensionsTests
    {
        [TestCase(WallpaperType.url, true)]
        [TestCase(WallpaperType.videostream, true)]
        [TestCase(WallpaperType.picture, false)]
        [TestCase(WallpaperType.video, false)]
        public void IsOnlineWallpaper_ReturnsExpectedResult(
            WallpaperType type, bool expected)
        {
            Assert.That(type.IsOnlineWallpaper(), Is.EqualTo(expected));
        }

        [TestCase(WallpaperType.web, true)]
        [TestCase(WallpaperType.webaudio, true)]
        [TestCase(WallpaperType.url, true)]
        [TestCase(WallpaperType.picture, false)]
        public void IsWebWallpaper_ReturnsExpectedResult(
            WallpaperType type, bool expected)
        {
            Assert.That(type.IsWebWallpaper(), Is.EqualTo(expected));
        }

        [TestCase(WallpaperType.video, true)]
        [TestCase(WallpaperType.videostream, true)]
        [TestCase(WallpaperType.gif, false)]
        [TestCase(WallpaperType.picture, false)]
        public void IsVideoWallpaper_ReturnsExpectedResult(
            WallpaperType type, bool expected)
        {
            Assert.That(type.IsVideoWallpaper(), Is.EqualTo(expected));
        }

        [TestCase(WallpaperType.app, true)]
        [TestCase(WallpaperType.unity, true)]
        [TestCase(WallpaperType.godot, true)]
        [TestCase(WallpaperType.picture, false)]
        [TestCase(WallpaperType.video, false)]
        public void IsApplicationWallpaper_ReturnsExpectedResult(
            WallpaperType type, bool expected)
        {
            Assert.That(type.IsApplicationWallpaper(), Is.EqualTo(expected));
        }

        [TestCase(WallpaperType.video, true)]
        [TestCase(WallpaperType.gif, true)]
        [TestCase(WallpaperType.picture, true)]
        [TestCase(WallpaperType.web, false)]
        public void IsMediaWallpaper_ReturnsExpectedResult(
            WallpaperType type, bool expected)
        {
            Assert.That(type.IsMediaWallpaper(), Is.EqualTo(expected));
        }

        [TestCase(WallpaperType.web, true)]
        [TestCase(WallpaperType.webaudio, true)]
        [TestCase(WallpaperType.url, false)]
        [TestCase(WallpaperType.picture, false)]
        public void IsLocalWebWallpaper_ReturnsExpectedResult(
            WallpaperType type, bool expected)
        {
            Assert.That(type.IsLocalWebWallpaper(), Is.EqualTo(expected));
        }
    }
}
