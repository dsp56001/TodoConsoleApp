using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TodoLibrary
{
    public interface IAssignable
    {
        bool isAssigned { get; set; }
        Person AssignedTo { get; set; }
        void AssignTo(Person person);

    }
}