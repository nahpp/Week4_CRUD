using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public partial class Form1 : Form
    {
        private readonly BookRepository repository = new BookRepository();
        private readonly string currentUser;

        private int selectedBookId = 0;
        private List<Book> allBooks = new List<Book>();

        // Week 6 dynamic controls for AppData Filter & CSV Export
        private TextBox txtFilter = new TextBox();
        private Button btnExportCsv = new Button();

        public Form1() : this("Guest")
        {
        }

        public Form1(string username)
        {
            currentUser = string.IsNullOrWhiteSpace(username) ? "User" : username;

            InitializeComponent();
            InitializeWeek6Controls();

            // Display signed-in user and application version in title bar
            Text = $"Personal Library System v{Application.ProductVersion} — Signed in as {currentUser}";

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
            dgvBooks.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.RowHeadersVisible = false;

            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Table design
            dgvBooks.EnableHeadersVisualStyles = false;
            dgvBooks.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 59, 78);
            dgvBooks.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBooks.ColumnHeadersHeight = 38;

            dgvBooks.DefaultCellStyle.SelectionBackColor = Color.FromArgb(216, 235, 232);
            dgvBooks.DefaultCellStyle.SelectionForeColor = Color.FromArgb(24, 59, 78);
            dgvBooks.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 246, 248);
            dgvBooks.RowTemplate.Height = 32;
        }

        // Adds the AppData-persisted Search Filter and Export CSV button cleanly to the existing form
        private void InitializeWeek6Controls()
        {
            Control parentContainer = dgvBooks.Parent ?? this;

            // Position filter bar directly above dgvBooks
            int filterTop = Math.Max(8, dgvBooks.Top - 32);

            Label lblFilter = new Label
            {
                Text = "Filter:",
                AutoSize = true,
                Location = new Point(dgvBooks.Left, filterTop + 4),
                ForeColor = Color.FromArgb(24, 59, 78),
                Font = new Font(Font, FontStyle.Bold)
            };

            txtFilter = new TextBox
            {
                Location = new Point(dgvBooks.Left + 48, filterTop),
                Width = 220,
                PlaceholderText = "Search title or author..."
            };
            txtFilter.TextChanged += TxtFilter_TextChanged;

            btnExportCsv = new Button
            {
                Text = "Export CSV",
                Location = new Point(dgvBooks.Right - 110, filterTop - 2),
                Width = 110,
                Height = 27,
                BackColor = Color.FromArgb(24, 59, 78),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExportCsv.Click += BtnExportCsv_Click;

            parentContainer.Controls.Add(lblFilter);
            parentContainer.Controls.Add(txtFilter);
            parentContainer.Controls.Add(btnExportCsv);
            lblFilter.BringToFront();
            txtFilter.BringToFront();
            btnExportCsv.BringToFront();
        }

        // Load saved AppData preference and database records when the form opens
        private void Form1_Load(object? sender, EventArgs e)
        {
            txtFilter.Text = SecurityHelper.LoadLastFilter();
            LoadBooks();
        }

        // Save user filter preference to %AppData%\PersonalLibrarySystem\settings.txt
        private void TxtFilter_TextChanged(object? sender, EventArgs e)
        {
            SecurityHelper.SaveLastFilter(txtFilter.Text);
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            string query = txtFilter.Text.Trim();

            List<Book> filtered = string.IsNullOrEmpty(query)
                ? allBooks
                : allBooks.Where(b =>
                    b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(query, StringComparison.OrdinalIgnoreCase))
                  .ToList();

            dgvBooks.DataSource = null;
            dgvBooks.DataSource = filtered;

            if (dgvBooks.Columns["BookId"] != null)
            {
                dgvBooks.Columns["BookId"].HeaderText = "ID";
                dgvBooks.Columns["BookId"].FillWeight = 30;
            }

            if (dgvBooks.Columns["Title"] != null)
                dgvBooks.Columns["Title"].HeaderText = "Book Title";

            if (dgvBooks.Columns["Rating"] != null)
                dgvBooks.Columns["Rating"].FillWeight = 40;
        }

        // READ
        private void LoadBooks()
        {
            try
            {
                allBooks = repository.GetAll();
                ApplyFilter();
                ClearFields();

                lblStatus.Text = $"Status: Loaded {allBooks.Count} book(s) for {currentUser}.";
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        // EXPORT CSV (Quotes Title & Author so commas inside titles never break Excel columns)
        private void BtnExportCsv_Click(object? sender, EventArgs e)
        {
            try
            {
                List<Book> booksToExport = repository.GetAll();

                using SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "CSV Files (*.csv)|*.csv",
                    FileName = $"LibraryExport_{DateTime.Now:yyyyMMdd}.csv",
                    Title = "Export Library Catalog to CSV"
                };

                if (sfd.ShowDialog() != DialogResult.OK)
                    return;

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("BookId,Title,Author,Rating");

                foreach (Book b in booksToExport)
                {
                    string safeTitle = $"\"{b.Title.Replace("\"", "\"\"")}\"";
                    string safeAuthor = $"\"{b.Author.Replace("\"", "\"\"")}\"";
                    sb.AppendLine($"{b.BookId},{safeTitle},{safeAuthor},{b.Rating}");
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                SecurityHelper.Log("INFO", $"User '{currentUser}' exported {booksToExport.Count} records to CSV.");
                lblStatus.Text = $"Status: Exported {booksToExport.Count} book(s) to CSV.";

                MessageBox.Show(
                    $"Successfully exported {booksToExport.Count} books to:\n{sfd.FileName}",
                    "CSV Export Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
            catch (Exception ex)
            {
                SecurityHelper.Log("ERROR", $"CSV export error: {ex.Message}");
                MessageBox.Show(
                    "Unable to export CSV file. Please close the file if it is open in Excel and try again.",
                    "Export Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
                    SecurityHelper.Log("INFO", $"User '{currentUser}' added book '{book.Title}'.");
                    LoadBooks();
                    lblStatus.Text = "Status: Book added successfully.";
                }
                else
                {
                    lblStatus.Text = "Status: Book was not added.";
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
            }
        }

        // Select a record
        private void dgvBooks_SelectionChanged(object? sender, EventArgs e)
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
                    SecurityHelper.Log("INFO", $"User '{currentUser}' updated BookId {book.BookId}.");
                    LoadBooks();
                    lblStatus.Text = "Status: Book updated successfully.";
                }
                else
                {
                    lblStatus.Text = "Status: No record was updated.";
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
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
                    SecurityHelper.Log("INFO", $"User '{currentUser}' deleted BookId {selectedBookId}.");
                    LoadBooks();
                    lblStatus.Text = "Status: Book deleted successfully.";
                }
                else
                {
                    lblStatus.Text = "Status: No record was deleted.";
                }
            }
            catch (SqlException ex)
            {
                ShowDatabaseError(ex);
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

        // Friendly database error message + AppData logging
        private void ShowDatabaseError(Exception ex)
        {
            SecurityHelper.Log("ERROR", $"Database failure ({ex.GetType().Name}): {ex.Message}");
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