using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TodoLibrary
{
    public class TaskAssignDueDate : Task, IDueDate, IAssignable
    {
        public DateTime DueDate { get; set; }
        public bool isAssigned { get; set; }
        public Person AssignedTo { get; set; }
        public TaskAssignDueDate(string description, DateTime dueDate) : base(description)
        {
            DueDate = dueDate;
            isAssigned = false;
            AssignedTo = new Person("not", "real");
        }
        public bool IsOverdue()
        {
            return !IsDone && DateTime.Now > DueDate;
        }
        public void AssignTo(Person person)
        {
            AssignedTo = person;
            isAssigned = true;
        }
    }
    
}