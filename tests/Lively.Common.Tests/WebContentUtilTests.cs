
using NUnit.Framework;
using Lively.Common.Helpers;
using Lively.Models.Enums;

namespace Lively.Common.Tests
{
    [TestFixture]
    public class WebContentUtilTests
    {
        [TestCase("https://www.youtube.com/watch?v=abcdefghijk", true)]
        [TestCase("https://youtu.be/abcdefghijk", true)]
        [TestCase("https://www.bilibili.com/video/BV1234567890", true)]
        [TestCase("https://www.google.com", false)]
        [TestCase("not a url", false)]
        [TestCase("", false)]
        public void IsSupportedVideoStream_ReturnsExpectedResult(
            string url, bool expected)
        {
            bool result = WebContentUtil.IsSupportedVideoStream(url);

            Assert.That(result, Is.EqualTo(expected));
        }

        [Test]
        public void TryParseYouTubeVideoIdFromUrl_ValidUrl_ReturnsId()
        {
            string id = "";

            bool result =
                WebContentUtil.TryParseYouTubeVideoIdFromUrl(
                    "https://www.youtube.com/watch?v=abcdefghijk",
                    ref id);

            Assert.That(result, Is.True);
            Assert.That(id, Is.EqualTo("abcdefghijk"));
        }

        [Test]
        public void TryParseYouTubeVideoIdFromUrl_InvalidId_ReturnsFalse()
        {
            string id = "";

            bool result =
                WebContentUtil.TryParseYouTubeVideoIdFromUrl(
                    "https://www.youtube.com/watch?v=short",
                    ref id);

            Assert.That(result, Is.False);
        }

        [Test]
        public void TryParseYouTubeVideoIdFromUrl_UnsupportedHost_ReturnsFalse()
        {
            string id = "";

            bool result =
                WebContentUtil.TryParseYouTubeVideoIdFromUrl(
                    "https://www.google.com/watch?v=abcdefghijk",
                    ref id);

            Assert.That(result, Is.False);
        }

        [Test]
        public void GetContentType_YouTubeUrl_ReturnsYouTube()
        {
            var result = WebContentUtil.GetContentType(
                "https://www.youtube.com/watch?v=abcdefghijk");

            Assert.That(result.ContentType, Is.EqualTo(WebContentType.youtube));
            Assert.That(result.Id, Is.EqualTo("abcdefghijk"));
        }

        [Test]
        public void GetContentType_EmptyUrl_ReturnsNone()
        {
            var result = WebContentUtil.GetContentType("");

            Assert.That(result.ContentType, Is.EqualTo(WebContentType.none));
            Assert.That(result.Id, Is.Null);
        }

        [Test]
        public void GetContentType_UnknownUrl_ReturnsGeneric()
        {
            var result = WebContentUtil.GetContentType(
                "https://www.google.com");

            Assert.That(result.ContentType, Is.EqualTo(WebContentType.generic));
            Assert.That(result.Id, Is.Null);
        }
    }
}
