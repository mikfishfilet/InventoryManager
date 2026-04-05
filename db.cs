using System.Data.SQLite;

namespace InventoryManagerDB
{
    internal static class db
    {
        private const string ConnectionString = "Data Source=inventory.db";

        public static void Initialize()
        {
            // Create database and table if not exists
            using var conn = new SQLiteConnection(ConnectionString);
            conn.Open();

            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    Quantity INTEGER NOT NULL CHECK(Quantity >= 0),
                    Price REAL NOT NULL CHECK(Price >= 0)
                );
            ";

            using var cmd = new SQLiteCommand(createTableQuery, conn);
            cmd.ExecuteNonQuery();
        }
    }
}