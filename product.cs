using System;
using System.Data;
using System.Data.SQLite;

namespace InventoryManagerDB
{
    internal class Product
    {
        private static string connectionString = "Data Source=Inventory.db";

        // Ensure the Products table exists
        public static void Initialize()
        {
            try
            {

                using var conn = new SQLiteConnection(connectionString);
                conn.Open();

                string sql = @"
            CREATE TABLE IF NOT EXISTS Products (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Category TEXT NOT NULL,
                Quantity INTEGER NOT NULL,
                Price REAL NOT NULL
            );";

                using var cmd = new SQLiteCommand(sql, conn);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show("Error intitializing database: " + ex.Message);
            }
        }
            

        // Add a new product
        public static void Add(string name, string category, int quantity, double price)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();

            string sql = "INSERT INTO Products (Name, Category, Quantity, Price) VALUES (@n, @c, @q, @p)";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@c", category);
            cmd.Parameters.AddWithValue("@q", quantity);
            cmd.Parameters.AddWithValue("@p", price);

            cmd.ExecuteNonQuery();
        }

        // Update an existing product
        public static void Update(int id, string name, string category, int quantity, double price)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();

            string sql = @"UPDATE Products 
                           SET Name=@n, Category=@c, Quantity=@q, Price=@p
                           WHERE Id=@id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@c", category);
            cmd.Parameters.AddWithValue("@q", quantity);
            cmd.Parameters.AddWithValue("@p", price);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        // Delete a product
        public static void Delete(int id)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();

            string sql = "DELETE FROM Products WHERE Id=@id";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();
        }

        // Retrieve all products
        public static DataTable GetAll()
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();

            string sql = "SELECT * FROM Products";
            using var adapter = new SQLiteDataAdapter(sql, conn);

            var table = new DataTable();
            adapter.Fill(table);

            return table;
        }

        // Search products by name or category
        public static DataTable Search(string keyword)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();

            string sql = "SELECT * FROM Products WHERE Name LIKE @kw OR Category LIKE @kw";
            using var cmd = new SQLiteCommand(sql, conn);
            cmd.Parameters.AddWithValue("@kw", "%" + keyword + "%");

            using var adapter = new SQLiteDataAdapter(cmd);
            var table = new DataTable();
            adapter.Fill(table);

            return table;
        }
    }
}