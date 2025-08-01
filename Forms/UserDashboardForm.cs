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
    public partial class UserDashboardForm : Form
    {
        private int currentUserId;

        public UserDashboardForm(int userId, string username)
        {
            InitializeComponent();
            this.currentUserId = userId;
        }

        private void btnBorrowReturn_Click(object sender, EventArgs e)
        {
            BorrowReturnForm borrowReturnForm = new BorrowReturnForm(currentUserId);
            borrowReturnForm.Show();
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
