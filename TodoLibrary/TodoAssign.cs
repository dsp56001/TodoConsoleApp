using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TodoLibrary
{
    public class TodoAssign : Todo, IAssignable
    {
        public bool isAssigned { get; set; }
        public Person AssignedTo { get; set; }
        public TodoAssign(string title) : base(title)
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