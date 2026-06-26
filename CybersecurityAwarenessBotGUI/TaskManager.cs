using System;
using System.Collections.Generic;
using System.Linq;

namespace CybersecurityAwarenessBotGUI
{
    public class TaskManager
    {
        private List<TaskItem> tasks = new List<TaskItem>();
        private int nextId = 1;

        public List<TaskItem> GetAllTasks()
        {
            return tasks;
        }
        
        public TaskItem AddTask(string title, string description, string reminder = "")
        {
            TaskItem task = new TaskItem
            {
                Id = nextId++,
                Title = title,
                Description = description,
                Reminder = reminder,
                IsCompleted = false,
                DateAdded = DateTime.Now
            };
            tasks.Add(task);
            ActivityLog.Log($"Task added: '{title}'" +
                (string.IsNullOrEmpty(reminder) ? "" : $" - Reminder: {reminder}"));
            return task;
        }

        public bool DeleteTask(int id)
        {
            TaskItem task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                ActivityLog.Log($"Task deleted: '{task.Title}'");
                return true;
            }
            return false;
        }

        public bool CompleteTask(int id)
        {
            TaskItem task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;
                ActivityLog.Log($"Task completed: '{task.Title}'");
                return true;
            }
            return false;
        }

        public string GetTasksSummary()
        {
            if (tasks.Count == 0)
                return "You have no tasks. Type 'add task' to add one!";

            string summary = "Your Tasks:\n";
            foreach (TaskItem task in tasks)
            {
                string status = task.IsCompleted ? "[Done]" : "[Pending]";
                summary += $"{status} [{task.Id}] {task.Title}";
                if (!string.IsNullOrEmpty(task.Reminder))
                    summary += $" (Reminder: {task.Reminder})";
                summary += "\n";
            }
            return summary;
        }
    }
}