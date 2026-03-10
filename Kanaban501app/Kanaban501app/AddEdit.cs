using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Kanaban501app
{
    public partial class AddEdit : Form
    {
        private CreateTaskDel createTask;
        private EditTaskDel editTask;
        private bool isEdit;
        private KanbanTask originalTask;


        public AddEdit(CreateTaskDel create)
        {
            InitializeComponent();

            this.createTask = create;
            this.editTask = null;
            this.isEdit = false;
            this.originalTask = null;
            InitDropdowns();
            dropDown.SelectedItem = "To Do";
            priorityBox.SelectedItem = "0";
        }

        public AddEdit(EditTaskDel edit, KanbanTask task)
        {
            InitializeComponent();

            this.createTask = null;
            this.editTask = edit;
            this.isEdit = true;
            this.originalTask = task;
            InitDropdowns();


            activityBox.Text = task.Activity;
            resourceBox.Text = task.Resource;
            datePicker.Value = task.DueDate;
            switch (task.Status)
            {
                case KanbanStatus.ToDo:
                    dropDown.SelectedItem = "To Do";
                    break;
                case KanbanStatus.WorkingOn:
                    dropDown.SelectedItem = "Working On";
                    break;
                case KanbanStatus.Done:
                    dropDown.SelectedItem = "Done";
                    break;
            }
            switch (task.priority)
            {
                case "0":
                    priorityBox.SelectedItem = "0";
                    break;
                case "1":
                    priorityBox.SelectedItem = "1";
                    break;
                case "2":
                    priorityBox.SelectedItem = "2";
                    break;
            }

            activityBox.Enabled = false;
        }

        private void InitDropdowns()
        {
            dropDown.Items.Add("To Do");
            dropDown.Items.Add("Working On");
            dropDown.Items.Add("Done");

            priorityBox.Items.Add("0");
            priorityBox.Items.Add("1");
            priorityBox.Items.Add("2");

        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            if(activityBox.Text == "")
            {
                MessageBox.Show("Activity name cannot be empty.");
                return;
            }
            string activityName = activityBox.Text;
            string resource = resourceBox.Text;
            DateTime dateTime = datePicker.Value;
            KanbanStatus status;
            string priority = priorityBox.SelectedItem.ToString();

            if (dropDown.SelectedItem.ToString().Equals("To Do"))
            {
                status = KanbanStatus.ToDo;
            }
            else if(dropDown.SelectedItem.ToString().Equals("Working On"))
            {
                status = KanbanStatus.WorkingOn;
            }
            else
            {
                status = KanbanStatus.Done;
            }

            KanbanTask newTask = new KanbanTask(activityName, resource, dateTime, status, priority);
            bool isSuccess;
            if (isEdit)
            {
                isSuccess = editTask(originalTask, newTask);
            }
            else
            {
                isSuccess = createTask(newTask);
            }

            if (isSuccess)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }


    }
}
