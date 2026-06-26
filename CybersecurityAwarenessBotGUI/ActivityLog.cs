using System;
using System.Collections.Generic;

namespace CybersecurityAwarenessBotGUI
{
    public static class ActivityLog
    {
        private static List<string> logs = new List<string>();
        private const int MaxLogs = 10;

        public static void Log(string action)
        {
            string entry = $"[{DateTime.Now:HH:mm:ss}] {action}";
            logs.Insert(0, entry);
            if (logs.Count > MaxLogs)
                logs.RemoveAt(logs.Count - 1);
        }
       
        public static string GetLog()
        {
            if (logs.Count == 0)
                return "No activity recorded yet.";

            string result = "Recent Activity Log:\n";
            int count = 1;
            foreach (string log in logs)
            {
                result += $"{count}. {log}\n";
                count++;
            }
            return result;
        }

        public static List<string> GetLogs()
        {
            return logs;
        }
    }
}