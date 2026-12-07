
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public partial class Form1 : Form
    {
        private readonly BookRepository repository =
            new BookRepository();

        private int selectedBookId = 0;

        public Form1()
        {
            InitializeComponent();

            // Connect button events
            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            btnRefresh.Click -= btnRefresh_Click;
            btnRefresh.Click += btnRefresh_Click;

            dgvBooks.SelectionChanged -= dgvBooks_SelectionChanged;
            dgvBooks.SelectionChanged += dgvBooks_SelectionChanged;

            Load -= Form1_Load;
            Load += Form1_Load;

            // DataGridView settings
            dgvBooks.AutoGenerateColumns = true;
            dgvBooks.ReadOnly = true;
            dgvBooks.MultiSelect = false;
            dgvBooks.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.RowHeadersVisible = false;

            dgvBooks.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            // Table design
            dgvBooks.EnableHeadersVisualStyles = false;

            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(24, 59, 78);

            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvBooks.ColumnHeadersHeight = 38;

            dgvBooks.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(216, 235, 232);

            dgvBooks.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(24, 59, 78);

            dgvBooks.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(244, 246, 248);

            dgvBooks.RowTemplate.Height = 32;
        }

        // Load database records when the form opens
        private void Form1_Load(object? sender, EventArgs e)
        {
            LoadBooks();
        }

        // READ
        private void LoadBooks()
        {
            try
            {
                dgvBooks.DataSource = null;
                dgvBooks.DataSource = repository.GetAll();

                if (dgvBooks.Columns["BookId"] != null)
                    dgvBooks.Columns["BookId"].HeaderText = "ID";

                if (dgvBooks.Columns["Title"] != null)
                    dgvBooks.Columns["Title"].HeaderText = "Book Title";

                if (dgvBooks.Columns["BookId"] != null)
                    dgvBooks.Columns["BookId"].FillWeight = 30;

                if (dgvBooks.Columns["Rating"] != null)
                    dgvBooks.Columns["Rating"].FillWeight = 40;

                ClearFields();

                lblStatus.Text = "Status: Books loaded successfully.";
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // Input validation
        private bool ValidateInput(out int rating)
        {
            rating = 0;

            string title = txtTitle.Text.Trim();
            string author = txtAuthor.Text.Trim();

            if (string.IsNullOrWhiteSpace(title) ||
                string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show(
                    "Please complete the book title and author.",
                    "Required Fields",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (title.Length > 100 || author.Length > 100)
            {
                MessageBox.Show(
                    "Book title and author must not exceed 100 characters.",
                    "Input Too Long",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (!int.TryParse(txtRating.Text.Trim(), out rating))
            {
                MessageBox.Show(
                    "Please enter a valid whole number for the rating.",
                    "Invalid Rating",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtRating.Focus();
                return false;
            }

            if (rating < 1 || rating > 5)
            {
                MessageBox.Show(
                    "Rating must be between 1 and 5.",
                    "Rating Out of Range",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtRating.Focus();
                return false;
            }

            return true;
        }

        // CREATE
        private void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInput(out int rating))
                return;

            try
            {
                Book book = new Book
                {
                    Title = txtTitle.Text.Trim(),
                    Author = txtAuthor.Text.Trim(),
                    Rating = rating
                };

                if (repository.Add(book))
                {
                    LoadBooks();
                    lblStatus.Text = "Status: Book added successfully.";
                }
                else
                {
                    lblStatus.Text = "Status: Book was not added.";
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // Select a record
        private void dgvBooks_SelectionChanged(
            object? sender, EventArgs e)
        {
            if (dgvBooks.SelectedRows.Count == 0)
            {
                selectedBookId = 0;
                return;
            }

            if (dgvBooks.SelectedRows[0].DataBoundItem is Book book)
            {
                selectedBookId = book.BookId;

                txtTitle.Text = book.Title;
                txtAuthor.Text = book.Author;
                txtRating.Text = book.Rating.ToString();
            }
        }

        // UPDATE
        private void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (selectedBookId == 0)
            {
                MessageBox.Show(
                    "Please select a book to update.",
                    "No Book Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidateInput(out int rating))
                return;

            try
            {
                Book book = new Book
                {
                    BookId = selectedBookId,
                    Title = txtTitle.Text.Trim(),
                    Author = txtAuthor.Text.Trim(),
                    Rating = rating
                };

                if (repository.Update(book))
                {
                    LoadBooks();
                    lblStatus.Text = "Status: Book updated successfully.";
                }
                else
                {
                    lblStatus.Text = "Status: No record was updated.";
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // DELETE
        private void btnDelete_Click(object? sender, EventArgs e)
        {
            if (selectedBookId == 0)
            {
                MessageBox.Show(
                    "Please select a book to delete.",
                    "No Book Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this book?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (result != DialogResult.Yes)
            {
                lblStatus.Text = "Status: Deletion canceled.";
                return;
            }

            try
            {
                if (repository.Delete(selectedBookId))
                {
                    LoadBooks();
                    lblStatus.Text = "Status: Book deleted successfully.";
                }
                else
                {
                    lblStatus.Text = "Status: No record was deleted.";
                }
            }
            catch (SqlException)
            {
                ShowDatabaseError();
            }
        }

        // Clear input fields
        private void ClearFields()
        {
            dgvBooks.ClearSelection();

            selectedBookId = 0;

            txtTitle.Clear();
            txtAuthor.Clear();
            txtRating.Clear();

            txtTitle.Focus();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();

            lblStatus.Text = "Status: Fields cleared.";
        }

        // Refresh database records
        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadBooks();
        }

        // Friendly database error message
        private void ShowDatabaseError()
        {
            lblStatus.Text = "Status: Database operation failed.";

            MessageBox.Show(
                "Unable to complete the database operation. " +
                "Please check the database connection and try again.",
                "Database Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
