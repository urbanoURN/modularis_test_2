using Microsoft.VisualStudio.TestTools.UnitTesting;
using ModularisTest.Logging;
using ModularisTest.Logging.Core;
using ModularisTest.Logging.Strategies;
using ModularisTest.Logging.Interfaces;
using System.Collections.Generic;

namespace ModularisTestUnitTests.LoggingTests
{
    [TestClass]
    public class JobLoggerV2Test
    {
        [TestMethod]
        public void Should_Log_To_File_And_Console()
        {
            // Create destinations (Strategies)
            var destinations = new List<ILogDestination>
            {
                new ConsoleLogDestination(),
                new FileLogDestination()
            };

            // Get logger instance (Singleton)
            var logger = JobLoggerV2.GetInstance(destinations);

            // Log messages
            logger.Log("Mensaje normal", LogType.Message);
            logger.Log("Mensaje de advertencia", LogType.Warning);
            logger.Log("Mensaje de error", LogType.Error);
        }
    }
}
