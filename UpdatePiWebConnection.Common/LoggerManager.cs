using System;
using System.IO;

namespace UpdatePiWebConnection.Common
{
    public class LoggerManager : ILoggerManager
    {
        private readonly string _logFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "error_log.txt");

        public void LogError(string message)
        {
            using (var writer = new StreamWriter(_logFilePath, true))
            {
                writer.WriteLine($"{DateTime.Now}: {message}");
            }
        }
    }
}
