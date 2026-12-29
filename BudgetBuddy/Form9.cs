
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Budget_Tracker
{
    public partial class Form9 : Form
    {
        public Form9()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Form9_Load(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            ConfigureDataGridView(dataGridView1);
            ConfigureDataGridView(dataGridView2);

            LoadMonths();
            LoadYears();
        }

        // CHECK USER SESSION
        private bool CheckUserSession()
        {
            if (UserSession.UserID > 0)
                return true;

            MessageBox.Show(
                "Your login session has expired. Please log in again.",
                "Session Expired",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );

            this.Close();
            return false;
        }

        // CONFIGURE DATAGRIDVIEW
        private void ConfigureDataGridView(DataGridView grid)
        {
            grid.AutoGenerateColumns = true;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;

            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            // Normal cell text
            grid.DefaultCellStyle.ForeColor = Color.Black;

            // Selected cell text
            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            // Selected row background
            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(245, 225, 238);

            // Normal row background
            grid.DefaultCellStyle.BackColor = Color.White;

            grid.ColumnHeadersHeight = 38;
            grid.RowTemplate.Height = 32;
        }

        // LOAD MONTHS
        private void LoadMonths()
        {
            comboBox1.Items.Clear();

            for (int month = 1; month <= 12; month++)
            {
                comboBox1.Items.Add(
                    CultureInfo.CurrentCulture
                        .DateTimeFormat.GetMonthName(month));
            }

            comboBox1.DropDownStyle =
                ComboBoxStyle.DropDownList;

            // Default to current month
            comboBox1.SelectedIndex = DateTime.Now.Month - 1;
        }

        // LOAD YEARS
        private void LoadYears()
        {
            comboBox2.Items.Clear();

            int currentYear = DateTime.Now.Year;

            for (int year = currentYear; year >= currentYear - 5; year--)
            {
                comboBox2.Items.Add(year.ToString());
            }

            comboBox2.DropDownStyle =
                ComboBoxStyle.DropDownList;

            comboBox2.SelectedItem = currentYear.ToString();
        }

        // FORMAT AMOUNT COLUMN
        private void FormatAmountColumn(DataGridView grid)
        {
            if (grid.Columns.Contains("TotalAmount"))
            {
                grid.Columns["TotalAmount"].HeaderText = "Total Amount";

                grid.Columns["TotalAmount"].DefaultCellStyle.Format =
                    "N2";

                grid.Columns["TotalAmount"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
        }

        // MONTHLY SPENDING
        private void button1_Click_1(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show(
                    "Please select a month.",
                    "Month Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                comboBox1.Focus();
                return;
            }

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a year.",
                    "Year Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                comboBox2.Focus();
                return;
            }

            string selectedMonth =
                (comboBox1.SelectedIndex + 1).ToString("D2");

            string selectedYear =
                comboBox2.SelectedItem.ToString();

            string query = @"
                SELECT
                    Category AS 'Category',
                    SUM(Amount) AS TotalAmount
                FROM add_expense
                WHERE strftime('%Y', Date) = @year
                AND strftime('%m', Date) = @month
                AND UserID = @userID
                GROUP BY Category
                ORDER BY TotalAmount DESC;";

            LoadSpendingData(
                query,
                selectedYear,
                selectedMonth,
                dataGridView1
            );
        }

        // YEARLY SPENDING
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            if (comboBox2.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a year.",
                    "Year Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                comboBox2.Focus();
                return;
            }

            string selectedYear =
                comboBox2.SelectedItem.ToString();

            string query = @"
                SELECT
                    Category AS 'Category',
                    SUM(Amount) AS TotalAmount
                FROM add_expense
                WHERE strftime('%Y', Date) = @year
                AND UserID = @userID
                GROUP BY Category
                ORDER BY TotalAmount DESC;";

            LoadSpendingData(
                query,
                selectedYear,
                null,
                dataGridView2
            );
        }

        // COMMON METHOD TO LOAD SPENDING DATA
        private void LoadSpendingData(
            string query,
            string year,
            string month,
            DataGridView grid)
        {
            if (!CheckUserSession())
                return;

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
                            "@year", year);

                        cmd.Parameters.AddWithValue(
                            "@userID", UserSession.UserID);

                        if (!string.IsNullOrWhiteSpace(month))
                        {
                            cmd.Parameters.AddWithValue(
                                "@month", month);
                        }

                        using (SQLiteDataAdapter adapter =
                               new SQLiteDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            // Calculate total spending
                            decimal total = 0;

                            foreach (DataRow row in dt.Rows)
                            {
                                total += Convert.ToDecimal(
                                    row["TotalAmount"]);
                            }

                            // Display results
                            grid.DataSource = dt;

                            FormatAmountColumn(grid);

                            grid.ClearSelection();

                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show(
                                    "No expense records were found for the selected period.",
                                    "No Records Found",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Total Spending: Rs. " + total.ToString("N2"),
                                    "Spending Summary",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load spending records.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // MONTHLY GRID EVENT
        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // No additional action required.
        }

        // YEARLY GRID EVENT
        private void dataGridView2_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // No additional action required.
        }

        // BACK TO DASHBOARD
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }
    }
}
