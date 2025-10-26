using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TodoLibrary
{
    public class TodoDueDate : Todo, IDueDate
    {
        public DateTime DueDate { get; set; }
        public TodoDueDate(string title, DateTime dueDate) : base(title)
        {
            DueDate = dueDate;
        }
        public bool IsOverdue()
        {
            return !IsCompleted && DateTime.Now > DueDate;
        }
    }
}