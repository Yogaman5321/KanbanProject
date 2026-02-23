using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Kanaban501app
{
    public partial class Kanban501 : Form
    {
        
        private CreateTaskDel createTask;
        private EditTaskDel editTask;
        private DeleteTaskDel deleteTask;
        private GetTaskDel getTask;
        private GetTasksDel getAllTasksSorted;
 
        public Kanban501()
        {
            InitializeComponent();
            KanbanController controller = new KanbanController();
            
            createTask = controller.CreateTask;
            editTask = controller.EditTask;
            deleteTask = controller.DeleteTask;
            getTask = controller.GetTask;
            getAllTasksSorted = controller.GetAllTasksSorted;

            RefreshListBoxes();

            toDoBox.SelectedIndexChanged += ToDoBox_SelectedIndexChanged;
            workingOnBox.SelectedIndexChanged += WorkingOnBox_SelectedIndexChanged;
            doneBox.SelectedIndexChanged += DoneBox_SelectedIndexChanged;


        }

        private void RefreshListBoxes()
        {
            toDoBox.Items.Clear();
            workingOnBox.Items.Clear();
            doneBox.Items.Clear();
            LoadTasks();
        }

        private void LoadTasks()
        {
            var sortedTasks = getAllTasksSorted();

            foreach (var task in sortedTasks)
            {
                switch (task.Status)
                {
                    case KanbanStatus.ToDo:
                        toDoBox.Items.Add(task.Activity);
                        break;
                    case KanbanStatus.WorkingOn:
                        workingOnBox.Items.Add(task.Activity);
                        break;
                    case KanbanStatus.Done:
                        doneBox.Items.Add(task.Activity);
                        break;
                }
            }
        }

        private void ToDoBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (toDoBox.SelectedIndex != -1)
            {
                workingOnBox.ClearSelected();
                doneBox.ClearSelected();
            }
        }

        private void WorkingOnBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (workingOnBox.SelectedIndex != -1)
            {
                toDoBox.ClearSelected();
                doneBox.ClearSelected();
            }
        }

        private void DoneBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (doneBox.SelectedIndex != -1)
            {
                toDoBox.ClearSelected();
                workingOnBox.ClearSelected();
            }
        }

        private void newButton_Click(object sender, EventArgs e)
        {
            using (var addEdit = new AddEdit(createTask))
            {
                if (addEdit.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshListBoxes();
                }
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {

            string selectedActivity = GetSelectedActivity();

            if (selectedActivity == null) return;

            KanbanTask task = getTask(selectedActivity);

            if (task != null)
            {
                using (var addEdit = new AddEdit(editTask, task)) 
                {
                    if (addEdit.ShowDialog(this) == DialogResult.OK)
                    {
                        RefreshListBoxes();
                    }
                }
            }

        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            string selectedActivity = GetSelectedActivity();

            if (selectedActivity == null)
            {
                MessageBox.Show("Please select a task to delete.");
                return;
            }

            deleteTask(getTask(selectedActivity));
            RefreshListBoxes();
            return;
        }


        private string GetSelectedActivity()
        {
            if (toDoBox.SelectedItem != null)
            {
                return toDoBox.SelectedItem.ToString();
            }
            else if (workingOnBox.SelectedItem != null)
            {
                return workingOnBox.SelectedItem.ToString();
            }
            else if (doneBox.SelectedItem != null)
            {
                return doneBox.SelectedItem.ToString();
            }
            else
            {
                MessageBox.Show("Please select an item.");
                return null;
            }
        }




    }       
}
