
using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Budget_Tracker
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Form5_Load(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            ConfigureDataGridView(dataGridView1);
            ConfigureDataGridView(dataGridView2);

            LoadIncomeDataByDate(dateTimePicker1.Value.Date);
            LoadExpenseDataByDate(dateTimePicker1.Value.Date);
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
            grid.BackgroundColor = System.Drawing.Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9,
                    System.Drawing.FontStyle.Bold);

            grid.DefaultCellStyle.Font =
                new System.Drawing.Font("Segoe UI", 9);

            grid.DefaultCellStyle.SelectionBackColor =
                System.Drawing.Color.FromArgb(245, 225, 238);

            grid.DefaultCellStyle.SelectionForeColor =
                System.Drawing.Color.Black;

            grid.ColumnHeadersHeight = 38;
            grid.RowTemplate.Height = 32;

            grid.ColumnHeadersDefaultCellStyle.WrapMode =
    DataGridViewTriState.True;
        }

        // DATE CHANGE
        private void dateTimePicker1_ValueChanged_1(
            object sender, EventArgs e)
        {
            if (UserSession.UserID <= 0)
                return;

            DateTime selectedDate = dateTimePicker1.Value.Date;

            LoadIncomeDataByDate(selectedDate);
            LoadExpenseDataByDate(selectedDate);
        }

        // LOAD INCOME
        private void LoadIncomeDataByDate(DateTime selectedDate)
        {
            LoadRecords(
                "add_income",
                "SELECT Id AS RecordID, date AS Date, " +
                "source AS Source, amount AS Amount " +
                "FROM add_income " +
                "WHERE date = @date AND UserID = @userID " +
                "ORDER BY Id DESC;",
                selectedDate,
                dataGridView1
            );

            if (dataGridView1.Columns.Contains("RecordID"))
                dataGridView1.Columns["RecordID"].Visible = false;

            if (dataGridView1.Columns.Contains("Amount"))
                dataGridView1.Columns["Amount"].DefaultCellStyle.Format = "N2";
        }

        // LOAD EXPENSES
        private void LoadExpenseDataByDate(DateTime selectedDate)
        {
            LoadRecords(
                "add_expense",
                "SELECT Id AS RecordID, date AS Date, " +
                "category AS Category, amount AS Amount, " +
                "payment_method AS PaymentMethod " +
                "FROM add_expense " +
                "WHERE date = @date AND UserID = @userID " +
                "ORDER BY Id DESC;",
                selectedDate,
                dataGridView2
            );

            if (dataGridView2.Columns.Contains("RecordID"))
                dataGridView2.Columns["RecordID"].Visible = false;

            if (dataGridView2.Columns.Contains("Amount"))
                dataGridView2.Columns["Amount"].DefaultCellStyle.Format = "N2";
        }

        // COMMON METHOD TO LOAD RECORDS
        private void LoadRecords(
            string tableName,
            string query,
            DateTime selectedDate,
            DataGridView grid)
        {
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
                            "@date",
                            selectedDate.ToString("yyyy-MM-dd"));

                        cmd.Parameters.AddWithValue(
                            "@userID",
                            UserSession.UserID);

                        using (SQLiteDataAdapter adapter =
                               new SQLiteDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);

                            grid.DataSource = dt;
                            if (grid == dataGridView2 &&
    grid.Columns.Contains("PaymentMethod"))
                            {
                                grid.Columns["PaymentMethod"].HeaderText =
                                    "Payment\nMethod";

                                grid.ColumnHeadersHeight = 50;
                            }
                            grid.ClearSelection();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load " + tableName +
                    " records.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // DELETE INCOME
        private void button3_Click(object sender, EventArgs e)
        {
            DeleteSelectedRecord(
                dataGridView1,
                "add_income",
                "income"
            );

            LoadIncomeDataByDate(dateTimePicker1.Value.Date);
        }

        // DELETE EXPENSE
        private void button6_Click(object sender, EventArgs e)
        {
            DeleteSelectedRecord(
                dataGridView2,
                "add_expense",
                "expense"
            );

            LoadExpenseDataByDate(dateTimePicker1.Value.Date);
        }

        // COMMON METHOD TO DELETE RECORDS
        private void DeleteSelectedRecord(
            DataGridView grid,
            string tableName,
            string recordType)
        {
            if (!CheckUserSession())
                return;

            if (grid.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select an " + recordType +
                    " record first.",
                    "No Record Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            object idValue =
                grid.SelectedRows[0].Cells["RecordID"].Value;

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
                "Are you sure you want to delete this " +
                recordType + " record?",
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

                    string query =
                        "DELETE FROM " + tableName +
                        " WHERE Id = @id AND UserID = @userID;";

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
                                recordType.Substring(0, 1).ToUpper() +
                                recordType.Substring(1) +
                                " record deleted successfully.",
                                "Success",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );
                        }
                        else
                        {
                            MessageBox.Show(
                                "Record not found or you do not " +
                                "have permission to delete it.",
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
                    "Unable to delete the " + recordType +
                    " record.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // BACK TO USER DASHBOARD
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        // OTHER DESIGNER EVENT
        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
