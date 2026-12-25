
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Budget_Tracker
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        // USER DASHBOARD LOAD
        private void Form3_Load(object sender, EventArgs e)
        {
            // Check logged-in user
            if (UserSession.UserID <= 0)
            {
                MessageBox.Show(
                    "Your login session has expired. Please log in again.",
                    "Session Expired",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                ReturnToLogin();
                return;
            }

            // Optional: Display username in a dashboard label.
            // Example: label1.Text = "Welcome, " + UserSession.Username;
        }

        // OPEN CHILD FORMS
        private void OpenDashboardForm(Form childForm)
        {
            if (UserSession.UserID <= 0)
            {
                childForm.Dispose();
                MessageBox.Show("Please log in again.");
                ReturnToLogin();
                return;
            }

            childForm.StartPosition = FormStartPosition.CenterScreen;

            childForm.FormClosed += (s, args) =>
            {
                if (!IsDisposed && !UserSessionIsCleared())
                {
                    this.Show();
                    this.Activate();
                }
            };

            childForm.Show();
            this.Hide();
        }

        private bool UserSessionIsCleared()
        {
            return UserSession.UserID <= 0;
        }

        // ADD INCOME / EXPENSE
        private void button1_Click(object sender, EventArgs e)
        {
            OpenDashboardForm(new Form4());
        }

        // DELETE RECORDS
        private void button2_Click(object sender, EventArgs e)
        {
            OpenDashboardForm(new Form5());
        }

        // VIEW TOTAL
        private void button3_Click(object sender, EventArgs e)
        {
            OpenDashboardForm(new Form6());
        }

        // SAVINGS
        private void button6_Click(object sender, EventArgs e)
        {
            OpenDashboardForm(new Form7());
        }

        // SPENDING
        private void button8_Click(object sender, EventArgs e)
        {
            OpenDashboardForm(new Form9());
        }

        // RETURN TO LOGIN
        private void ReturnToLogin()
        {
            UserSession.Clear();

            Form1 loginForm = new Form1();
            loginForm.StartPosition = FormStartPosition.CenterScreen;
            loginForm.Show();

            this.Close();
        }

        // LOGOUT
        private void button7_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                ReturnToLogin();
            }
        }

        // BACK TO LOGIN
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to return to the login page?",
                "Return to Login",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                ReturnToLogin();
            }
        }

        // OTHER DESIGNER EVENTS
        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
        }
    }
}
