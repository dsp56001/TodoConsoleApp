using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TodoLibrary
{
    public class TodoAssignDueDate : Todo, IDueDate, IAssignable
    {
        public DateTime DueDate { get; set; }
        public bool isAssigned { get; set; }
        public Person AssignedTo { get; set; }
        public TodoAssignDueDate(string title, DateTime dueDate) : base(title)
        {
            DueDate = dueDate;
            isAssigned = false;
            AssignedTo = new Person("not", "real");
        }
        public bool IsOverdue()
        {
            return !IsCompleted && DateTime.Now > DueDate;
        }
        public void AssignTo(Person person)
        {
            AssignedTo = person;
            isAssigned = true;
        }
    }
    
}