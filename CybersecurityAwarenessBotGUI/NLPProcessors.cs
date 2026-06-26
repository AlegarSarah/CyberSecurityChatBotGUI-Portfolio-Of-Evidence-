using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityAwarenessBotGUI
{
 
        public class NLPProcessor
        {
            private Dictionary<string[], string> intentMap;

            public NLPProcessor()
            {
                InitializeIntents();
            }

            private void InitializeIntents()
            {
            
                intentMap = new Dictionary<string[], string>(new ArrayEqualityComparer())
            {
                { new[] { "add task", "create task", "new task", "set task" }, "ADD_TASK" },
                { new[] { "show tasks", "view tasks", "my tasks", "list tasks", "what are my tasks" }, "VIEW_TASKS" },
                { new[] { "delete task", "remove task" }, "DELETE_TASK" },
                { new[] { "complete task", "finish task", "done task", "mark complete" }, "COMPLETE_TASK" },
                { new[] { "start quiz", "play quiz", "begin quiz", "take quiz", "quiz me" }, "START_QUIZ" },
                { new[] { "show log", "activity log", "what have you done", "recent actions", "show activity" }, "SHOW_LOG" },
                { new[] { "help", "what can you do", "commands", "options" }, "HELP" }
            };
            }

            public string DetectIntent(string input)
            {
                input = input.ToLower().Trim();

                foreach (var intent in intentMap)
                {
                    foreach (string keyword in intent.Key)
                    {
                        if (input.Contains(keyword))
                        {
                            ActivityLog.Log($"NLP detected intent: {intent.Value}");
                            return intent.Value;
                        }
                    }
                }
                return "UNKNOWN";
            }

            public string ExtractTaskTitle(string input)
            {
                string[] removePhrases = {
                "add task", "create task", "new task",
                "set task", "add a task", "create a task"
            };

                string result = input.ToLower();
                foreach (string phrase in removePhrases)
                    result = result.Replace(phrase, "").Trim();

                if (result.StartsWith("-") || result.StartsWith(":"))
                    result = result.Substring(1).Trim();

                return result.Length > 0 ?
                    char.ToUpper(result[0]) + result.Substring(1) : "New Task";
            }

            public string ExtractReminder(string input)
            {
                string lower = input.ToLower();
                string[] reminderPhrases = {
                "remind me in", "reminder in",
                "remind me on", "reminder on"
            };

                foreach (string phrase in reminderPhrases)
                {
                    int index = lower.IndexOf(phrase);
                    if (index >= 0)
                    {
                        string reminder = input.Substring(index + phrase.Length).Trim();
                        if (reminder.Length > 0)
                            return reminder;
                    }
                }
                return "";
            }
        }

        public class ArrayEqualityComparer : IEqualityComparer<string[]>
        {
            public bool Equals(string[] x, string[] y)
            {
                if (x.Length != y.Length) return false;
                for (int i = 0; i < x.Length; i++)
                    if (x[i] != y[i]) return false;
                return true;
            }

            public int GetHashCode(string[] obj)
            {
                int hash = 0;
                foreach (string s in obj)
                    hash ^= s.GetHashCode();
                return hash;
            }
        }
    }
