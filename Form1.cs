using System.Data;
using System.Data.SQLite;
using System.Runtime.InteropServices.Marshalling;
using System.Xml.Linq;

namespace InventoryManagerDB;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
        db.Initialize();
        RefreshGrid();
    }
    private void RefreshGrid()
    {
        using var conn = new SQLiteConnection("Data Source=inventory.db");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "Select * FROM Products";
        
        using var reader = cmd.ExecuteReader();
        var dt = new DataTable();
        dt.Load(reader);

        dGVProducts.DataSource = dt;
        lblStatus.Text = $"{dt.Rows.Count} products loaded.";
    }
    private void ClearInputs()
    {
        txtName.Text = "";
        txtCategory.Text = "";
        numQuantity.Value = 0;
        numPrice.Value = 0;
    }
    private void AddProduct()
    {
        using var conn = new SQLiteConnection("Data Source=inventory.db");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO Products (Name, Category, Quantity, Price)
                        VALUES (@name, @category, @quantity, @price)";
        cmd.Parameters.AddWithValue("@name", txtName.Text);
        cmd.Parameters.AddWithValue("@category", txtCategory.Text);
        cmd.Parameters.AddWithValue("@quantity", (int)numQuantity.Value);
        cmd.Parameters.AddWithValue("@price", (double)numPrice.Value);

        try
        {
            cmd.ExecuteNonQuery();
            lblStatus.Text = "Product added successfully!";
            RefreshGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }
    private void UpdateProduct()
    {
        if (dGVProducts.CurrentRow == null) return;

        int id = Convert.ToInt32(dGVProducts.CurrentRow.Cells["Id"].Value);

        using var conn = new SQLiteConnection("Data Source=inventory.db");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = @"UPDATE Products
                        SET Name=@name, Category=@category, Quantity=@quantity, Price=@price
                        WHERE Id=@id";
        cmd.Parameters.AddWithValue("@name", txtName.Text);
        cmd.Parameters.AddWithValue("@category", txtCategory.Text);
        cmd.Parameters.AddWithValue("@quantity", (int)numQuantity.Value);
        cmd.Parameters.AddWithValue("@price", (double)numPrice.Value);
        cmd.Parameters.AddWithValue("@id", id);

        try
        {
            cmd.ExecuteNonQuery();
            lblStatus.Text = "Product updated successfully!";
            RefreshGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }
    private void DeleteProduct()
    {
        if (dGVProducts.CurrentRow == null) return;

        int id = Convert.ToInt32(dGVProducts.CurrentRow.Cells["Id"].Value);

        using var conn = new SQLiteConnection("Data Source=inventory.db");
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Products WHERE Id=@id";
        cmd.Parameters.AddWithValue("@id", id);

        try
        {
            cmd.ExecuteNonQuery();
            lblStatus.Text = "Product deleted successfully!";
            RefreshGrid();
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message);
        }
    }

    private void button1_Click(object sender, EventArgs e)
    {
        btnAdd.Click += (s, e) => AddProduct(); }
        private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return; // Stop if validation fails

        try
        {
            Product.Add(txtName.Text, txtCategory.Text, (int)numQuantity.Value, (double)numPrice.Value);
            dGVProducts.DataSource = Product.GetAll();
            lblStatus.Text = "Product added successfully!";
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error adding product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblStatus.Text = "Failed to add product.";
        }
    }

    private void button2_Click(object sender, EventArgs e)
    {
        btnUpdate.Click += (s, e) => UpdateProduct(); }
    private void btnUpdate_Click(object sender, EventArgs e)
    {
        if (!ValidateInputs()) return;

        try
        {
            int id = Convert.ToInt32(dGVProducts.CurrentRow.Cells["Id"].Value);
            Product.Update(id, txtName.Text, txtCategory.Text, (int)numQuantity.Value, (double)numPrice.Value);
            dGVProducts.DataSource = Product.GetAll();
            lblStatus.Text = "Product updated successfully!";
            ClearInputs();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error updating product: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            lblStatus.Text = "Failed to update product.";
        }
    }


    private void button3_Click(object sender, EventArgs e)
    {
        btnDelete.Click += (s, e) => DeleteProduct();
    }

    private void button4_Click(object sender, EventArgs e)
    {
        RefreshGrid();
    }
 

    private void button5_Click(object sender, EventArgs e)
    {
        btnExit.Click += (s, e) => Application.Exit();
    }

    private void dGVProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }

    private bool ValidateInputs()
    {
        // Check all required fields
        if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtCategory.Text))
        {
            MessageBox.Show("Name and Category are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        // Check numeric fields
        if (numQuantity.Value < 0)
        {
            MessageBox.Show("Quantity must be 0 or greater.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        if (numPrice.Value < 0)
        {
            MessageBox.Show("Price must be 0 or greater.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        return true; // All inputs valid
    }
}