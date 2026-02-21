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
        private KanbanController controller;
        public Kanban501()
        {
            InitializeComponent();
            controller = new KanbanController();

            RefreshListBoxes();


            toDoBox.SelectedIndexChanged += ToDoBox_SelectedIndexChanged;
            workingOnBox.SelectedIndexChanged += WorkingOnBox_SelectedIndexChanged;
            doneBox.SelectedIndexChanged += DoneBox_SelectedIndexChanged;


        }

        public void RefreshListBoxes()
        {
            toDoBox.Items.Clear();
            workingOnBox.Items.Clear();
            doneBox.Items.Clear();
            LoadTasks();
        }

        private void LoadTasks()
        {
            var tasks = controller.GetAllTasks();

            foreach (var task in tasks)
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
            using (var addEdit = new AddEdit(controller))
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

            KanbanTask task = controller.GetTask(selectedActivity);

            if (task != null)
            {
                using (var addEdit = new AddEdit(controller, task)) //Possibly replace controller with a delegate later.
                {
                    if (addEdit.ShowDialog(this) == DialogResult.OK)
                    {
                        RefreshListBoxes();
                    }
                }
            }
            else
            {
                MessageBox.Show("This error should not have been reached.");
                return;
            }

        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            string selectedActivity = GetSelectedActivity();

            if (selectedActivity == null) return;

            if (controller.DeleteTask(controller.GetTask(selectedActivity)))
            {
                RefreshListBoxes();
                return;
            }
            else
            {
                MessageBox.Show("Could not delete task.");
                return;
            }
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
