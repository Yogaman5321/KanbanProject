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
    public partial class Kanaban501 : Form
    {
        public Kanaban501()
        {
            InitializeComponent();
            ReadInFile();


            toDoBox.SelectedIndexChanged += ToDoBox_SelectedIndexChanged;
            workingOnBox.SelectedIndexChanged += WorkingOnBox_SelectedIndexChanged;
            doneBox.SelectedIndexChanged += DoneBox_SelectedIndexChanged;


        }



        private void ReadInFile()
        {
            string filePath = "GoalActivity.txt";

            if (System.IO.File.Exists(filePath))
            {
                var lines = System.IO.File.ReadAllLines(filePath);
                foreach (string singleLine in lines)
                {
                    string[] splitLine = singleLine.Split(new string[] { "|" }, StringSplitOptions.None);
                    if (splitLine[3].Equals("To Do")) toDoBox.Items.Add(splitLine[0]);
                    if (splitLine[3].Equals("Working On")) workingOnBox.Items.Add(splitLine[0]);
                    if (splitLine[3].Equals("Done")) doneBox.Items.Add(splitLine[0]);
                }
            }
        }

        public void RefreshListBoxes()
        {
            toDoBox.Items.Clear();
            workingOnBox.Items.Clear();
            doneBox.Items.Clear();
            ReadInFile();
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
            using (var addEdit = new AddEdit())
            {
                if (addEdit.ShowDialog(this) == DialogResult.OK)
                {
                    RefreshListBoxes();
                }
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            string selectedString;
            
            if (toDoBox.SelectedItem != null)
            {
                selectedString = toDoBox.SelectedItem.ToString();
            }
            else if (workingOnBox.SelectedItem != null)
            {
                selectedString = workingOnBox.SelectedItem.ToString();
            }
            else if (doneBox.SelectedItem != null)
            {
                selectedString = doneBox.SelectedItem.ToString();
            }
            else
            {
                MessageBox.Show("Please select an item to edit.");
                return;
            }

            string filePath = "GoalActivity.txt";
            string fullLine = null;

            if (System.IO.File.Exists(filePath))
            {
                var lines = System.IO.File.ReadAllLines(filePath);
                fullLine = lines.FirstOrDefault(line => line.Contains(selectedString));
            }
            if(fullLine != null)
            {
                using (var addEdit = new AddEdit(fullLine))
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
            string selectedString;
            ListBox selectedBox = null;
            if (toDoBox.SelectedItem != null)
            {
                selectedString = toDoBox.SelectedItem.ToString();
                selectedBox = toDoBox;
            }
            else if (workingOnBox.SelectedItem != null)
            {
                selectedString = workingOnBox.SelectedItem.ToString();
                selectedBox = workingOnBox;
            }
            else if (doneBox.SelectedItem != null)
            {
                selectedString = doneBox.SelectedItem.ToString();
                selectedBox = doneBox;
            }
            else
            {
                MessageBox.Show("Please select an item to delete.");
                return;
            }

            string filePath = "GoalActivity.txt";

            if (System.IO.File.Exists(filePath))
            {
                var lines = System.IO.File.ReadAllLines(filePath).ToList();
                var lineToRemove = lines.FirstOrDefault(line =>
                {
                    var split = line.Split(new string[] { "|" }, StringSplitOptions.None);
                    return split.Length > 0 && split[0] == selectedString;
                });

                if (lineToRemove != null)
                {
                    lines.Remove(lineToRemove);
                    System.IO.File.WriteAllLines(filePath, lines);
                    selectedBox.Items.Remove(selectedString);
                }
                else MessageBox.Show("Could not find the item in the file.");
            }
            else MessageBox.Show("Could not find file.");

        }
    }
}
