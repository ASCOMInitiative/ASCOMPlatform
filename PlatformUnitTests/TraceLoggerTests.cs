using ASCOM.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace PlatformUnitTests
{
    public class TraceLoggerTests : IDisposable
    {
        private readonly ITestOutputHelper output;
        private bool pretestUseMutexState = false;
        TraceLogger TL;

        public TraceLoggerTests(ITestOutputHelper output)
        {
            this.output = output;

            TL = new TraceLogger("", "TraceLoggerTests");
            TL.Enabled = true;
            TL.IdentifierWidth = 36;

            pretestUseMutexState = TraceLogger.UseMutexSynchronisation;
            TL.LogMessage("TraceLoggerTests", $"User's value: {pretestUseMutexState}");
        }

        // xUnit calls this after every test, whether it passed or failed
        public void Dispose()
        {
            TraceLogger.UseMutexSynchronisation = pretestUseMutexState;
            TL.Dispose();
        }

        [Fact]
        public void UseMutexSynchronisationDefault()
        {
            TL.LogMessage("UseMutexSynchronisationDefault", $"Default value: {TraceLogger.UseMutexSynchronisation}");
            Assert.False(TraceLogger.UseMutexSynchronisation);
        }

        [Fact]
        public void UseMutexSynchronisationFalse()
        {
            TraceLogger.UseMutexSynchronisation = false;

            TL.LogMessage("UseMutexSynchronisationFalse", $"UseMutexSynchronisation is now {TraceLogger.UseMutexSynchronisation}");
            Assert.False(TraceLogger.UseMutexSynchronisation);
        }

        [Fact]
        public void UseMutexSynchronisationTrue()
        {
            TraceLogger.UseMutexSynchronisation = true;

            TL.LogMessage("UseMutexSynchronisationTrue", $"UseMutexSynchronisation is now {TraceLogger.UseMutexSynchronisation}");
            Assert.True(TraceLogger.UseMutexSynchronisation);
        }
    }
}
