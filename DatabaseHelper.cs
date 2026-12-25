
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

        public static string ConnectionString
        {
            get
            {
                Directory.CreateDirectory(appDataFolder);

                // Copy the original database on the first launch only.
                if (!File.Exists(databasePath))
                {
                    string sourcePath = Path.Combine(
                        AppDomain.CurrentDomain.BaseDirectory,
                        "Budget_db.db"
                    );

                    if (!File.Exists(sourcePath))
                    {
                        throw new FileNotFoundException(
                            "The original Budget_db.db file was not found.",
                            sourcePath
                        );
                    }

                    File.Copy(sourcePath, databasePath);
                }

                return $"Data Source={databasePath};Version=3;";
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }
    }
}
