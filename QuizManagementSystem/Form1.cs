using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizManagementSystem
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
            //button1.Click += btnSaveInfo_Click;
        }

        private void btnSaveInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show($"Your Name is :{tbName.Text} " +
                $"and Student ID is {tbStudentID.Text}, Gender: Male :{rbMale.Checked}, Female: {rbFemale.Checked}" +
                $"\nFootball:{cbFootball.Checked}, Cricket:{cbCricket.Checked}, Walking:{cbWalking.Checked}");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            getLCBSelectedItem(clbHobby);
            
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            //clbHobby.SelectionMode = SelectionMode.MultiSimple;
        }

        void getLCBSelectedItem(CheckedListBox checkedListBox)
        {
            var selectedItems = $"{checkedListBox.CheckedItems.Count} Item(s) checked\n ";
            foreach (var item in checkedListBox.CheckedItems)
            {
                selectedItems += item.ToString() + ", ";
            }
            MessageBox.Show(selectedItems);
        }
    }
}
