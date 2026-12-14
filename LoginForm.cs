using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Week4_CRUD
{
    public partial class LoginForm : Form
    {
        public string AuthenticatedUsername { get; private set; } = string.Empty;

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Button btnRegister;

        public LoginForm()
        {
            Text = "Personal Library System - Sign In";
            Size = new Size(380, 230);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            Label lblUser = new Label { Text = "Username:", Location = new Point(30, 30), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(120, 27), Width = 200 };

            Label lblPass = new Label { Text = "Password:", Location = new Point(30, 70), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(120, 67), Width = 200, UseSystemPasswordChar = true };

            btnLogin = new Button { Text = "Login", Location = new Point(120, 115), Width = 95, Height = 30 };
            btnRegister = new Button { Text = "Register", Location = new Point(225, 115), Width = 95, Height = 30 };

            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
            AcceptButton = btnLogin;

            Controls.AddRange(new Control[] { lblUser, txtUsername, lblPass, txtPassword, btnLogin, btnRegister });
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || password.Length < 6)
            {
                MessageBox.Show("Enter a username and a password of at least 6 characters.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var (salt, hash) = SecurityHelper.HashPassword(password);

                using SqlConnection conn = DatabaseConnection.GetConnection();
                string sql = "INSERT INTO dbo.Users (Username, Salt, Hash) VALUES (@Username, @Salt, @Hash)";
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                cmd.Parameters.Add("@Salt", SqlDbType.VarBinary, 16).Value = salt;
                cmd.Parameters.Add("@Hash", SqlDbType.VarBinary, 32).Value = hash;

                conn.Open();
                cmd.ExecuteNonQuery();

                SecurityHelper.Log("INFO", $"New user registered: {username}");
                MessageBox.Show("Account created! You can now click Login.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("That username already exists.",
                    "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SecurityHelper.Log("ERROR", $"Registration failed: {ex.Message}");
                MessageBox.Show("Unable to complete registration. Please check the database connection.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Invalid username or password.",
                    "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using SqlConnection conn = DatabaseConnection.GetConnection();
                string sql = "SELECT Salt, Hash FROM dbo.Users WHERE Username = @Username";
                using SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    byte[] salt = (byte[])reader["Salt"];
                    byte[] storedHash = (byte[])reader["Hash"];

                    if (SecurityHelper.VerifyPassword(password, salt, storedHash))
                    {
                        AuthenticatedUsername = username;
                        SecurityHelper.Log("INFO", $"User signed in: {username}");
                        DialogResult = DialogResult.OK;
                        Close();
                        return;
                    }
                }

                // Generic error message prevents user enumeration
                SecurityHelper.Log("WARN", $"Failed login attempt for username: {username}");
                MessageBox.Show("Invalid username or password.",
                    "Authentication Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                SecurityHelper.Log("ERROR", $"Login database error: {ex.Message}");
                MessageBox.Show("Unable to verify credentials. Please check the database connection.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}