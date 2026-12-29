
using System;
using System.IO;
using System.Data.SQLite;

namespace Budget_Tracker
{
    public static class DatabaseHelper
    {
        private static readonly string appDataFolder =
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "BudgetTracker"
            );

        private static readonly string databasePath =
            Path.Combine(appDataFolder, "Budget_db.db");

        private static readonly object initializationLock = new object();

        private static bool databaseInitialized = false;

        public static string ConnectionString
        {
            get
            {
                EnsureDatabase();
                return BuildConnectionString();
            }
        }

        private static string BuildConnectionString()
        {
            Directory.CreateDirectory(appDataFolder);

            return $"Data Source={databasePath};Version=3;";
        }

        public static SQLiteConnection GetConnection()
        {
            EnsureDatabase();

            return new SQLiteConnection(BuildConnectionString());
        }

        public static void EnsureDatabase()
        {
            lock (initializationLock)
            {
                if (databaseInitialized)
                    return;

                Directory.CreateDirectory(appDataFolder);

                using (SQLiteConnection connection =
                       new SQLiteConnection(BuildConnectionString()))
                {
                    connection.Open();

                    // Create all required tables.

                    string[] createTableQueries =
                    {
                        // Expense table
                        @"CREATE TABLE IF NOT EXISTS add_expense (
                            Id INTEGER NOT NULL PRIMARY KEY,
                            date TEXT,
                            category TEXT,
                            amount REAL,
                            payment_method TEXT,
                            UserID INTEGER
                        );",

                        // Income table
                        @"CREATE TABLE IF NOT EXISTS add_income (
                            Id INTEGER NOT NULL PRIMARY KEY,
                            date TEXT,
                            source TEXT,
                            amount REAL,
                            UserID INTEGER
                        );",

                        // Savings table
                        @"CREATE TABLE IF NOT EXISTS add_savings (
                            Id INTEGER NOT NULL PRIMARY KEY,
                            date TEXT,
                            category TEXT,
                            amount REAL,
                            UserID INTEGER
                        );",

                        // Admin login table
                        @"CREATE TABLE IF NOT EXISTS adminlogin (
                            adminame TEXT,
                            password TEXT
                        );",

                        // Categories table
                        @"CREATE TABLE IF NOT EXISTS categories (
                            Id INTEGER NOT NULL PRIMARY KEY,
                            type TEXT,
                            name TEXT
                        );",

                        // User login table
                        @"CREATE TABLE IF NOT EXISTS userlogin (
                            Id INTEGER NOT NULL PRIMARY KEY,
                            username TEXT,
                            password TEXT,
                            user_type TEXT DEFAULT 'user',
                            email TEXT,
                            status TEXT DEFAULT 'Active'
                        );"
                    };

                    foreach (string query in createTableQueries)
                    {
                        using (SQLiteCommand command =
                               new SQLiteCommand(query, connection))
                        {
                            command.ExecuteNonQuery();
                        }
                    }

                    // Add UserID to older expense databases
                    // if the column does not already exist.

                    EnsureColumn(
                        connection,
                        "add_expense",
                        "UserID",
                        "INTEGER"
                    );
                }

                databaseInitialized = true;
            }
        }

        private static void EnsureColumn(
            SQLiteConnection connection,
            string tableName,
            string columnName,
            string columnType)
        {
            bool columnExists = false;

            using (SQLiteCommand command = new SQLiteCommand(
                $"PRAGMA table_info(\"{tableName}\");",
                connection))
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    string existingColumn =
                        Convert.ToString(reader["name"]);

                    if (string.Equals(
                        existingColumn,
                        columnName,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        columnExists = true;
                        break;
                    }
                }
            }

            if (!columnExists)
            {
                string alterQuery =
                    $"ALTER TABLE \"{tableName}\" " +
                    $"ADD COLUMN \"{columnName}\" {columnType};";

                using (SQLiteCommand command =
                       new SQLiteCommand(alterQuery, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
