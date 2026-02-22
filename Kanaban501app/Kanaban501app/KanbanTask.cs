using System;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanaban501app
{
    public class KanbanTask
    {
        public string Activity { get; set; }
        public string Resource { get; set; }
        public DateTime DueDate { get; set; }
        public KanbanStatus Status { get; set; }

        public string priority { get; set; }

        public KanbanTask(string activity, string resource, DateTime dueDate, KanbanStatus status, string priority)
        {
            this.Activity = activity;
            this.Resource = resource;
            this.DueDate = dueDate;
            this.Status = status;
            this.priority = priority;

        }

        public static KanbanTask Parse(string line)
        {
            string[] taskArgs = line.Split(new string[] { "|" }, StringSplitOptions.None);
            string activity = taskArgs[0];
            string resource = taskArgs[1];
            DateTime dueDate = DateTime.Parse(taskArgs[2]);

            KanbanStatus status;
            switch(taskArgs[3])
            {
                case "ToDo":
                    status = KanbanStatus.ToDo;
                    break;
                case "WorkingOn":
                    status = KanbanStatus.WorkingOn;
                    break;
                case "Done":
                    status = KanbanStatus.Done;
                    break;
                default:
                    throw new ArgumentException($"Invalid status: {taskArgs[3]}");
            }
            string priority = taskArgs[4];

            KanbanTask task = new KanbanTask(activity, resource, dueDate, status, priority);
            return task;
        }

    }
}
