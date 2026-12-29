using Budget_Tracker;
using System.Data.SQLite;

internal static class Form7Helpers
{

    // This can go anywhere in the class, usually below all your event handlers
    private static decimal GetTotalUntilTodaySQLite(string add_expense)
    {
        decimal total = 0;
        using (SQLiteConnection conn = DatabaseHelper.GetConnection())
        {
            conn.Open();
            string query = $"SELECT SUM(Amount) FROM add_expense WHERE date(Date) <= date('now')";

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                object result = cmd.ExecuteScalar();
                if (result != DBNull.Value && result != null)
                {
                    total = Convert.ToDecimal(result);
                }
            }
        }

        return total;
    }
}