using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoLibrary
{
    public class Todo
    {
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public Todo(string title)
        {
            Title = title;
            IsCompleted = false;
        }
        public virtual void MarkAsCompleted()
        {
            IsCompleted = true;
        }
    }
}
