using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TodoLibrary
{
    public class Person
    {
        int ID { get; set; }

        private static int id = 1;
        public string FirstName { get; set; }
        public string LatName { get; set; }
        public Person(string firstName, string lastName)
        {
            FirstName = firstName;
            LatName = lastName;
            ID = id;
            id++;
        }
    }
}