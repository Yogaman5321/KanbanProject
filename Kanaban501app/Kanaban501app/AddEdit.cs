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

namespace Kanaban501app
{
    public partial class AddEdit : Form
    {
        public bool IsEdit { get; set; }


        public AddEdit()
        {
            InitializeComponent();

            IsEdit = false;
            dropDown.Items.Add("To Do");
            dropDown.Items.Add("Working On");
            dropDown.Items.Add("Done");
            dropDown.SelectedItem = "To Do";
        }

        public AddEdit(string selectedString)
        {
            InitializeComponent();

            IsEdit = true;
            dropDown.Items.Add("To Do");
            dropDown.Items.Add("Working On");
            dropDown.Items.Add("Done");

            string[] stringPieces = selectedString.Split(new string[] { "|" }, StringSplitOptions.None);

            activityBox.Text = stringPieces[0];
            resourceBox.Text = stringPieces[1];
            datePicker.Value = DateTime.Parse(stringPieces[2]);
            dropDown.SelectedItem = stringPieces[3];

            activityBox.Enabled = false;
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            string activityName = activityBox.Text;
            string outputString = activityBox.Text + "|" + resourceBox.Text + "|" + datePicker.Value.ToString()
                                  + "|" + dropDown.SelectedItem.ToString();
            string file = "GoalActivity.txt";

            string status = dropDown.SelectedItem.ToString();


            if (IsEdit)
            {
                Edit(activityName, outputString, file, status);
            }
            else
            {

                New(outputString, file, status);
            }
        }

        private void Edit(string activityName, string outputString, string file, string status)
        {
            if (System.IO.File.Exists(file))
            {
                int count = 0;
                var lines = System.IO.File.ReadAllLines(file).ToList();
                string fullLine = lines.FirstOrDefault(line => line.Contains(activityName));
                foreach (var line in lines)
                {
                    if (line.Contains(status)) count++;
                }
                if(status.Equals("To Do") && count >= 15)
                {
                    MessageBox.Show("Too many tasks in the To Do section.");
                    return;
                }
                if(status.Equals("Working On") && count >= 3)
                {
                    MessageBox.Show("Too many tasks in the Working On section.");
                    return;
                }

                if (fullLine != null)
                {
                    int lineIndex = lines.IndexOf(fullLine);
                    lines[lineIndex] = outputString;
                    System.IO.File.WriteAllLines(file, lines);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("This error should not have been reached.");
                }
            }
            else
            {
                MessageBox.Show("Could not find the file.");
            }
        }

        private void New(string outputString, string file, string status)
        {
            if (System.IO.File.Exists(file))
            {
                int count = 0;
                var lines = System.IO.File.ReadAllLines(file).ToList();
                foreach (var line in lines)
                {
                    if (line.Contains(status)) count++;
                }
                if (status.Equals("To Do") && count >= 15)
                {
                    MessageBox.Show("Too many tasks in the To Do section.");
                    return;
                }
                if (status.Equals("Working On") && count >= 3)
                {
                    MessageBox.Show("Too many tasks in the Working On section.");
                    return;
                }
                lines.Add(outputString);
                System.IO.File.WriteAllLines(file, lines);
                this.DialogResult = DialogResult.OK;
                this.Close();


            }
            else MessageBox.Show("Could not find the file.");
        }
    }
}
