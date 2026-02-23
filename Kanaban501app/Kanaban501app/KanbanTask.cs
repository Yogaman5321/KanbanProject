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

    }
}
