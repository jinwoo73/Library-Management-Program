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
    public partial class ManageUserForm : Form
    {
        private UserData userDAL = new UserData();
        private RentalData rentalData = new RentalData();

        public ManageUserForm()
        {
            InitializeComponent();
            LoadUsers();
            SetupAdminComboBox(); 
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
        }

        private void SetupAdminComboBox()
        {
            cmbIsAdmin.Items.Add("Regular User"); 
            cmbIsAdmin.Items.Add("Administrator");    
        }

        private void LoadUsers(string searchTerm = "")
        {
            List<User> users = userDAL.GetAllUsers();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower(); // Case-insensitive search
                users = users.Where(u => u.Username.ToLower().Contains(searchTerm)).ToList();
            }

            dgvUsers.DataSource = users;
            dgvUsers.Columns["UserId"].HeaderText = "ID";
            dgvUsers.Columns["Username"].HeaderText = "Username";
            dgvUsers.Columns["Password"].HeaderText = "Password"; 
            dgvUsers.Columns["IsAdmin"].HeaderText = "Is Admin"; 
            dgvUsers.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            ClearTextBoxes(); // Clear textboxes after search
        }

        private void LoadUserBorrowedBooks(int userId)
        {
            List<Rental> records = rentalData.GetBorrowedBooksByUserId2(userId);
            dgvUserBorrowedBooks.DataSource = records;

            // Set header text for visible columns
            dgvUserBorrowedBooks.Columns["RecordId"].HeaderText = "Borrow Record ID";
            dgvUserBorrowedBooks.Columns["BookTitle"].HeaderText = "Book Title";
            dgvUserBorrowedBooks.Columns["Author"].HeaderText = "Author";
            dgvUserBorrowedBooks.Columns["Publisher"].HeaderText = "Publisher";
            dgvUserBorrowedBooks.Columns["ISBN"].HeaderText = "ISBN";
            dgvUserBorrowedBooks.Columns["BorrowDate"].HeaderText = "Borrow Date";
            dgvUserBorrowedBooks.Columns["ReturnDate"].HeaderText = "Return Date";
            dgvUserBorrowedBooks.Columns["BookId"].HeaderText = "Book ID";
            dgvUserBorrowedBooks.Columns["UserId"].HeaderText = "User ID";
            dgvUserBorrowedBooks.Columns["Username"].HeaderText = "Username";
            // Hide internal or less relevant columns
            //dgvUserBorrowedBooks.Columns["BookId"].Visible = false;
            dgvUserBorrowedBooks.Columns["UserId"].Visible = false;
            dgvUserBorrowedBooks.Columns["Username"].Visible = false;
            dgvUserBorrowedBooks.Columns["IsAvailable"].Visible = false;

            dgvUserBorrowedBooks.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

        }

        private void ClearTextBoxes()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
            cmbIsAdmin.SelectedIndex = -1; // Deselect
        }

        // Update textboxes when DataGridView selection changes
        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvUsers.SelectedRows[0];
                int userId = (int)row.Cells["UserId"].Value;

                txtUsername.Text = row.Cells["Username"].Value?.ToString();
                txtPassword.Text = row.Cells["Password"].Value?.ToString(); 
                bool isAdmin = (bool)row.Cells["IsAdmin"].Value;
                cmbIsAdmin.SelectedItem = isAdmin ? "Administrator" : "Regular User";

                LoadUserBorrowedBooks(userId);
            }
            else
            {
                ClearTextBoxes();
                dgvUserBorrowedBooks.DataSource = null; // Clear borrow list
            }
        }

        private void btnUpdateUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || cmbIsAdmin.SelectedItem == null)
            {
                MessageBox.Show("Please enter/select username, password, and user type.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedUserId = (int)dgvUsers.SelectedRows[0].Cells["UserId"].Value;
            string originalUsername = dgvUsers.SelectedRows[0].Cells["Username"].Value.ToString();

            // Check for duplicate username if username is changed
            if (txtUsername.Text.Trim() != originalUsername && userDAL.GetUserByUsername(txtUsername.Text.Trim()) != null)
            {
                MessageBox.Show("Username already exists. Please use a different one.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            User updatedUser = new User
            {
                UserId = selectedUserId,
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text.Trim(),
                IsAdmin = cmbIsAdmin.SelectedItem.ToString() == "Administrator" 
            };

            try
            {
                if (userDAL.UpdateUser(updatedUser))
                {
                    MessageBox.Show("User information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers(); 
                    dgvUserBorrowedBooks.DataSource = null; // Clear borrow list
                }
                else
                {
                    MessageBox.Show("Failed to update user information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during user update: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a user to delete.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedUserId = (int)dgvUsers.SelectedRows[0].Cells["UserId"].Value;
            string selectedUsername = dgvUsers.SelectedRows[0].Cells["Username"].Value.ToString();
            bool isAdmin = (bool)dgvUsers.SelectedRows[0].Cells["IsAdmin"].Value;

            if (isAdmin) // Prevent deleting admin accounts
            {
                MessageBox.Show("Cannot delete an administrator account.", "Deletion Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete user '{selectedUsername}'? All borrow records for this user will also be deleted.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (rentalData.GetBorrowedBooksByUserId(selectedUserId).Any(br => br.ReturnDate == null))
                {
                    MessageBox.Show("This user currently has borrowed books. They must return all books before their account can be deleted.", "Deletion Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (userDAL.DeleteUser(selectedUserId))
                {
                    MessageBox.Show("User deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers(); 
                    dgvUserBorrowedBooks.DataSource = null; // Clear borrow list
                }
                else
                {
                    MessageBox.Show("Failed to delete user.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSearchUsers_Click(object sender, EventArgs e)
        {
            LoadUsers(txtSearch.Text);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboardForm adminForm = new AdminDashboardForm();
            adminForm.Show();
            this.Close();
        }
    }
}
