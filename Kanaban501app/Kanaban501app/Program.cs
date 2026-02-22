using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kanaban501app
{
    public delegate bool CreateTaskDel(KanbanTask task);
    public delegate bool EditTaskDel(KanbanTask original, KanbanTask updated);
    public delegate bool DeleteTaskDel(KanbanTask task);
    public delegate KanbanTask GetTaskDel(string activity);
    public delegate List<KanbanTask> GetAllTasksDel();

    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Kanban501());
        }
    }
}
