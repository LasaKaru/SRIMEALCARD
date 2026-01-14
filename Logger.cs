using System;
using System.IO;

namespace SRIMEALCARD
{
    public static class Logger
    {
        public static void WriteLog(string username, string action)
        {
            try
            {
                // This gets the path: bin\Debug\net6.0-windows\log.txt
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt");

                string logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] USER: {username} | ACTION: {action}{Environment.NewLine}";

                // Append text to the file (creates it if it doesn't exist)
                File.AppendAllText(path, logLine);
            }
            catch
            {
                // If logging fails (e.g., file open in another app), ignore it to keep app running
            }
        }
    }
}