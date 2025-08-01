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
    public partial class AdminDashboardForm : Form
    {
        public AdminDashboardForm()
        {
            InitializeComponent();
        }
        private void btnManageBooks_Click(object sender, EventArgs e)
        {
            ManageBookForm manageBooksForm = new ManageBookForm();
            manageBooksForm.Show();
            this.Hide(); 
        }

        private void btnManageUsers_Click(object sender, EventArgs e)
        {
            ManageUserForm manageUsersForm = new ManageUserForm();
            manageUsersForm.Show();
            this.Hide(); 
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Close(); 
        }
    }
}
