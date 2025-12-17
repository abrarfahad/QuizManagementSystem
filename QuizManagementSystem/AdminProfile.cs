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
    public partial class AdminProfile : Form
    {
        LoginForm _loginForm;
        public AdminProfile(LoginForm loginForm)
        {
            _loginForm = loginForm;
            InitializeComponent();
            this.FormClosing += AdminProfile_FormClosing;
        }

        private void AdminProfile_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Hide();
            _loginForm.AdminProfile = this;
            _loginForm.Show();
        }
    }
}
