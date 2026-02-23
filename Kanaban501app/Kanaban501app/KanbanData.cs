using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kanaban501app
{
    public class KanbanData
    {
        private string FilePath = "GoalActivity.txt";

        public List<KanbanTask> GetAllTasks()
        {
            List<KanbanTask> tasks = new List<KanbanTask>();

            if (!File.Exists(FilePath))
            {
                return tasks;   
            }

            string[] lines = File.ReadAllLines(FilePath);
            foreach (string line in lines)
            {
                KanbanTask task = Parse(line);
                if(task != null) tasks.Add(task);
            }
            return tasks;
        }

        public KanbanTask GetTaskByActivity(string activity)
        {
            return GetAllTasks().FirstOrDefault(task => task.Activity.Equals(activity, StringComparison.OrdinalIgnoreCase));
        }

        public void AddTask(KanbanTask task)
        {
            var tasks = GetAllTasks();
            tasks.Add(task);
            SaveTasks(tasks);
        }

        public void EditTask(KanbanTask original, KanbanTask updated)
        {
            DeleteTask(original);
            AddTask(updated);
        }

        public bool DeleteTask(KanbanTask task)
        {
            var tasks = GetAllTasks();
            var taskToRemove = tasks.FirstOrDefault(t => t.Activity == task.Activity && t.Resource == task.Resource && t.DueDate == task.DueDate && t.Status == task.Status && t.priority == task.priority);
            if(taskToRemove != null)
            {
                tasks.Remove(taskToRemove);
                SaveTasks(tasks);
                return true;
            }

            return false;
        }

        public int CountTasks(KanbanStatus status)
        {
            return GetAllTasks().Count(t => t.Status == status);    
        }

        public void SaveTasks(List<KanbanTask> tasks)
        {
            var lines = tasks.Select(t => $"{t.Activity}|{t.Resource}|{t.DueDate:yyyy-MM-dd}|{t.Status}|{t.priority}");
            File.WriteAllLines(FilePath, lines);
        }

        public KanbanTask Parse(string line)
        {
            string[] taskArgs = line.Split(new string[] { "|" }, StringSplitOptions.None);
            string activity = taskArgs[0];
            string resource = taskArgs[1];
            DateTime dueDate = DateTime.Parse(taskArgs[2]);

            KanbanStatus status;
            switch (taskArgs[3])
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
