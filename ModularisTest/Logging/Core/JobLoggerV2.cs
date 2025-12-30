using System.Collections.Generic;
using ModularisTest.Logging.Interfaces;

namespace ModularisTest.Logging.Core
{
    public sealed class JobLoggerV2
    {
        private static JobLoggerV2 _instance;
        private static readonly object _lock = new object();

        private readonly List<ILogDestination> _destinations;

        private JobLoggerV2(List<ILogDestination> destinations)
        {
            _destinations = destinations;
        }

        public static JobLoggerV2 GetInstance(
            List<ILogDestination> destinations
        )
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new JobLoggerV2(destinations);
                    }
                }
            }

            return _instance;
        }

        public void Log(string message, LogType type)
        {
            foreach (var destination in _destinations)
            {
                destination.Write(message, type);
            }
        }
    }
}
