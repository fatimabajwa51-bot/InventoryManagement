using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagementSystem.Forms
{
    public class ManageProductsForm : Form
    {
        private TextBox txtProductName, txtCategory, txtPrice, txtQuantity, txtDescription, txtSearch;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private DataGridView dataGridViewProducts;
        private Label lblTitle, lblName, lblCategory, lblPrice, lblQuantity, lblDescription, lblSearch;
        private Panel panelHeader, panelForm, panelGrid;

        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";
        private int currentProductId = 0;

        public ManageProductsForm()
        {
            InitializeComponent();
            LoadProducts();
        }

        private void InitializeComponent()
        {
            // Form setup
            this.Text = "Manage Products";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9);

            // Header Panel
            panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 70;
            panelHeader.BackColor = Color.SteelBlue;

            lblTitle = new Label();
            lblTitle.Text = "Product Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(300, 30);

            panelHeader.Controls.Add(lblTitle);

            // Search Panel
            Panel panelSearch = new Panel();
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Height = 50;
            panelSearch.BackColor = Color.LightSteelBlue;

            lblSearch = new Label();
            lblSearch.Text = "Search:";
            lblSearch.Location = new Point(20, 15);
            lblSearch.Size = new Size(50, 20);

            txtSearch = new TextBox();
            txtSearch.Location = new Point(80, 12);
            txtSearch.Size = new Size(200, 25);
            txtSearch.TextChanged += TxtSearch_TextChanged;

            btnSearch = new Button();
            btnSearch.Text = "Clear Search";
            btnSearch.Location = new Point(290, 12);
            btnSearch.Size = new Size(100, 25);
            btnSearch.BackColor = Color.LightGray;
            btnSearch.Click += (s, e) => { txtSearch.Clear(); LoadProducts(); };

            panelSearch.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch });

            // Form Panel (Left side)
            panelForm = new Panel();
            panelForm.Dock = DockStyle.Left;
            panelForm.Width = 350;
            panelForm.BackColor = Color.White;
            panelForm.BorderStyle = BorderStyle.FixedSingle;

            // Labels
            lblName = new Label { Text = "Product Name:", Location = new Point(20, 30), Size = new Size(100, 20) };
            lblCategory = new Label { Text = "Category:", Location = new Point(20, 70), Size = new Size(100, 20) };
            lblPrice = new Label { Text = "Price:", Location = new Point(20, 110), Size = new Size(100, 20) };
            lblQuantity = new Label { Text = "Quantity:", Location = new Point(20, 150), Size = new Size(100, 20) };
            lblDescription = new Label { Text = "Description:", Location = new Point(20, 190), Size = new Size(100, 20) };

            // TextBoxes
            txtProductName = new TextBox { Location = new Point(130, 28), Size = new Size(180, 25) };
            txtCategory = new TextBox { Location = new Point(130, 68), Size = new Size(180, 25) };
            txtPrice = new TextBox { Location = new Point(130, 108), Size = new Size(180, 25) };
            txtQuantity = new TextBox { Location = new Point(130, 148), Size = new Size(180, 25) };
            txtDescription = new TextBox { Location = new Point(130, 188), Size = new Size(180, 80), Multiline = true };

            // Buttons
            btnAdd = new Button { Text = "Add", Location = new Point(20, 290), Size = new Size(70, 35), BackColor = Color.LightGreen };
            btnUpdate = new Button { Text = "Update", Location = new Point(100, 290), Size = new Size(70, 35), BackColor = Color.LightBlue };
            btnDelete = new Button { Text = "Delete", Location = new Point(180, 290), Size = new Size(70, 35), BackColor = Color.LightCoral };
            btnClear = new Button { Text = "Clear", Location = new Point(260, 290), Size = new Size(70, 35), BackColor = Color.LightGray };

            // Add event handlers
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;

            // Add controls to form panel
            panelForm.Controls.AddRange(new Control[] {
                lblName, lblCategory, lblPrice, lblQuantity, lblDescription,
                txtProductName, txtCategory, txtPrice, txtQuantity, txtDescription,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            // Grid Panel (Right side)
            panelGrid = new Panel();
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.BackColor = Color.White;

            dataGridViewProducts = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dataGridViewProducts.SelectionChanged += DataGridViewProducts_SelectionChanged;
            panelGrid.Controls.Add(dataGridViewProducts);

            // Add panels to form
            this.Controls.AddRange(new Control[] { panelGrid, panelForm, panelSearch, panelHeader });
        }

        private void LoadProducts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Products ORDER BY ProductID";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewProducts.DataSource = dt;

                    // Format columns
                    if (dataGridViewProducts.Columns.Count > 0)
                    {
                        dataGridViewProducts.Columns["Price"].DefaultCellStyle.Format = "C2";
                        dataGridViewProducts.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        dataGridViewProducts.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading products: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadProducts();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Products WHERE ProductName LIKE @Search OR Category LIKE @Search OR Description LIKE @Search";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewProducts.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching products: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show("Please enter product name!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductName.Focus();
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Please enter a valid price!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Please enter a valid quantity!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Products (ProductName, Category, Price, Quantity, Description) 
                                   VALUES (@Name, @Category, @Price, @Quantity, @Description)";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Category", txtCategory.Text.Trim());
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Quantity", quantity);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (currentProductId == 0)
            {
                MessageBox.Show("Please select a product to update!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Products SET ProductName=@Name, Category=@Category, 
                                   Price=@Price, Quantity=@Quantity, Description=@Description 
                                   WHERE ProductID=@ProductID";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@ProductID", currentProductId);
                    cmd.Parameters.AddWithValue("@Name", txtProductName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Category", txtCategory.Text.Trim());
                    cmd.Parameters.AddWithValue("@Price", decimal.Parse(txtPrice.Text));
                    cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating product: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentProductId == 0)
            {
                MessageBox.Show("Please select a product to delete!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM Products WHERE ProductID=@ProductID";

                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@ProductID", currentProductId);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Product deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearFields();
                        LoadProducts();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting product: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void DataGridViewProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewProducts.CurrentRow != null && dataGridViewProducts.CurrentRow.Cells["ProductID"].Value != null)
            {
                DataGridViewRow row = dataGridViewProducts.CurrentRow;
                currentProductId = Convert.ToInt32(row.Cells["ProductID"].Value);
                txtProductName.Text = row.Cells["ProductName"].Value.ToString();
                txtCategory.Text = row.Cells["Category"].Value?.ToString() ?? "";
                txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "";
                txtQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            }
        }

        private void ClearFields()
        {
            currentProductId = 0;
            txtProductName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtDescription.Clear();
            txtProductName.Focus();
        }
    }
}