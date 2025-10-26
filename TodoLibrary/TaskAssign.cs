using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TodoLibrary
{
    public class TaskAssign : Task, IAssignable
    {
        public bool isAssigned { get; set; }
        public Person AssignedTo { get; set; }
        public TaskAssign(string description) : base(description)
        {
            isAssigned = false;
            AssignedTo = new Person("not", "real");
        }
        public void AssignTo(Person person)
        {
            AssignedTo = person;
            isAssigned = true;
        }
    }
}