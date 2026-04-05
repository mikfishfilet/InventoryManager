namespace InventoryManagerDB;

partial class Form1
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblName = new Label();
        lblCategory = new Label();
        lblQuantity = new Label();
        lblPrice = new Label();
        btnAdd = new Button();
        btnUpdate = new Button();
        btnDelete = new Button();
        btnRefresh = new Button();
        btnExit = new Button();
        txtName = new TextBox();
        txtCategory = new TextBox();
        lblProducts = new Label();
        dGVProducts = new DataGridView();
        lblStatus = new Label();
        numQuantity = new NumericUpDown();
        numPrice = new NumericUpDown();
        ((System.ComponentModel.ISupportInitialize)dGVProducts).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit();
        SuspendLayout();
        // 
        // lblName
        // 
        lblName.AutoSize = true;
        lblName.Location = new Point(23, 28);
        lblName.Name = "lblName";
        lblName.Size = new Size(42, 15);
        lblName.TabIndex = 0;
        lblName.Text = "Name:";
        // 
        // lblCategory
        // 
        lblCategory.AutoSize = true;
        lblCategory.Location = new Point(219, 28);
        lblCategory.Name = "lblCategory";
        lblCategory.Size = new Size(58, 15);
        lblCategory.TabIndex = 1;
        lblCategory.Text = "Category:";
        // 
        // lblQuantity
        // 
        lblQuantity.AutoSize = true;
        lblQuantity.Location = new Point(23, 73);
        lblQuantity.Name = "lblQuantity";
        lblQuantity.Size = new Size(56, 15);
        lblQuantity.TabIndex = 2;
        lblQuantity.Text = "Quantity:";
        // 
        // lblPrice
        // 
        lblPrice.AutoSize = true;
        lblPrice.Location = new Point(219, 73);
        lblPrice.Name = "lblPrice";
        lblPrice.Size = new Size(36, 15);
        lblPrice.TabIndex = 3;
        lblPrice.Text = "Price:";
        // 
        // btnAdd
        // 
        btnAdd.Location = new Point(31, 137);
        btnAdd.Name = "btnAdd";
        btnAdd.Size = new Size(75, 23);
        btnAdd.TabIndex = 4;
        btnAdd.Text = "Add";
        btnAdd.UseVisualStyleBackColor = true;
        btnAdd.Click += button1_Click;
        // 
        // btnUpdate
        // 
        btnUpdate.Location = new Point(123, 137);
        btnUpdate.Name = "btnUpdate";
        btnUpdate.Size = new Size(75, 23);
        btnUpdate.TabIndex = 5;
        btnUpdate.Text = "Update";
        btnUpdate.UseVisualStyleBackColor = true;
        btnUpdate.Click += button2_Click;
        // 
        // btnDelete
        // 
        btnDelete.Location = new Point(219, 137);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(75, 23);
        btnDelete.TabIndex = 6;
        btnDelete.Text = "Delete";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += button3_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.Location = new Point(315, 137);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(75, 23);
        btnRefresh.TabIndex = 7;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = true;
        btnRefresh.Click += button4_Click;
        // 
        // btnExit
        // 
        btnExit.Location = new Point(407, 137);
        btnExit.Name = "btnExit";
        btnExit.Size = new Size(75, 23);
        btnExit.TabIndex = 8;
        btnExit.Text = "Exit";
        btnExit.UseVisualStyleBackColor = true;
        btnExit.Click += button5_Click;
        // 
        // txtName
        // 
        txtName.Location = new Point(71, 20);
        txtName.Name = "txtName";
        txtName.Size = new Size(100, 23);
        txtName.TabIndex = 9;
        // 
        // txtCategory
        // 
        txtCategory.Location = new Point(306, 20);
        txtCategory.Name = "txtCategory";
        txtCategory.Size = new Size(100, 23);
        txtCategory.TabIndex = 10;
        // 
        // lblProducts
        // 
        lblProducts.AutoSize = true;
        lblProducts.Location = new Point(23, 178);
        lblProducts.Name = "lblProducts";
        lblProducts.Size = new Size(57, 15);
        lblProducts.TabIndex = 13;
        lblProducts.Text = "Products:";
        // 
        // dGVProducts
        // 
        dGVProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dGVProducts.Location = new Point(23, 196);
        dGVProducts.Name = "dGVProducts";
        dGVProducts.Size = new Size(472, 150);
        dGVProducts.TabIndex = 14;
        dGVProducts.CellContentClick += dGVProducts_CellContentClick;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.Location = new Point(23, 349);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(42, 15);
        lblStatus.TabIndex = 15;
        lblStatus.Text = "Status:";
        // 
        // numQuantity
        // 
        numQuantity.Location = new Point(86, 74);
        numQuantity.Name = "numQuantity";
        numQuantity.Size = new Size(51, 23);
        numQuantity.TabIndex = 16;
        // 
        // numPrice
        // 
        numPrice.Location = new Point(261, 71);
        numPrice.Name = "numPrice";
        numPrice.Size = new Size(65, 23);
        numPrice.TabIndex = 17;
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(528, 450);
        Controls.Add(numPrice);
        Controls.Add(numQuantity);
        Controls.Add(lblStatus);
        Controls.Add(dGVProducts);
        Controls.Add(lblProducts);
        Controls.Add(txtCategory);
        Controls.Add(txtName);
        Controls.Add(btnExit);
        Controls.Add(btnRefresh);
        Controls.Add(btnDelete);
        Controls.Add(btnUpdate);
        Controls.Add(btnAdd);
        Controls.Add(lblPrice);
        Controls.Add(lblQuantity);
        Controls.Add(lblCategory);
        Controls.Add(lblName);
        Name = "Form1";
        Text = "Inventory Manager";
        ((System.ComponentModel.ISupportInitialize)dGVProducts).EndInit();
        ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
        ((System.ComponentModel.ISupportInitialize)numPrice).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblName;
    private Label lblCategory;
    private Label lblQuantity;
    private Label lblPrice;
    private Button btnAdd;
    private Button btnUpdate;
    private Button btnDelete;
    private Button btnRefresh;
    private Button btnExit;
    private TextBox txtName;
    private TextBox txtCategory;
    private Label lblProducts;
    private DataGridView dGVProducts;
    private Label lblStatus;
    private NumericUpDown numQuantity;
    private NumericUpDown numPrice;
}
