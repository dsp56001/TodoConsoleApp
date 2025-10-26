using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TodoLibrary
{
    public class TaskDueDate : Task, IDueDate
    {
        public DateTime DueDate { get; set; }

        public TaskDueDate(string description) : base(description)
        {
        }
        
        public bool IsOverdue()
        {
            return !IsDone && DateTime.Now > DueDate;
        }

    }
}