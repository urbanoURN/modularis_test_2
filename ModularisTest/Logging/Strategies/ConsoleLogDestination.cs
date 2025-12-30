using System;
using ModularisTest.Logging.Interfaces;

namespace ModularisTest.Logging.Strategies
{
    public class ConsoleLogDestination : ILogDestination
    {
        public void Write(string message, LogType type)
        {
            if (type == LogType.Error)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else if (type == LogType.Warning)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }

            Console.WriteLine(
                string.Format("{0}: {1}", DateTime.Now, message)
            );
        }
    }
}
