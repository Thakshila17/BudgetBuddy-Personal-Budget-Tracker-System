
using System;
using System.Data;
using System.Data.SQLite;
using System.Globalization;
using System.Drawing;
using System.Windows.Forms;

namespace Budget_Tracker
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Form7_Load(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            ConfigureDataGridView();

            LoadSavingsCategories();
            LoadSavings();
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
        private void ConfigureDataGridView()
        {
            dataGridView1.AutoGenerateColumns = true;

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.RowHeadersVisible = false;

            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;

            dataGridView1.EnableHeadersVisualStyles = false;

            dataGridView1.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            dataGridView1.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            dataGridView1.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(245, 225, 238);

            dataGridView1.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.RowTemplate.Height = 32;
        }

        // LOAD SAVINGS CATEGORIES
        private void LoadSavingsCategories()
        {
            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT Name
                        FROM categories
                        WHERE Type = 'Savings'
                        ORDER BY Name;";

                    using (SQLiteDataAdapter adapter =
                           new SQLiteDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        comboBox1.DataSource = dt;
                        comboBox1.DisplayMember = "Name";
                        comboBox1.ValueMember = "Name";
                        comboBox1.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load savings categories.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ADD SAVINGS
        private void button2_Click(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            string category = comboBox1.SelectedValue?.ToString();

            if (string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show(
                    "Please select a savings category.",
                    "Category Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                comboBox1.Focus();
                return;
            }

            string amountText = textBox2.Text
                .Replace("Rs.", "")
                .Replace("Rs", "")
                .Replace(",", "")
                .Trim();

            if (!decimal.TryParse(
                amountText,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal amount) || amount <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid amount greater than zero.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                textBox2.Focus();
                return;
            }

            string date =
                dateTimePicker1.Value.ToString("yyyy-MM-dd");

            string query = @"
                INSERT INTO add_savings
                    (amount, category, date, UserID)
                VALUES
                    (@amount, @category, @date, @userID);";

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
                            "@amount", amount);

                        cmd.Parameters.AddWithValue(
                            "@category", category);

                        cmd.Parameters.AddWithValue(
                            "@date", date);

                        cmd.Parameters.AddWithValue(
                            "@userID", UserSession.UserID);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Savings added successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                ClearInputFields();

                LoadSavings();
                CalculateTotalSavings();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add savings.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // CLEAR INPUT FIELDS
        private void ClearInputFields()
        {
            textBox2.Clear();
            comboBox1.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }

        // CLEAR BUTTON
        private void button5_Click(object sender, EventArgs e)
        {
            ClearInputFields();
        }

        // LOAD SAVINGS BUTTON
        private void button4_Click(object sender, EventArgs e)
        {
            LoadSavings();
        }

        // LOAD USER'S SAVINGS RECORDS
        private void LoadSavings()
        {
            if (UserSession.UserID <= 0)
                return;

            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        SELECT
                            Id AS RecordID,
                            date AS Date,
                            category AS Category,
                            amount AS Amount
                        FROM add_savings
                        WHERE UserID = @userID
                        ORDER BY date DESC, Id DESC;";

                    using (SQLiteCommand cmd =
                           new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@userID", UserSession.UserID);

                        using (SQLiteDataAdapter adapter =
                               new SQLiteDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            dataGridView1.DataSource = dt;

                            if (dataGridView1.Columns.Contains("RecordID"))
                            {
                                dataGridView1.Columns["RecordID"].Visible =
                                    false;
                            }

                            if (dataGridView1.Columns.Contains("Amount"))
                            {
                                dataGridView1.Columns["Amount"]
                                    .DefaultCellStyle.Format = "N2";
                            }

                            dataGridView1.ClearSelection();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load savings records.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // DELETE SAVINGS
        private void button3_Click_1(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a savings record to delete.",
                    "No Record Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            object idValue =
                dataGridView1.SelectedRows[0].Cells["RecordID"].Value;

            if (idValue == null || idValue == DBNull.Value)
            {
                MessageBox.Show(
                    "Unable to identify the selected record.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int selectedId = Convert.ToInt32(idValue);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this savings entry?",
                "Confirm Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        DELETE FROM add_savings
                        WHERE Id = @id
                        AND UserID = @userID;";

                    using (SQLiteCommand cmd =
                           new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@id", selectedId);

                        cmd.Parameters.AddWithValue(
                            "@userID", UserSession.UserID);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show(
                                "Savings entry deleted successfully!",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            LoadSavings();
                            CalculateTotalSavings();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Record not found or you do not have permission to delete it.",
                                "Delete Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete savings record.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // GET TOTAL FOR A CATEGORY
        private decimal GetCategoryTotal(
            SQLiteConnection conn,
            string category)
        {
            string query = @"
                SELECT COALESCE(SUM(amount), 0)
                FROM add_savings
                WHERE category = @category
                AND UserID = @userID;";

            using (SQLiteCommand cmd =
                   new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue(
                    "@category", category);

                cmd.Parameters.AddWithValue(
                    "@userID", UserSession.UserID);

                object result = cmd.ExecuteScalar();

                return Convert.ToDecimal(result);
            }
        }

        // CALCULATE TOTAL SAVINGS
        private void CalculateTotalSavings()
        {
            if (UserSession.UserID <= 0)
                return;

            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    decimal totalBank =
                        GetCategoryTotal(conn, "Bank");

                    decimal totalEmergency =
                        GetCategoryTotal(conn, "Emergency");

                    decimal totalDeposit =
                        GetCategoryTotal(conn, "Deposit");

                    decimal totalTravel =
                        GetCategoryTotal(conn, "Travel");

                    decimal totalOther =
                        GetCategoryTotal(conn, "Other");

                    textBox1.Text = $"Rs. {totalBank:N2}";
                    textBox3.Text = $"Rs. {totalEmergency:N2}";
                    textBox4.Text = $"Rs. {totalDeposit:N2}";
                    textBox5.Text = $"Rs. {totalTravel:N2}";
                    textBox6.Text = $"Rs. {totalOther:N2}";

                    decimal totalSavings =
                        totalBank +
                        totalEmergency +
                        totalDeposit +
                        totalTravel +
                        totalOther;

                    textBox7.Text = $"Rs. {totalSavings:N2}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to calculate savings totals.\n" + ex.Message,
                    "Calculation Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // TOTAL SAVINGS BUTTON
        private void button1_Click(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            CalculateTotalSavings();
        }

        // BACK TO USER DASHBOARD
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        // DATAGRIDVIEW EVENT
        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            // No additional action required.
        }
    }
}
