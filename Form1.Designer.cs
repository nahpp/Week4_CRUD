namespace Week4_CRUD
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Panel pnlSidebar;
            lblHeading = new Label();
            lblTagline = new Label();
            lblTitle = new Label();
            txtTitle = new TextBox();
            lblAuthor = new Label();
            txtAuthor = new TextBox();
            lblRating = new Label();
            txtRating = new TextBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            lblFooter = new Label();
            lblCollection = new Label();
            lblDescription = new Label();
            dgvBooks = new DataGridView();
            btnRefresh = new Button();
            btnDelete = new Button();
            lblStatus = new Label();
            pnlSidebar = new Panel();
            pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBooks).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.FromArgb(24, 59, 78);
            pnlSidebar.Controls.Add(lblHeading);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(300, 518);
            pnlSidebar.TabIndex = 0;
            // 
            // lblHeading
            // 
            lblHeading.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.ForeColor = Color.White;
            lblHeading.Location = new Point(24, 15);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(252, 109);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "Personal Library";
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTagline
            // 
            lblTagline.BackColor = Color.FromArgb(24, 59, 78);
            lblTagline.ForeColor = Color.FromArgb(180, 206, 215);
            lblTagline.Location = new Point(24, 122);
            lblTagline.Name = "lblTagline";
            lblTagline.Size = new Size(252, 40);
            lblTagline.TabIndex = 1;
            lblTagline.Text = "Organize and manage your books.";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.BackColor = Color.FromArgb(24, 59, 78);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(24, 160);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(85, 23);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Book Title";
            // 
            // txtTitle
            // 
            txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTitle.Font = new Font("Segoe UI", 12F);
            txtTitle.Location = new Point(24, 185);
            txtTitle.Name = "txtTitle";
            txtTitle.PlaceholderText = "Enter book title...";
            txtTitle.Size = new Size(252, 34);
            txtTitle.TabIndex = 0;
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.BackColor = Color.FromArgb(24, 59, 78);
            lblAuthor.ForeColor = Color.White;
            lblAuthor.Location = new Point(24, 235);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new Size(63, 23);
            lblAuthor.TabIndex = 3;
            lblAuthor.Text = "Author";
            // 
            // txtAuthor
            // 
            txtAuthor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAuthor.Font = new Font("Segoe UI", 12F);
            txtAuthor.Location = new Point(24, 260);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.PlaceholderText = "Enter author name...";
            txtAuthor.Size = new Size(252, 34);
            txtAuthor.TabIndex = 1;
            // 
            // lblRating
            // 
            lblRating.AutoSize = true;
            lblRating.BackColor = Color.FromArgb(24, 59, 78);
            lblRating.ForeColor = Color.White;
            lblRating.Location = new Point(24, 310);
            lblRating.Name = "lblRating";
            lblRating.Size = new Size(101, 23);
            lblRating.TabIndex = 4;
            lblRating.Text = "Rating (1–5)";
            // 
            // txtRating
            // 
            txtRating.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtRating.Font = new Font("Segoe UI", 12F);
            txtRating.Location = new Point(24, 335);
            txtRating.Name = "txtRating";
            txtRating.PlaceholderText = "Enter rating...";
            txtRating.Size = new Size(252, 34);
            txtRating.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(116, 194, 189);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdd.ForeColor = Color.FromArgb(24, 59, 78);
            btnAdd.Location = new Point(24, 390);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(252, 40);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Add Book";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(233, 237, 239);
            btnUpdate.Cursor = Cursors.Hand;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = Color.FromArgb(24, 59, 78);
            btnUpdate.Location = new Point(24, 445);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(120, 36);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(49, 84, 10);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(156, 445);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 36);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // lblFooter
            // 
            lblFooter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblFooter.AutoSize = true;
            lblFooter.BackColor = Color.Transparent;
            lblFooter.Font = new Font("Segoe UI", 9F);
            lblFooter.ForeColor = Color.FromArgb(180, 206, 215);
            lblFooter.Location = new Point(24, 520);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(141, 20);
            lblFooter.TabIndex = 6;
            lblFooter.Text = "PERSONAL LIBRARY";
            // 
            // lblCollection
            // 
            lblCollection.AutoSize = true;
            lblCollection.Font = new Font("Segoe UI", 22F);
            lblCollection.ForeColor = Color.FromArgb(24, 59, 78);
            lblCollection.Location = new Point(325, 30);
            lblCollection.Name = "lblCollection";
            lblCollection.Size = new Size(307, 50);
            lblCollection.TabIndex = 7;
            lblCollection.Text = "Library Collection";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.FromArgb(102, 121, 136);
            lblDescription.Location = new Point(328, 80);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(308, 23);
            lblDescription.TabIndex = 8;
            lblDescription.Text = "View and manage stored book records.";
            // 
            // dgvBooks
            // 
            dgvBooks.AllowUserToAddRows = false;
            dgvBooks.AllowUserToDeleteRows = false;
            dgvBooks.AllowUserToResizeRows = false;
            dgvBooks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvBooks.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBooks.BackgroundColor = Color.White;
            dgvBooks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBooks.Location = new Point(306, 141);
            dgvBooks.MultiSelect = false;
            dgvBooks.Name = "dgvBooks";
            dgvBooks.ReadOnly = true;
            dgvBooks.RowHeadersWidth = 51;
            dgvBooks.Size = new Size(582, 289);
            dgvBooks.TabIndex = 1;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.BackColor = Color.FromArgb(233, 237, 239);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.FromArgb(52, 75, 92);
            btnRefresh.Location = new Point(325, 445);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(145, 36);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh List";
            btnRefresh.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.BackColor = Color.FromArgb(243, 227, 227);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(0, 0, 0, 0);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.FromArgb(155, 68, 68);
            btnDelete.Location = new Point(713, 445);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(175, 36);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Delete Selected";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(325, 491);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(111, 23);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Status: Ready";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(900, 518);
            Controls.Add(lblStatus);
            Controls.Add(btnDelete);
            Controls.Add(btnRefresh);
            Controls.Add(dgvBooks);
            Controls.Add(lblDescription);
            Controls.Add(lblCollection);
            Controls.Add(lblFooter);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(txtRating);
            Controls.Add(lblRating);
            Controls.Add(txtAuthor);
            Controls.Add(lblAuthor);
            Controls.Add(txtTitle);
            Controls.Add(lblTitle);
            Controls.Add(lblTagline);
            Controls.Add(pnlSidebar);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Library Management System";
            Load += Form1_Load;
            pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBooks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeading;
        private Label lblTagline;
        private Label lblTitle;
        private TextBox txtTitle;
        private Label lblAuthor;
        private TextBox txtAuthor;
        private Label lblRating;
        private TextBox txtRating;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnClear;
        private Label lblFooter;
        private Label lblCollection;
        private Label lblDescription;
        private DataGridView dgvBooks;
        private Button btnRefresh;
        private Button btnDelete;
        private Label lblStatus;
    }
}
