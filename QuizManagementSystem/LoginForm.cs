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
    public partial class LoginForm : Form
    {
        public AdminProfile AdminProfile { private get; set; }
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var userName = "admin";
            var pass = "@1234";
            var userType = "Admin";

            if(tbUserName.Text.Trim() == userName.Trim() 
                && tbPassword.Text == pass.Trim()
                && userType=="Admin")
            {

                if (AdminProfile == null)
                {
                    AdminProfile = new AdminProfile(this);
                }
                AdminProfile.Text = "Welcome " + userName;
                this.Hide();
                AdminProfile.Show();
                //MessageBox.Show("Welcome "+ userName);
            }
            else
            {
                MessageBox.Show("Login Failed!!");
            }
        }

        
    }
}
