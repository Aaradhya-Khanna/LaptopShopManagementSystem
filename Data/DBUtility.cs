using System.Data.SQLite;
using System.IO;

namespace LaptopShopManagement.Data
{
    public static class DBUtility
    {
        private static string dbFile = "laptopshop.db";
        private static string connectionString =
            "Data Source=laptopshop.db;Version=3;";

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(connectionString);
        }

        public static void InitializeDatabase()
        {
            if (!File.Exists(dbFile))
            {
                SQLiteConnection.CreateFile(dbFile);
            }

            using var con = GetConnection();
            con.Open();

            string tableQuery = @"
                CREATE TABLE IF NOT EXISTS Laptops (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Brand TEXT NOT NULL,
                    Model TEXT NOT NULL,
                    Price REAL NOT NULL,
                    Stock INTEGER NOT NULL
                );";

            using var cmd = new SQLiteCommand(tableQuery, con);
            cmd.ExecuteNonQuery();
        }
    }
}
