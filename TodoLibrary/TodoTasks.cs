using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace TodoLibrary
{
    public class TodoTasks : TodoAssignDueDate
    {
        public List<TaskAssignDueDate> Tasks { get; set; }
        public TodoTasks(string title, DateTime dueDate) : base(title, dueDate)
        {
            Tasks = new List<TaskAssignDueDate>();
        }
        public void AddSubTask(TaskAssignDueDate subTask)
        {
            Tasks.Add(subTask);
        }
        public bool AreAllSubTasksCompleted()
        {
            return Tasks.All(t => t.IsDone);
        }

        //trouble if all sub-tasks are not completed
        public override void MarkAsCompleted()
        {
            if(!AreAllSubTasksCompleted())
            {
                throw new InvalidOperationException("Cannot mark main task as completed unless all sub-tasks are completed.");
            }
            base.MarkAsCompleted();
        }
    }
}