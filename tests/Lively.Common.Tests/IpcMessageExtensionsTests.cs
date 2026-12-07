
using NUnit.Framework;
using Lively.Common.Extensions;
using Lively.Models.Message;
using System;

namespace Lively.Common.Tests
{
    [TestFixture]
    public class IpcMessageExtensionsTests
    {
        private IpcMessage capturedMessage;

        private void CaptureMessage(IpcMessage message)
        {
            capturedMessage = message;
        }

        [Test]
        public void SendLog_CreatesLogMessage()
        {
            "Test log".SendLog(CaptureMessage);

            var result = capturedMessage as LivelyMessageConsole;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Category, Is.EqualTo(ConsoleMessageType.log));
            Assert.That(result.Message, Is.EqualTo("Test log"));
        }

        [Test]
        public void SendConsole_CreatesConsoleMessage()
        {
            "Test console".SendConsole(CaptureMessage);

            var result = capturedMessage as LivelyMessageConsole;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Category, Is.EqualTo(ConsoleMessageType.console));
            Assert.That(result.Message, Is.EqualTo("Test console"));
        }

        [Test]
        public void SendError_String_CreatesErrorMessage()
        {
            "Test error".SendError(CaptureMessage);

            var result = capturedMessage as LivelyMessageConsole;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Category, Is.EqualTo(ConsoleMessageType.error));
            Assert.That(result.Message, Is.EqualTo("Test error"));
        }

        [Test]
        public void SendError_StringWithPrefix_IncludesPrefix()
        {
            "Test error".SendError(CaptureMessage, "Import");

            var result = capturedMessage as LivelyMessageConsole;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Message, Is.EqualTo("Import: Test error"));
        }

        [Test]
        public void SendError_Exception_IncludesExceptionMessage()
        {
            var exception = new InvalidOperationException("Something failed");

            exception.SendError(CaptureMessage);

            var result = capturedMessage as LivelyMessageConsole;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Category, Is.EqualTo(ConsoleMessageType.error));
            Assert.That(result.Message, Does.Contain("Something failed"));
        }

        [Test]
        public void SendError_ExceptionWithPrefix_IncludesPrefix()
        {
            var exception = new Exception("Something failed");

            exception.SendError(CaptureMessage, "Wallpaper");

            var result = capturedMessage as LivelyMessageConsole;

            Assert.That(result, Is.Not.Null);
            Assert.That(result.Message, Does.StartWith("Wallpaper:"));
            Assert.That(result.Message, Does.Contain("Something failed"));
        }
    }
}
