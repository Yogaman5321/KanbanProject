using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kanaban501app
{
    public class KanbanController
    {

        public KanbanController()
        {
            // Nothing to initialize, might use delegates here later if I want to make the code more modular.
        }


        public List<KanbanTask> GetAllTasks()
        {
            return KanbanData.GetAllTasks();
        }

        public List<KanbanTask> GetTasksByStatus(KanbanStatus status)
        {
            return KanbanData.GetTasksByStatus(status);
        }

        public KanbanTask GetTask(string activity)
        {
            return KanbanData.GetTaskByActivity(activity);
        }

        public bool CreateTask(KanbanTask newTask)
        {
            return KanbanData.AddTask(newTask);
        }

        public bool EditTask(KanbanTask original, KanbanTask updated)
        {
            return KanbanData.EditTask(original, updated);
        }

        public bool DeleteTask(KanbanTask task)
        {
            return KanbanData.DeleteTask(task);
        }
    }
}
