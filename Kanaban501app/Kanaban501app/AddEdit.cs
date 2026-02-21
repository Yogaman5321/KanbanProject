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
        private KanbanController controller;
        private bool isEdit;
        private KanbanTask originalTask;


        public AddEdit(KanbanController control)
        {
            InitializeComponent();

            this.controller = control;
            this.isEdit = false;
            this.originalTask = null;
            InitDropdown();
            dropDown.SelectedItem = "To Do";
        }

        public AddEdit(KanbanController control, KanbanTask task)
        {
            InitializeComponent();

            this.controller = control;
            isEdit = true;
            this.originalTask = task;
            InitDropdown();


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

            activityBox.Enabled = false;
        }

        private void InitDropdown()
        {
            dropDown.Items.Add("To Do");
            dropDown.Items.Add("Working On");
            dropDown.Items.Add("Done");
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            string activityName = activityBox.Text;
            string resource = resourceBox.Text;
            DateTime dateTime = datePicker.Value;
            KanbanStatus status;

            if(dropDown.SelectedItem.ToString().Equals("To Do"))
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

            KanbanTask newTask = new KanbanTask(activityName, resource, dateTime, status);
            bool isSuccess;
            if (isEdit)
            {
                isSuccess = controller.EditTask(originalTask, newTask);
            }
            else
            {

                isSuccess = controller.CreateTask(newTask);
            }

            if (isSuccess)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }
    }
}
