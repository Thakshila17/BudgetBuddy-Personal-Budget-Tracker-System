
using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace Budget_Tracker
{
    public partial class Form8 : Form
    {
        private string statusColumn = null;

        public Form8()
        {
            InitializeComponent();
        }

        // =========================================
        // FORM LOAD
        // =========================================

        private void Form8_Load(object sender, EventArgs e)
        {
            ApplyDesign();

            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new string[]
            {
                "Income",
                "Expense",
                "Savings"
            });

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            LoadUserStatusColumn();
            LoadUserManagement();

            if (comboBox1.Items.Count > 0)
                comboBox1.SelectedIndex = 0;
        }

        // =========================================
        // DESIGN
        // =========================================

        private void ApplyDesign()
        {
            Color cream = Color.FromArgb(255, 224, 192);
            Color brown = Color.FromArgb(128, 64, 64);
            Color lightBrown = Color.FromArgb(190, 145, 145);
            Color green = Color.FromArgb(55, 145, 85);
            Color red = Color.FromArgb(190, 75, 65);

            panel2.BackColor = cream;
            panel3.BackColor = brown;

            tabControl1.BackColor = cream;
            tabPage1.BackColor = cream;
            tabPage3.BackColor = cream;

            label1.ForeColor = brown;
            label6.ForeColor = brown;

            StyleSummaryLabel(label2, cream, brown);
            StyleSummaryLabel(label3, cream, green);
            StyleSummaryLabel(label4, cream, red);

            StyleButton(button1, lightBrown, Color.White);
            StyleButton(button3, brown, Color.White);
            StyleButton(button6, cream, brown);
            StyleButton(button7, brown, Color.White);

            StyleGrid(dataGridView1);
            StyleGrid(dataGridView4);

            comboBox1.Font = new Font("Calibri", 11F);
            textBox4.Font = new Font("Calibri", 11F);
        }

        private void StyleSummaryLabel(
            Label lbl,
            Color background,
            Color foreground)
        {
            lbl.BackColor = background;
            lbl.ForeColor = foreground;
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.Font = new Font("Calibri", 12F, FontStyle.Bold);
            lbl.BorderStyle = BorderStyle.FixedSingle;
        }

        private void StyleButton(
            Button btn,
            Color background,
            Color foreground)
        {
            btn.BackColor = background;
            btn.ForeColor = foreground;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Cursor = Cursors.Hand;
            btn.Font = new Font("Calibri", 11F, FontStyle.Bold);
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.EnableHeadersVisualStyles = false;

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(128, 64, 64);

            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Calibri", 11F, FontStyle.Bold);

            grid.DefaultCellStyle.Font = new Font("Calibri", 10F);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(255, 224, 192);

            grid.DefaultCellStyle.SelectionForeColor = Color.Black;

            grid.RowTemplate.Height = 35;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
        }

        // =========================================
        // DATABASE HELPERS
        // =========================================

        private bool ColumnExists(
            SQLiteConnection conn,
            string tableName,
            string columnName)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(
                $"PRAGMA table_info(\"{tableName}\")", conn))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string currentColumn =
                        Convert.ToString(reader["name"]);

                    if (string.Equals(
                        currentColumn,
                        columnName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private string FindStatusColumn(SQLiteConnection conn)
        {
            string[] possibleColumns =
            {
                "status",
                "account_status",
                "is_active",
                "active"
            };

            foreach (string column in possibleColumns)
            {
                if (ColumnExists(conn, "userlogin", column))
                    return column;
            }

            return null;
        }

        // =========================================
        // USER MANAGEMENT
        // =========================================

        private void LoadUserStatusColumn()
        {
            try
            {
                using (SQLiteConnection conn =
                    DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    statusColumn = FindStatusColumn(conn);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to check user account status.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void LoadUserManagement()
        {
            try
            {
                DataTable dt = new DataTable();

                using (SQLiteConnection conn =
                    DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    statusColumn = FindStatusColumn(conn);

                    string query;

                    if (statusColumn != null)
                    {
                        // The column name comes from the database schema.
                        string safeColumn =
                            statusColumn.Replace("\"", "\"\"");

                        query = $@"
                            SELECT
                                id,
                                username,
                                ""{safeColumn}"" AS AccountStatus
                            FROM userlogin
                            WHERE user_type = 'user'
                            ORDER BY id DESC";
                    }
                    else
                    {
                        query = @"
                            SELECT
                                id,
                                username
                            FROM userlogin
                            WHERE user_type = 'user'
                            ORDER BY id DESC";
                    }

                    using (SQLiteDataAdapter adapter =
                        new SQLiteDataAdapter(query, conn))
                    {
                        adapter.Fill(dt);
                    }
                }

                dataGridView1.DataSource = dt;

                if (dataGridView1.Columns.Contains("id"))
                    dataGridView1.Columns["id"].Visible = false;

                if (dataGridView1.Columns.Contains("username"))
                    dataGridView1.Columns["username"].HeaderText =
                        "Username";

                if (dataGridView1.Columns.Contains("AccountStatus"))
                    dataGridView1.Columns["AccountStatus"].HeaderText =
                        "Account Status";

                UpdateUserCounts(dt);

                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load users.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void UpdateUserCounts(DataTable dt)
        {
            int totalUsers = dt.Rows.Count;
            int activeUsers = 0;
            int inactiveUsers = 0;

            if (dt.Columns.Contains("AccountStatus"))
            {
                foreach (DataRow row in dt.Rows)
                {
                    string status = Convert.ToString(
                        row["AccountStatus"]).Trim().ToLowerInvariant();

                    if (status == "active" ||
                        status == "1" ||
                        status == "true" ||
                        status == "yes")
                    {
                        activeUsers++;
                    }
                    else if (status == "inactive" ||
                             status == "0" ||
                             status == "false" ||
                             status == "no")
                    {
                        inactiveUsers++;
                    }
                }

                label2.Text = "TOTAL USERS\n" + totalUsers;
                label3.Text = "ACTIVE USERS\n" + activeUsers;
                label4.Text = "INACTIVE USERS\n" + inactiveUsers;
            }
            else
            {
                label2.Text = "TOTAL USERS\n" + totalUsers;
                label3.Text = "ACTIVE USERS\nNot tracked";
                label4.Text = "INACTIVE USERS\nNot tracked";
            }
        }

        // VIEW SELECTED USER
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show(
                    "Please select a user first.",
                    "User Management",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                int userId = Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells["id"].Value);

                string username = Convert.ToString(
                    dataGridView1.CurrentRow.Cells["username"].Value);

                string status = "Not tracked";
                string email = "Not available";

                using (SQLiteConnection conn =
                    DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    if (statusColumn != null)
                    {
                        string safeColumn =
                            statusColumn.Replace("\"", "\"\"");

                        string query = $@"
                            SELECT ""{safeColumn}""
                            FROM userlogin
                            WHERE id = @id
                            AND user_type = 'user'";

                        using (SQLiteCommand cmd =
                            new SQLiteCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", userId);

                            object result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                                status = Convert.ToString(result);
                        }
                    }

                    if (ColumnExists(conn, "userlogin", "email"))
                    {
                        string emailQuery = @"
                            SELECT email
                            FROM userlogin
                            WHERE id = @id
                            AND user_type = 'user'";

                        using (SQLiteCommand cmd =
                            new SQLiteCommand(emailQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@id", userId);

                            object result = cmd.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                                email = Convert.ToString(result);
                        }
                    }
                }

                MessageBox.Show(
                    "USER DETAILS\n\n" +
                    "User ID: " + userId + "\n" +
                    "Username: " + username + "\n" +
                    "Email: " + email + "\n" +
                    "Account Status: " + status,
                    "User Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to view user details.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // DELETE SELECTED USER
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
                dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a user to delete.");
                return;
            }

            int userId = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["id"].Value);

            string username = Convert.ToString(
                dataGridView1.CurrentRow.Cells["username"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the account for '" +
                username + "'?\n\n" +
                "This will also delete this user's income, expense " +
                "and savings records.",
                "Confirm User Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection conn =
                    DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    using (SQLiteTransaction transaction =
                        conn.BeginTransaction())
                    {
                        // Delete the user's financial records first.
                        DeleteUserRecords(
                            conn, transaction, "add_income", userId);

                        DeleteUserRecords(
                            conn, transaction, "add_expense", userId);

                        DeleteUserRecords(
                            conn, transaction, "add_savings", userId);

                        string query = @"
                            DELETE FROM userlogin
                            WHERE id = @id
                            AND user_type = 'user'";

                        using (SQLiteCommand cmd =
                            new SQLiteCommand(query, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@id", userId);

                            int affectedRows = cmd.ExecuteNonQuery();

                            if (affectedRows == 0)
                            {
                                transaction.Rollback();

                                MessageBox.Show(
                                    "The selected user was not found.");

                                return;
                            }
                        }

                        transaction.Commit();
                    }
                }

                MessageBox.Show(
                    "User account and associated records deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadUserManagement();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete user.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DeleteUserRecords(
            SQLiteConnection conn,
            SQLiteTransaction transaction,
            string tableName,
            int userId)
        {
            // Only run this query if the table has a UserID column.
            if (!ColumnExists(conn, tableName, "UserID"))
                return;

            string query =
                $"DELETE FROM \"{tableName}\" WHERE UserID = @userId";

            using (SQLiteCommand cmd =
                new SQLiteCommand(query, conn, transaction))
            {
                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.ExecuteNonQuery();
            }
        }

        // =========================================
        // CATEGORY MANAGEMENT
        // =========================================

        private void LoadCategories()
        {
            if (comboBox1.SelectedItem == null)
                return;

            LoadCategoriesByType(comboBox1.SelectedItem.ToString());
        }

        private void LoadCategoriesByType(string categoryType)
        {
            try
            {
                DataTable dt = new DataTable();

                using (SQLiteConnection conn =
                    DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    // rowid works even if the table does not have
                    // a separately named ID column.
                    string query = @"
                        SELECT
                            rowid AS CategoryID,
                            Name,
                            Type
                        FROM categories
                        WHERE Type = @type
                        ORDER BY Name COLLATE NOCASE";

                    using (SQLiteDataAdapter adapter =
                        new SQLiteDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue(
                            "@type", categoryType);

                        adapter.Fill(dt);
                    }
                }

                dataGridView4.DataSource = dt;

                if (dataGridView4.Columns.Contains("CategoryID"))
                {
                    dataGridView4.Columns["CategoryID"].Visible = false;
                }

                if (dataGridView4.Columns.Contains("Name"))
                {
                    dataGridView4.Columns["Name"].HeaderText =
                        "Category Name";
                }

                if (dataGridView4.Columns.Contains("Type"))
                {
                    dataGridView4.Columns["Type"].HeaderText =
                        "Category Type";
                }

                dataGridView4.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load categories.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CATEGORY TYPE SELECTION
        private void comboBox1_SelectedIndexChanged(
            object sender,
            EventArgs e)
        {
            LoadCategories();
        }

        // ADD CATEGORY
        private void button6_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a category type.");
                return;
            }

            string categoryName = textBox4.Text.Trim();
            string categoryType = comboBox1.SelectedItem.ToString();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                MessageBox.Show("Please enter a category name.");
                textBox4.Focus();
                return;
            }

            if (categoryName.Length > 50)
            {
                MessageBox.Show(
                    "Category name cannot exceed 50 characters.");
                textBox4.Focus();
                return;
            }

            try
            {
                using (SQLiteConnection conn =
                    DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM categories
                        WHERE Type = @type
                        AND LOWER(Name) = LOWER(@name)";

                    using (SQLiteCommand checkCmd =
                        new SQLiteCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue(
                            "@type", categoryType);

                        checkCmd.Parameters.AddWithValue(
                            "@name", categoryName);

                        int count = Convert.ToInt32(
                            checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show(
                                "This category already exists.",
                                "Duplicate Category",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }

                    string insertQuery = @"
                        INSERT INTO categories (Type, Name)
                        VALUES (@type, @name)";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue(
                            "@type", categoryType);

                        cmd.Parameters.AddWithValue(
                            "@name", categoryName);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Category added successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                textBox4.Clear();
                LoadCategories();
                textBox4.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to add category.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // CHECK WHETHER A CATEGORY IS ALREADY USED
        private bool IsCategoryInUse(
            SQLiteConnection conn,
            string categoryType,
            string categoryName)
        {
            string tableName;
            string columnName;

            switch (categoryType)
            {
                case "Income":
                    tableName = "add_income";
                    columnName = "source";
                    break;

                case "Expense":
                    tableName = "add_expense";
                    columnName = "category";
                    break;

                case "Savings":
                    tableName = "add_savings";
                    columnName = "category";
                    break;

                default:
                    return false;
            }

            if (!ColumnExists(conn, tableName, columnName))
                return false;

            string query =
                $"SELECT COUNT(*) FROM \"{tableName}\" " +
                $"WHERE LOWER(\"{columnName}\") = LOWER(@name)";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@name", categoryName);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // DELETE CATEGORY
        private void button7_Click(object sender, EventArgs e)
        {
            if (dataGridView4.CurrentRow == null ||
                dataGridView4.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Please select a category to delete.");
                return;
            }

            if (!dataGridView4.Columns.Contains("CategoryID") ||
                !dataGridView4.Columns.Contains("Name"))
            {
                MessageBox.Show("Category information was not found.");
                return;
            }

            int categoryId = Convert.ToInt32(
                dataGridView4.CurrentRow.Cells["CategoryID"].Value);

            string categoryName = Convert.ToString(
                dataGridView4.CurrentRow.Cells["Name"].Value);

            string categoryType = comboBox1.SelectedItem?.ToString();

            if (string.IsNullOrWhiteSpace(categoryType))
            {
                MessageBox.Show("Please select a category type.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete the category '" +
                categoryName + "'?",
                "Confirm Category Deletion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SQLiteConnection conn =
                    DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    if (IsCategoryInUse(
                        conn, categoryType, categoryName))
                    {
                        MessageBox.Show(
                            "This category is already used in existing " +
                            "financial records and cannot be deleted.",
                            "Category In Use",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    string query = @"
                        DELETE FROM categories
                        WHERE rowid = @id
                        AND Type = @type";

                    using (SQLiteCommand cmd =
                        new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", categoryId);
                        cmd.Parameters.AddWithValue("@type", categoryType);

                        int affectedRows = cmd.ExecuteNonQuery();

                        if (affectedRows == 0)
                        {
                            MessageBox.Show(
                                "The selected category was not found.");
                            return;
                        }
                    }
                }

                MessageBox.Show(
                    "Category deleted successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadCategories();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to delete category.\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================
        // NAVIGATION
        // =========================================

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        // =========================================
        // DESIGNER EVENTS
        // Keep these if they are connected in the Designer.
        // =========================================

        private void dataGridView1_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        private void dataGridView1_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
        }

        private void dataGridView4_CellContentClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label15_Click(object sender, EventArgs e)
        {
        }

        private void label6_Click(object sender, EventArgs e)
        {
        }

        private void label13_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }
    }
}
