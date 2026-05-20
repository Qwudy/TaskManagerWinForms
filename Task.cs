using System;

namespace TaskManagerWinForms
{
    public class Task
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public string Priority { get; set; }
        public bool IsCompleted { get; set; }
        
        public Task(int id, string title, string description, DateTime dueDate, string priority, bool isCompleted)
        {
            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            Priority = priority;
            IsCompleted = isCompleted;
        }
        
        public override string ToString()
        {
            string status = IsCompleted ? "[✓] " : "[ ] ";
            return $"{status}{Title} ({DueDate:dd.MM.yyyy}, {Priority})";
        }
    }
}