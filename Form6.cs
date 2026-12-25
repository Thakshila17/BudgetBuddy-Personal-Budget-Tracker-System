
using System;
using System.Data.SQLite;
using System.Globalization;
using System.Windows.Forms;

namespace Budget_Tracker
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Form6_Load(object sender, EventArgs e)
        {
            // CHECK USER SESSION
            if (UserSession.UserID <= 0)
            {
                MessageBox.Show(
                    "Your login session has expired. Please log in again.",
                    "Session Expired",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                this.Close();
                return;
            }

            // DAILY CATEGORY
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Select");
            comboBox1.Items.Add("Income");
            comboBox1.Items.Add("Expense");
            comboBox1.SelectedIndex = 0;

            // MONTHLY CATEGORY
            comboBox2.Items.Clear();
            comboBox2.Items.Add("Select");
            comboBox2.Items.Add("Income");
            comboBox2.Items.Add("Expense");
            comboBox2.SelectedIndex = 0;

            // LOAD MONTHS
            comboBox3.Items.Clear();

            for (int month = 1; month <= 12; month++)
            {
                comboBox3.Items.Add(
                    CultureInfo.CurrentCulture.DateTimeFormat
                    .GetMonthName(month)
                );
            }

            comboBox3.SelectedIndex = DateTime.Now.Month - 1;

            // LOAD YEARS
            comboBox4.Items.Clear();

            int currentYear = DateTime.Now.Year;

            for (int year = currentYear - 5;
                 year <= currentYear + 1;
                 year++)
            {
                comboBox4.Items.Add(year);
            }

            comboBox4.SelectedItem = currentYear;

            // SET DROPDOWN STYLE
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox3.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox4.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        // DAILY TOTAL
        private void button1_Click(object sender, EventArgs e)
        {
            if (UserSession.UserID <= 0)
            {
                MessageBox.Show("Please log in again.");
                return;
            }

            string selectedDate =
                dateTimePicker1.Value.ToString("yyyy-MM-dd");

            string category =
                comboBox1.SelectedItem?.ToString();

            string tableName = "";

            if (category == "Income")
            {
                tableName = "add_income";
            }
            else if (category == "Expense")
            {
                tableName = "add_expense";
            }
            else
            {
                MessageBox.Show(
                    "Please select a category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                comboBox1.Focus();
                return;
            }

            string query = $@"
                SELECT SUM(Amount)
                FROM {tableName}
                WHERE Date = @selectedDate
                AND UserID = @userID;";

            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    using (SQLiteCommand cmd =
                           new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@selectedDate", selectedDate);

                        cmd.Parameters.AddWithValue(
                            "@userID", UserSession.UserID);

                        object result = cmd.ExecuteScalar();

                        decimal totalAmount =
                            result != DBNull.Value && result != null
                            ? Convert.ToDecimal(result)
                            : 0;

                        textBox1.Text =
                            $"Rs. {totalAmount:N2}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to calculate daily total.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // MONTHLY TOTAL (MONTH + YEAR)
        private void button4_Click(object sender, EventArgs e)
        {
            if (UserSession.UserID <= 0)
            {
                MessageBox.Show("Please log in again.");
                return;
            }

            string selectedMonth =
                comboBox3.SelectedItem?.ToString();

            string category =
                comboBox2.SelectedItem?.ToString();

            // VALIDATE MONTH
            if (string.IsNullOrWhiteSpace(selectedMonth))
            {
                MessageBox.Show("Please select a month.");
                comboBox3.Focus();
                return;
            }

            // VALIDATE YEAR
            if (comboBox4.SelectedItem == null)
            {
                MessageBox.Show("Please select a year.");
                comboBox4.Focus();
                return;
            }

            string tableName = "";

            if (category == "Income")
            {
                tableName = "add_income";
            }
            else if (category == "Expense")
            {
                tableName = "add_expense";
            }
            else
            {
                MessageBox.Show(
                    "Please select a category.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                comboBox2.Focus();
                return;
            }

            // GET SELECTED MONTH NUMBER
            int monthNumber = DateTime.ParseExact(
                selectedMonth,
                "MMMM",
                CultureInfo.CurrentCulture
            ).Month;

            // GET SELECTED YEAR
            int selectedYear =
                Convert.ToInt32(comboBox4.SelectedItem);

            string monthFormatted =
                monthNumber.ToString("D2");

            string yearFormatted =
                selectedYear.ToString();

            // MONTHLY QUERY
            string query = $@"
                SELECT SUM(Amount)
                FROM {tableName}
                WHERE strftime('%m', Date) = @month
                AND strftime('%Y', Date) = @year
                AND UserID = @userID;";

            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    using (SQLiteCommand cmd =
                           new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@month", monthFormatted);

                        cmd.Parameters.AddWithValue(
                            "@year", yearFormatted);

                        cmd.Parameters.AddWithValue(
                            "@userID", UserSession.UserID);

                        object result = cmd.ExecuteScalar();

                        decimal total =
                            result != DBNull.Value && result != null
                            ? Convert.ToDecimal(result)
                            : 0;

                        textBox2.Text =
                            $"Rs. {total:N2}";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to calculate monthly total.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // CLEAR BUTTON
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;

            comboBox3.SelectedIndex =
                DateTime.Now.Month - 1;

            comboBox4.SelectedItem =
                DateTime.Now.Year;

            dateTimePicker1.Value = DateTime.Now;
        }

        // BACK TO USER DASHBOARD
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }
    }
}
