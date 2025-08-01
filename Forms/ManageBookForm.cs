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
    public partial class ManageBookForm : Form
    {
        private BookData bookData = new BookData();

        public ManageBookForm()
        {
            InitializeComponent();
            SetupSearchComboBox();
            LoadBooks(); 
            dgvBooks.SelectionChanged += dgvBooks_SelectionChanged;
        }

        private void SetupSearchComboBox()
        {
            cmbSearchBy.Items.Add("Title");
            cmbSearchBy.Items.Add("Author");
            cmbSearchBy.Items.Add("ISBN");
            cmbSearchBy.Items.Add("Username");
            cmbSearchBy.SelectedIndex = 0; // Select 'Title' as default
        }

        private void LoadBooks(string searchTerm = "", string searchBy = "")
        {
            List<Rental> books = bookData.GetAllBooksForAdmin();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                switch (searchBy)
                {
                    case "Title":
                        books = books.Where(b => b.BookTitle != null && b.BookTitle.ToLower().Contains(searchTerm)).ToList();
                        break;
                    case "Author":
                        books = books.Where(b => b.Author != null && b.Author.ToLower().Contains(searchTerm)).ToList();
                        break;
                    case "ISBN":
                        books = books.Where(b => b.ISBN != null && b.ISBN.ToLower().Contains(searchTerm)).ToList();
                        break;
                    case "Username":
                        books = books.Where(b => b.Username != null && b.Username.ToLower().Contains(searchTerm)).ToList();
                        break;
                }
            }

            dgvBooks.DataSource = books;

            // Hide unwanted columns
            dgvBooks.Columns["RecordId"].Visible = false;
            dgvBooks.Columns["UserId"].Visible = false;

            // Set header text
            dgvBooks.Columns["BookId"].HeaderText = "Book ID";
            dgvBooks.Columns["BookTitle"].HeaderText = "Title";
            dgvBooks.Columns["Author"].HeaderText = "Author";
            dgvBooks.Columns["Publisher"].HeaderText = "Publisher";
            dgvBooks.Columns["ISBN"].HeaderText = "ISBN";
            dgvBooks.Columns["IsAvailable"].HeaderText = "Available";
            dgvBooks.Columns["Username"].HeaderText = "Rented By";
            dgvBooks.Columns["BorrowDate"].HeaderText = "Borrow Date";
            dgvBooks.Columns["ReturnDate"].HeaderText = "Return Date";

            // Reorder columns
            dgvBooks.Columns["BookId"].DisplayIndex = 0;
            dgvBooks.Columns["BookTitle"].DisplayIndex = 1;
            dgvBooks.Columns["Author"].DisplayIndex = 2;
            dgvBooks.Columns["Publisher"].DisplayIndex = 3;
            dgvBooks.Columns["ISBN"].DisplayIndex = 4;
            dgvBooks.Columns["IsAvailable"].DisplayIndex = 5;
            dgvBooks.Columns["Username"].DisplayIndex = 6;
            dgvBooks.Columns["BorrowDate"].DisplayIndex = 7;
            dgvBooks.Columns["ReturnDate"].DisplayIndex = 8;


            dgvBooks.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            ClearTextBoxes();

        }

        private void ClearTextBoxes()
        {
            txtTitle.Text = "";
            txtAuthor.Text = "";
            txtPublisher.Text = "";
            txtISBN.Text = "";
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Title and Author are required fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Book newBook = new Book
            {
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Publisher = txtPublisher.Text.Trim(),
                ISBN = txtISBN.Text.Trim(),
                IsAvailable = true // New books are available by default
            };

            try
            {
                if (bookData.AddBook(newBook))
                {
                    MessageBox.Show("Book registered successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks(); // Refresh list after change
                }
                else
                {
                    MessageBox.Show("Failed to register book.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during book registration: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdateBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to update.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtAuthor.Text))
            {
                MessageBox.Show("Title and Author are required fields.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedBookId = (int)dgvBooks.SelectedRows[0].Cells["BookId"].Value;

            Book updatedBook = new Book
            {
                BookId = selectedBookId,
                Title = txtTitle.Text.Trim(),
                Author = txtAuthor.Text.Trim(),
                Publisher = txtPublisher.Text.Trim(),
                ISBN = txtISBN.Text.Trim(),
                IsAvailable = (bool)dgvBooks.SelectedRows[0].Cells["IsAvailable"].Value 
            };

            try
            {
                if (bookData.UpdateBook(updatedBook))
                {
                    MessageBox.Show("Book information updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks();
                }
                else
                {
                    MessageBox.Show("Failed to update book information.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error during book update: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteBook_Click(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a book to delete.", "Selection Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int selectedBookId = (int)dgvBooks.SelectedRows[0].Cells["BookId"].Value;
            string bookTitle = dgvBooks.SelectedRows[0].Cells["BookTitle"].Value.ToString();

            DialogResult confirm = MessageBox.Show($"Are you sure you want to delete the book '{bookTitle}'? All related borrow records will also be deleted.", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                if (bookData.DeleteBook(selectedBookId))
                {
                    MessageBox.Show("Book deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBooks(); 
                }
                else
                {
                    MessageBox.Show("Failed to delete book.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvBooks_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvBooks.SelectedRows[0];
                txtTitle.Text = row.Cells["BookTitle"].Value?.ToString();
                txtAuthor.Text = row.Cells["Author"].Value?.ToString();
                txtPublisher.Text = row.Cells["Publisher"].Value?.ToString();
                txtISBN.Text = row.Cells["ISBN"].Value?.ToString();
            }
            else
            {
                ClearTextBoxes();
            }
        }

        private void btnSearchBooks_Click(object sender, EventArgs e)
        {
            LoadBooks(txtSearch.Text, cmbSearchBy.SelectedItem.ToString());
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            AdminDashboardForm adminForm = new AdminDashboardForm();
            adminForm.Show();
            this.Close();
        }
    }
}
