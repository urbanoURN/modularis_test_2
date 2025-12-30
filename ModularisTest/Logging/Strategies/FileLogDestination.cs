using System;
using System.Configuration;
using System.IO;
using ModularisTest.Logging.Interfaces;

namespace ModularisTest.Logging.Strategies
{
    public class FileLogDestination : ILogDestination
    {
        public void Write(string message, LogType type)
        {
            var folder = ConfigurationManager.AppSettings["LogFileDirectory"]
                         ?? Environment.CurrentDirectory;

            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var file = Path.Combine(
                folder,
                $"Log_{DateTime.Now:yyyyMMdd}.txt"
            );

            File.AppendAllText(
                file,
                $"{DateTime.Now} [{type}] {message}{Environment.NewLine}"
            );
        }
    }
}
