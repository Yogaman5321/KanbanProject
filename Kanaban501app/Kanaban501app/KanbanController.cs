using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kanaban501app
{
    public class KanbanController
    {

        private const int MaxToDo = 15;
        private const int MaxWorkingOn = 3;
        private readonly KanbanData data;

        public KanbanController()
        {
            this.data = new KanbanData();
        }


        public List<KanbanTask> GetAllTasks()
        {
            return data.GetAllTasks();
        }

        public List<KanbanTask> GetAllTasksSorted()
        {
            var tasks = data.GetAllTasks();
            return tasks.OrderBy(t => t.priority).ToList();
        }

        public KanbanTask GetTask(string activity)
        {
            return data.GetTaskByActivity(activity);
        }

        public bool CreateTask(KanbanTask newTask)
        {
            string err;
            if(!ValidateTask(newTask.Status, out err))
            {
                MessageBox.Show(err);
                return false;
            }
            data.AddTask(newTask);
            return true;
        }

        public bool EditTask(KanbanTask original, KanbanTask updated)
        {
            if (original.Status != updated.Status)
            {
                string err;
                if (!ValidateTask(updated.Status, out err))
                {
                    MessageBox.Show(err);
                    return false;
                }
            }
            data.EditTask(original, updated);
            return true;
        }

        public bool DeleteTask(KanbanTask task)
        {
            return data.DeleteTask(task);
        }

        private bool ValidateTask(KanbanStatus status, out string err)
        {
            err = null;
            int count = data.CountTasks(status);
            if(status == KanbanStatus.ToDo && count >= 15)
            {
                err = $"Too many tasks in To Do. The maximum is {MaxToDo}";
                return false;
            }
            if (status == KanbanStatus.WorkingOn && count >= 3)
            {
                err = $"Too many tasks in Working On. The max is {MaxWorkingOn}";
                return false;
            }
            
            return true;
        }
    }
}
