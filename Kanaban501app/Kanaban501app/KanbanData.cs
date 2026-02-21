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
    public static class KanbanData
    {
        private const string FilePath = "GoalActivity.txt";
        private const int MaxToDo = 15;
        private const int MaxWorkingOn = 3;

        public static List<KanbanTask> GetAllTasks()
        {
            List<KanbanTask> tasks = new List<KanbanTask>();

            if (!File.Exists(FilePath))
            {
                return tasks;   
            }

            string[] lines = File.ReadAllLines(FilePath);
            foreach (string line in lines)
            {
                KanbanTask task = KanbanTask.Parse(line);
                if(task != null) tasks.Add(task);
            }
            return tasks;
        }

        public static List<KanbanTask> GetTasksByStatus(KanbanStatus status)
        {
            return GetAllTasks().Where(task => task.Status == status).ToList();
        }

        public static KanbanTask GetTaskByActivity(string activity)
        {
            return GetAllTasks().FirstOrDefault(task => task.Activity.Equals(activity, StringComparison.OrdinalIgnoreCase));
        }

        public static bool AddTask(KanbanTask task)
        {
            if (ValidateLimits(task.Status))
            {
                var tasks = GetAllTasks();
                tasks.Add(task);
                SaveTasks(tasks);
                return true; //Look at this later to see where it is used.
            }
            return false;
        }

        public static bool EditTask(KanbanTask original, KanbanTask updated)
        {
            if (ValidateLimits(updated.Status))
            {
                DeleteTask(original);
                AddTask(updated);
                return true;
            }
            return false;

        }

        public static bool DeleteTask(KanbanTask task)
        {
            var tasks = GetAllTasks();
            var taskToRemove = tasks.FirstOrDefault(t => t.Activity == task.Activity && t.Resource == task.Resource && t.DueDate == task.DueDate && t.Status == task.Status);
            if(taskToRemove != null)
            {
                tasks.Remove(taskToRemove);
                SaveTasks(tasks);
                return true;
            }

            return false;
        }

        public static bool ValidateLimits(KanbanStatus status)
        {
            var tasks = GetAllTasks();
            int count = tasks.Count(t => t.Status == status);

            if (status == KanbanStatus.ToDo && count >= MaxToDo)
            {
                MessageBox.Show($"Cannot add more than {MaxToDo} tasks.");
                return false;
            }
            if (status == KanbanStatus.WorkingOn && count >= MaxWorkingOn)
            {
                MessageBox.Show($"Cannot add more than {MaxWorkingOn} tasks.");
                return false;
            }
            return true;
        }

        public static void SaveTasks(List<KanbanTask> tasks)
        {
            var lines = tasks.Select(t => $"{t.Activity}|{t.Resource}|{t.DueDate:yyyy-MM-dd}|{t.Status}");
            File.WriteAllLines(FilePath, lines);
        }

    }
}
