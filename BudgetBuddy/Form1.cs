
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Budget_Tracker
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Form1_Load(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = true;
            checkBox1.Checked = false;

            UserSession.Clear();
        }

        // SHOW / HIDE PASSWORD
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }

        // USER LOGIN
        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string password = textBox2.Text;

            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Please enter your username.");
                textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your password.");
                textBox2.Focus();
                return;
            }

            button1.Enabled = false;

            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT Id, password
                        FROM userlogin
                        WHERE username = @username
                        AND status = 'Active';";

                    using (SQLiteCommand cmd =
                           new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@username", username);

                        using (SQLiteDataReader reader =
                               cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int userId =
                                    Convert.ToInt32(reader["Id"]);

                                string storedHash =
                                    reader["password"].ToString();

                                if (PasswordHelper.VerifyPassword(
                                    password, storedHash))
                                {
                                    // STORE CURRENT USER INFORMATION
                                    UserSession.UserID = userId;
                                    UserSession.Username = username;

                                    MessageBox.Show(
                                        "Welcome to BudgetBuddy!",
                                        "Login Successful",
                                        MessageBoxButtons.OK,
                                        MessageBoxIcon.Information
                                    );

                                    Form3 dashboard = new Form3();
                                    dashboard.Show();

                                    this.Hide();

                                    return;
                                }
                            }
                        }
                    }
                }

                // LOGIN FAILED
                UserSession.Clear();

                MessageBox.Show(
                    "Invalid username or password, or your account is inactive.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox2.Clear();
                textBox2.Focus();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred: " + ex.Message,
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

        // ADMIN LOGIN
        private void button2_Click(object sender, EventArgs e)
        {
            UserSession.Clear();

            Form2 form2 = new Form2();
            form2.Show();

            this.Hide();
        }

        // EXIT APPLICATION
        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // REGISTRATION BUTTON
        private void button4_Click(object sender, EventArgs e)
        {
            Form10 registerForm = new Form10(this);
            registerForm.Show();

            this.Hide();
        }
    }
}
