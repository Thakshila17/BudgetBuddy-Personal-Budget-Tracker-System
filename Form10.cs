
using System;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Budget_Tracker
{
    public partial class Form10 : Form
    {
        private Form1 loginForm;

        // DEFAULT CONSTRUCTOR
        public Form10()
        {
            InitializeComponent();
            SetupRegistrationForm();
        }

        // CONSTRUCTOR FROM LOGIN FORM
        public Form10(Form1 existingLoginForm)
        {
            InitializeComponent();

            loginForm = existingLoginForm;

            SetupRegistrationForm();
        }

        // REGISTRATION FORM SETUP
        private void SetupRegistrationForm()
        {
            textBox3.UseSystemPasswordChar = true;
            textBox4.UseSystemPasswordChar = true;

            checkBox1.Checked = false;

            // Connect Show Password checkbox
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
        }

        // SHOW / HIDE PASSWORD
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            bool showPassword = checkBox1.Checked;

            textBox3.UseSystemPasswordChar = !showPassword;
            textBox4.UseSystemPasswordChar = !showPassword;
        }

        // REGISTER BUTTON
        private void button1_Click(object sender, EventArgs e)
        {
            string username = textBox1.Text.Trim();
            string email = textBox2.Text.Trim();
            string password = textBox3.Text;
            string confirmPassword = textBox4.Text;

            // VALIDATE EMPTY FIELDS
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show(
                    "Please fill in all fields.",
                    "Registration",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // VALIDATE USERNAME
            if (username.Length < 3)
            {
                MessageBox.Show(
                    "Username must contain at least 3 characters.",
                    "Invalid Username",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox1.Focus();
                return;
            }

            // VALIDATE EMAIL
            try
            {
                var emailAddress = new System.Net.Mail.MailAddress(email);

                if (emailAddress.Address != email)
                    throw new FormatException();
            }
            catch
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox2.Focus();
                return;
            }

            // VALIDATE PASSWORD LENGTH
            if (password.Length < 8)
            {
                MessageBox.Show(
                    "Password must contain at least 8 characters.",
                    "Weak Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox3.Focus();
                return;
            }

            // CHECK PASSWORD MATCH
            if (password != confirmPassword)
            {
                MessageBox.Show(
                    "Passwords do not match.",
                    "Registration",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox4.Clear();
                textBox4.Focus();
                return;
            }

            button1.Enabled = false;

            try
            {
                using (SQLiteConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // CHECK EXISTING USERNAME OR EMAIL
                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM userlogin
                        WHERE username = @username
                        OR email = @email;";

                    using (SQLiteCommand checkCmd =
                           new SQLiteCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue(
                            "@username", username);

                        checkCmd.Parameters.AddWithValue(
                            "@email", email);

                        int existingUser = Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                        if (existingUser > 0)
                        {
                            MessageBox.Show(
                                "Username or email already exists. Please use another.",
                                "Registration Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return;
                        }
                    }

                    // HASH PASSWORD BEFORE SAVING
                    string hashedPassword =
                        PasswordHelper.HashPassword(password);

                    // INSERT NEW USER
                    string insertQuery = @"
                        INSERT INTO userlogin
                        (username, email, password, user_type, status)
                        VALUES
                        (@username, @email, @password, 'user', 'Active');";

                    using (SQLiteCommand cmd =
                           new SQLiteCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@username", username);

                        cmd.Parameters.AddWithValue(
                            "@email", email);

                        cmd.Parameters.AddWithValue(
                            "@password", hashedPassword);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Your account has been created successfully!\nYou can now log in.",
                    "Registration Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // RETURN TO LOGIN FORM
                if (loginForm != null && !loginForm.IsDisposed)
                {
                    loginForm.Show();
                    loginForm.BringToFront();
                    loginForm.Activate();
                }
                else
                {
                    Form1 form1 = new Form1();
                    form1.Show();
                }

                this.Close();
            }
            catch (SQLiteException ex)
            {
                MessageBox.Show(
                    "Database Error: " + ex.Message,
                    "Registration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Registration Error: " + ex.Message,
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

        // LOGIN HERE BUTTON
        private void button2_Click(object sender, EventArgs e)
        {
            if (loginForm != null && !loginForm.IsDisposed)
            {
                loginForm.Show();
                loginForm.BringToFront();
                loginForm.Activate();
            }
            else
            {
                Form1 form1 = new Form1();
                form1.Show();
            }

            this.Close();
        }
    }
}
