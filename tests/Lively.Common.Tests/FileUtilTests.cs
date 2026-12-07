
using NUnit.Framework;
using Lively.Common.Helpers.Files;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Lively.Common.Tests
{
    [TestFixture]
    public class FileUtilTests
    {
        private string testDirectory;

        [SetUp]
        public void Setup()
        {
            testDirectory = Path.Combine(
                Path.GetTempPath(),
                "LivelyFileTests_" + Guid.NewGuid()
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
        public void GetSafeFilename_ReplacesInvalidCharacters()
        {
            string invalidCharacter =
                Path.GetInvalidFileNameChars()[0].ToString();

            string result = FileUtil.GetSafeFilename(
                "test" + invalidCharacter + "file"
            );

            Assert.That(result, Does.Not.Contain(invalidCharacter));
        }

        [Test]
        public void NextAvailableFilename_NoExistingFile_ReturnsOriginalPath()
        {
            string path = Path.Combine(testDirectory, "wallpaper.mp4");

            string result = FileUtil.NextAvailableFilename(path);

            Assert.That(result, Is.EqualTo(path));
        }

        [Test]
        public void NextAvailableFilename_ExistingFile_ReturnsNewFilename()
        {
            string path = Path.Combine(testDirectory, "wallpaper.mp4");

            File.WriteAllText(path, "Original");

            string result = FileUtil.NextAvailableFilename(path);

            Assert.That(
                Path.GetFileName(result),
                Is.EqualTo("wallpaper (1).mp4")
            );

            Assert.That(File.Exists(result), Is.False);
        }

        [Test]
        public void GetChecksumSHA256_ValidFile_ReturnsCorrectChecksum()
        {
            string path = Path.Combine(testDirectory, "test.txt");

            File.WriteAllText(path, "hello");

            string result = FileUtil.GetChecksumSHA256(path);

            // Known SHA256 hash of "hello".
            Assert.That(
                result,
                Is.EqualTo(
                    "2cf24dba5fb0a30e26e83b2ac5b9e29e" +
                    "1b161e5c1fa7425e73043362938b9824"
                )
            );
        }

        [Test]
        public void EmptyDirectory_RemovesFilesAndSubdirectories()
        {
            string nestedDirectory = Path.Combine(
                testDirectory,
                "nested"
            );

            Directory.CreateDirectory(nestedDirectory);

            File.WriteAllText(
                Path.Combine(testDirectory, "test.txt"),
                "test"
            );

            File.WriteAllText(
                Path.Combine(nestedDirectory, "nested.txt"),
                "test"
            );

            FileUtil.EmptyDirectory(testDirectory);

            Assert.That(
                Directory.GetFiles(testDirectory).Length,
                Is.EqualTo(0)
            );

            Assert.That(
                Directory.GetDirectories(testDirectory).Length,
                Is.EqualTo(0)
            );
        }

        [Test]
        public void GetFiles_MultiplePatterns_ReturnsMatchingFiles()
        {
            File.WriteAllText(
                Path.Combine(testDirectory, "one.txt"),
                "1"
            );

            File.WriteAllText(
                Path.Combine(testDirectory, "two.json"),
                "2"
            );

            File.WriteAllText(
                Path.Combine(testDirectory, "three.mp4"),
                "3"
            );

            var result = FileUtil.GetFiles(
                testDirectory,
                "*.txt|*.json",
                SearchOption.TopDirectoryOnly
            );

            Assert.That(result.Count, Is.EqualTo(2));

            Assert.That(
                result.Any(x => x.EndsWith("one.txt")),
                Is.True
            );

            Assert.That(
                result.Any(x => x.EndsWith("two.json")),
                Is.True
            );
        }

        [Test]
        public void IsFileGreater_FileLargerThanLimit_ReturnsTrue()
        {
            string path = Path.Combine(testDirectory, "test.txt");

            File.WriteAllText(path, "This is a test file.");

            bool result = FileUtil.IsFileGreater(path, 5);

            Assert.That(result, Is.True);
        }

        [Test]
        public void IsFileGreater_FileSmallerThanLimit_ReturnsFalse()
        {
            string path = Path.Combine(testDirectory, "test.txt");

            File.WriteAllText(path, "abc");

            bool result = FileUtil.IsFileGreater(path, 10);

            Assert.That(result, Is.False);
        }

        [Test]
        public void IsFileGreater_NonexistentFile_ReturnsFalse()
        {
            string path = Path.Combine(testDirectory, "missing.txt");

            bool result = FileUtil.IsFileGreater(path, 0);

            Assert.That(result, Is.False);
        }

        [Test]
        public async Task CopyFileAsync_ValidFile_CopiesContents()
        {
            string source = Path.Combine(testDirectory, "source.txt");
            string destination = Path.Combine(testDirectory, "copy.txt");

            File.WriteAllText(source, "Wallpaper data");

            await FileUtil.CopyFileAsync(source, destination);

            Assert.That(File.Exists(destination), Is.True);

            Assert.That(
                File.ReadAllText(destination),
                Is.EqualTo("Wallpaper data")
            );
        }

        [Test]
        public void DirectoryCopy_CopySubdirectories_CopiesAllFiles()
        {
            string source = Path.Combine(testDirectory, "source");
            string destination = Path.Combine(testDirectory, "destination");

            string nested = Path.Combine(source, "nested");

            Directory.CreateDirectory(nested);

            File.WriteAllText(
                Path.Combine(source, "root.txt"),
                "root"
            );

            File.WriteAllText(
                Path.Combine(nested, "nested.txt"),
                "nested"
            );

            FileUtil.DirectoryCopy(source, destination, true);

            Assert.That(
                File.Exists(Path.Combine(destination, "root.txt")),
                Is.True
            );

            Assert.That(
                File.Exists(Path.Combine(destination, "nested", "nested.txt")),
                Is.True
            );
        }

        [Test]
        public void DirectoryCopy_NonexistentSource_ThrowsException()
        {
            string source = Path.Combine(testDirectory, "missing");
            string destination = Path.Combine(testDirectory, "destination");

            Assert.Throws<DirectoryNotFoundException>(
                () => FileUtil.DirectoryCopy(source, destination, true)
            );
        }

        [Test]
        public void GetDirectorySize_ReturnsCorrectTotal()
        {
            File.WriteAllText(
                Path.Combine(testDirectory, "one.txt"),
                "12345"
            );

            File.WriteAllText(
                Path.Combine(testDirectory, "two.txt"),
                "1234567890"
            );

            long result = FileUtil.GetDirectorySize(testDirectory);

            Assert.That(result, Is.EqualTo(15));
        }

        [Test]
        public void SizeSuffix_Zero_ReturnsZeroBytes()
        {
            string result = FileUtil.SizeSuffix(0);

            Assert.That(result, Does.Contain("0"));
            Assert.That(result, Does.Contain("bytes"));
        }

        [Test]
        public void SizeSuffix_1024Bytes_ReturnsKilobytes()
        {
            string result = FileUtil.SizeSuffix(1024);

            Assert.That(result, Does.Contain("1.0"));
            Assert.That(result, Does.Contain("KB"));
        }

        [Test]
        public void SizeSuffix_NegativeValue_ReturnsNegativeSize()
        {
            string result = FileUtil.SizeSuffix(-1024);

            Assert.That(result, Does.StartWith("-"));
            Assert.That(result, Does.Contain("KB"));
        }
    }
}
