using LibrarySQLite.Data;
using LibrarySQLite.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibrarySQLite.Forms
{
    public partial class LoginForm : Form
    {
        private UserData userDAL = new UserData();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter both username and password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User user = userDAL.GetUserByUsername(username);

            if (user != null && user.Password == password) 
            {
                MessageBox.Show($"Welcome, {user.Username}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (user.IsAdmin) // Admin
                {
                    AdminDashboardForm adminForm = new AdminDashboardForm();
                    adminForm.Show();
                }
                else // Regular user
                {
                    UserDashboardForm userForm = new UserDashboardForm(user.UserId, user.Username);
                    userForm.Show();
                }
                this.Hide(); 
            }
            else
            {
                MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog(); // Show as a modal dialog
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit(); // Exit the application completely
        }
    }
}
