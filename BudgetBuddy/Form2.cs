
using System;
using System.Data.SQLite;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Budget_Tracker
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        // ADMIN LOGIN FORM LOAD
        private void Form2_Load(object sender, EventArgs e)
        {
            // Hide password characters
            textBox2.UseSystemPasswordChar = true;

            // Reset show password checkbox
            checkBox1.Checked = false;

            // Focus admin username
            textBox1.Focus();
        }

        // SHOW / HIDE PASSWORD
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        // ADMIN LOGIN BUTTON
        private void button1_Click(object sender, EventArgs e)
        {
            string adminName = textBox1.Text.Trim();
            string password = textBox2.Text;

            // VALIDATE ADMIN NAME
            if (string.IsNullOrWhiteSpace(adminName))
            {
                MessageBox.Show(
                    "Please enter your admin username.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox1.Focus();
                return;
            }

            // VALIDATE PASSWORD
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox2.Focus();
                return;
            }

            button1.Enabled = false;

            try
            {
                using (SQLiteConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // GET STORED ADMIN PASSWORD HASH
                    string query = @"
                        SELECT password
                        FROM adminlogin
                        WHERE adminame = @adminame;";

                    string storedHash = null;

                    using (SQLiteCommand cmd =
                           new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@adminame", adminName);

                        object result = cmd.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            storedHash = result.ToString();
                        }
                    }

                    // VERIFY ADMIN PASSWORD
                    if (storedHash != null &&
                        PasswordHelper.VerifyPassword(password, storedHash))
                    {
                        MessageBox.Show(
                            "Welcome to BudgetBuddy Admin Dashboard!",
                            "Login Successful",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        Form8 adminDashboard = new Form8();

                        adminDashboard.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Invalid admin username or password.",
                            "Login Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning
                        );

                        textBox2.Clear();
                        textBox2.Focus();
                    }
                }
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (!IsDisposed)
                {
                    button1.Enabled = true;
                }
            }
        }

        // EXIT / LOGOUT BUTTON
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to exit BudgetBuddy?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // BACK TO USER LOGIN
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();

            form1.Show();

            this.Hide();
        }

        // PICTURE BOX
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // No action required
        }

        // LABEL
        private void label16_Click(object sender, EventArgs e)
        {
            // No action required
        }
    }
}
