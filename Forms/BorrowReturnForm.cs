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
    public partial class BorrowReturnForm : Form
    {
        private int currentUserId;
        private BookData bookData = new BookData();
        private RentalData rentalData = new RentalData();

        public BorrowReturnForm(int userId)
        {
            InitializeComponent();
            SetupSearchComboBox();
            this.currentUserId = userId;
            LoadBooks(); 
        }

        private void SetupSearchComboBox()
        {
            cmbSearchBy.Items.Add("Title");
            cmbSearchBy.Items.Add("Author");
            cmbSearchBy.Items.Add("ISBN");
            cmbSearchBy.SelectedIndex = 0; // Select 'Title' as default
        }

        private void LoadBooks(string searchTerm = "", string searchBy = "")
        {
            List<Book> books = bookData.GetAllBooks();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower(); // Case-insensitive search
                switch (searchBy)
                {
                    case "Title":
                        books = books.Where(b => b.Title.ToLower().Contains(searchTerm)).ToList();
                        break;
                    case "Author":
                        books = books.Where(b => b.Author.ToLower().Contains(searchTerm)).ToList();
                        break;
                    case "ISBN":
                        books = books.Where(b => b.ISBN != null && b.ISBN.ToLower().Contains(searchTerm)).ToList();
                        break;
                    default:
                        break;
                }
            }
            // List of available books (IsAvailable = true)
            List<Book> availableBooks = books.Where(b => b.IsAvailable).ToList();
            dgvAvailableBooks.DataSource = availableBooks;
            dgvAvailableBooks.Columns["BookId"].HeaderText = "Book ID";
            dgvAvailableBooks.Columns["Title"].HeaderText = "Title";
            dgvAvailableBooks.Columns["Author"].HeaderText = "Author";
            dgvAvailableBooks.Columns["Publisher"].HeaderText = "Publisher";
            dgvAvailableBooks.Columns["ISBN"].HeaderText = "ISBN";
            dgvAvailableBooks.Columns["IsAvailable"].HeaderText = "Is Available"; 
            dgvAvailableBooks.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            // List of books currently borrowed by the user 
            List<Rental> borrowedBooks = rentalData.GetBorrowedBooksByUserId2(currentUserId).ToList();
            dgvBorrowedBooks.DataSource = borrowedBooks;

            // Set header text for visible columns
            dgvBorrowedBooks.Columns["RecordId"].HeaderText = "Borrow Record ID";
            dgvBorrowedBooks.Columns["BookTitle"].HeaderText = "Book Title";
            dgvBorrowedBooks.Columns["Author"].HeaderText = "Author";
            dgvBorrowedBooks.Columns["Publisher"].HeaderText = "Publisher";
            dgvBorrowedBooks.Columns["ISBN"].HeaderText = "ISBN";
            dgvBorrowedBooks.Columns["BorrowDate"].HeaderText = "Borrow Date";
            dgvBorrowedBooks.Columns["ReturnDate"].HeaderText = "Return Date";

            // Hide internal or less relevant columns
            dgvBorrowedBooks.Columns["RecordId"].Visible = false;
            dgvBorrowedBooks.Columns["BookId"].Visible = false;
            dgvBorrowedBooks.Columns["UserId"].Visible = false;
            dgvBorrowedBooks.Columns["Username"].Visible = false;
            dgvBorrowedBooks.Columns["IsAvailable"].Visible = false;

            dgvBorrowedBooks.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (dgvAvailableBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to borrow.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedBookId = (int)dgvAvailableBooks.SelectedRows[0].Cells["BookId"].Value;
            string bookTitle = dgvAvailableBooks.SelectedRows[0].Cells["Title"].Value.ToString();

            if (rentalData.BorrowBook(currentUserId, selectedBookId))
            {
                MessageBox.Show($"Successfully borrowed '{bookTitle}'.", "Borrow Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks(); 
            }
            else
            {
                MessageBox.Show("Failed to borrow book.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvBorrowedBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to return.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedRecordId = (int)dgvBorrowedBooks.SelectedRows[0].Cells["RecordId"].Value;
            int selectedBookId = (int)dgvBorrowedBooks.SelectedRows[0].Cells["BookId"].Value;
            string bookTitle = dgvBorrowedBooks.SelectedRows[0].Cells["BookTitle"].Value.ToString();

            if (rentalData.ReturnBook(selectedRecordId, selectedBookId))
            {
                MessageBox.Show($"Successfully returned '{bookTitle}'.", "Return Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks(); 
            }
            else
            {
                MessageBox.Show("Failed to return book.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            UserData userData = new UserData();
            User currentUser = userData.GetAllUsers().FirstOrDefault(u => u.UserId == currentUserId);
            if (currentUser != null)
            {
                UserDashboardForm userForm = new UserDashboardForm(currentUser.UserId, currentUser.Username);
                userForm.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("User information not found. Returning to login screen.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Close();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadBooks(txtSearch.Text, cmbSearchBy.SelectedItem.ToString());
        }
    }
}
