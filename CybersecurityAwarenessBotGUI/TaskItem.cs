using System;

namespace CybersecurityAwarenessBotGUI
{
    public class TaskItem 
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Reminder { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime DateAdded { get; set; }

        public TaskItem()
        {
            DateAdded = DateTime.Now;
            IsCompleted = false;
        }
    }
}