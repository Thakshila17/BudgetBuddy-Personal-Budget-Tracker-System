
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace Budget_Tracker
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        // FORM LOAD
        private void Form4_Load(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            ConfigureGrid(dataGridView1);
            ConfigureGrid(dataGridView2);

            LoadPaymentMethods();
            LoadCategories();

            LoadUserIncome();
            LoadUserExpenses();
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
        private void ConfigureGrid(DataGridView grid)
        {
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 9, FontStyle.Bold);

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 9);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(245, 225, 238);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            grid.ColumnHeadersHeight = 38;
            grid.RowTemplate.Height = 32;
        }

        // CHECK AND FORMAT AMOUNT COLUMN
        private void FormatAmountColumn(DataGridView grid)
        {
            if (grid.Columns.Contains("Amount"))
            {
                grid.Columns["Amount"].DefaultCellStyle.Format = "N2";
                grid.Columns["Amount"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
            }
        }

        // LOAD PAYMENT METHODS
        private void LoadPaymentMethods()
        {
            comboBox3.Items.Clear();

            comboBox3.Items.Add("Cash");
            comboBox3.Items.Add("Credit Card");
            comboBox3.Items.Add("Bank Transfer");

            comboBox3.DropDownStyle =
                ComboBoxStyle.DropDownList;

            comboBox3.SelectedIndex = -1;
        }

        // LOAD INCOME AND EXPENSE CATEGORIES
        private void LoadCategories()
        {
            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // INCOME CATEGORIES
                    string incomeQuery = @"
                        SELECT Name
                        FROM categories
                        WHERE Type = 'Income'
                        ORDER BY Name;";

                    using (SQLiteDataAdapter adapter =
                           new SQLiteDataAdapter(incomeQuery, conn))
                    {
                        DataTable dtIncome = new DataTable();
                        adapter.Fill(dtIncome);

                        comboBox1.DataSource = dtIncome;
                        comboBox1.DisplayMember = "Name";
                        comboBox1.ValueMember = "Name";

                        comboBox1.DropDownStyle =
                            ComboBoxStyle.DropDownList;

                        comboBox1.SelectedIndex = -1;
                    }

                    // EXPENSE CATEGORIES
                    string expenseQuery = @"
                        SELECT Name
                        FROM categories
                        WHERE Type = 'Expense'
                        ORDER BY Name;";

                    using (SQLiteDataAdapter adapter =
                           new SQLiteDataAdapter(expenseQuery, conn))
                    {
                        DataTable dtExpense = new DataTable();
                        adapter.Fill(dtExpense);

                        comboBox2.DataSource = dtExpense;
                        comboBox2.DisplayMember = "Name";
                        comboBox2.ValueMember = "Name";

                        comboBox2.DropDownStyle =
                            ComboBoxStyle.DropDownList;

                        comboBox2.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load categories.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // LOAD USER'S INCOME
        private void LoadUserIncome()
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
                        SELECT Date AS ' Date',
Source AS 'Source', 
Amount AS 'Amount'
                        FROM add_income
                        WHERE UserID = @userID
                        ORDER BY Date DESC, Id DESC;";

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

                            FormatAmountColumn(dataGridView1);
                            dataGridView1.ClearSelection();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your income records.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // LOAD USER'S EXPENSES
        private void LoadUserExpenses()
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
                            Date AS 'Date',
                            Category AS 'Category',
                            Amount AS 'Amount',
                            Payment_Method AS 'Payment Method'
                        FROM add_expense
                        WHERE UserID = @userID
                        ORDER BY Date DESC, Id DESC;";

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

                            dataGridView2.DataSource = dt;

                            FormatAmountColumn(dataGridView2);
                            dataGridView2.ClearSelection();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load your expense records.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // VALIDATE AMOUNT
        private bool TryGetAmount(
            string amountText,
            out decimal amount)
        {
            amountText = amountText
                .Replace("Rs.", "")
                .Replace("Rs", "")
                .Trim();

            bool valid = decimal.TryParse(
                amountText,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount
            );

            if (!valid || amount <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid amount greater than zero.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            return true;
        }

        // SAVE INCOME
        private void button1_Click(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            string source = comboBox1.SelectedValue?.ToString();

            if (string.IsNullOrWhiteSpace(source))
            {
                MessageBox.Show(
                    "Please select an income source.",
                    "Category Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                comboBox1.Focus();
                return;
            }

            if (!TryGetAmount(textBox1.Text, out decimal amount))
            {
                textBox1.Focus();
                return;
            }

            string selectedDate =
                dateTimePicker1.Value.ToString("yyyy-MM-dd");

            button1.Enabled = false;

            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO add_income
                            (Date, Source, Amount, UserID)
                        VALUES
                            (@date, @source, @amount, @userID);";

                    using (SQLiteCommand cmd =
                           new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@date", selectedDate);

                        cmd.Parameters.AddWithValue(
                            "@source", source);

                        cmd.Parameters.AddWithValue(
                            "@amount", (double)amount);

                        cmd.Parameters.AddWithValue(
                            "@userID", UserSession.UserID);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Income saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                textBox1.Clear();
                comboBox1.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Today;

                LoadUserIncome();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save income.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                button1.Enabled = true;
            }
        }

        // SAVE EXPENSE
        private void button2_Click(object sender, EventArgs e)
        {
            if (!CheckUserSession())
                return;

            string category = comboBox2.SelectedValue?.ToString();

            if (string.IsNullOrWhiteSpace(category))
            {
                MessageBox.Show(
                    "Please select an expense category.",
                    "Category Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                comboBox2.Focus();
                return;
            }

            if (!TryGetAmount(textBox2.Text, out decimal amount))
            {
                textBox2.Focus();
                return;
            }

            string paymentMethod =
                comboBox3.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(paymentMethod))
            {
                MessageBox.Show(
                    "Please select a payment method.",
                    "Payment Method Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                comboBox3.Focus();
                return;
            }

            string selectedDate =
                dateTimePicker1.Value.ToString("yyyy-MM-dd");

            button2.Enabled = false;

            try
            {
                using (SQLiteConnection conn =
                       DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string query = @"
                        INSERT INTO add_expense
                            (Date, Category, Amount, Payment_Method, UserID)
                        VALUES
                            (@date, @category, @amount, @paymentMethod, @userID);";

                    using (SQLiteCommand cmd =
                           new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@date", selectedDate);

                        cmd.Parameters.AddWithValue(
                            "@category", category);

                        cmd.Parameters.AddWithValue(
                            "@amount", (double)amount);

                        cmd.Parameters.AddWithValue(
                            "@paymentMethod", paymentMethod);

                        cmd.Parameters.AddWithValue(
                            "@userID", UserSession.UserID);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Expense saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                textBox2.Clear();
                comboBox2.SelectedIndex = -1;
                comboBox3.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Today;

                LoadUserExpenses();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to save expense.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                button2.Enabled = true;
            }
        }

        // NAVIGATION - FORM 5
        private void button3_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        // NAVIGATION - FORM 6
        private void button4_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        // NAVIGATION - FORM 5
        private void button6_Click_1(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            this.Hide();
        }

        // NAVIGATION - FORM 6
        private void button7_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }

        // BACK TO DASHBOARD
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        // OTHER DESIGNER EVENTS
        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView2_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }
    }
}
