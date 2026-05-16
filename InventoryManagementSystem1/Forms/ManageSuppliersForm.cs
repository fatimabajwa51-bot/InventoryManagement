using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryManagementSystem.Forms
{
    public class ManageSuppliersForm : Form
    {
        private TextBox txtSupplierName, txtContactPerson, txtPhone, txtEmail, txtAddress, txtSearch;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch;
        private DataGridView dataGridViewSuppliers;
        private Label lblTitle, lblSupplierName, lblContactPerson, lblPhone, lblEmail, lblAddress, lblSearch;
        private Panel panelHeader, panelForm, panelGrid;

        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";
        private int currentSupplierId = 0;

        public ManageSuppliersForm()
        {
            InitializeComponent();
            LoadSuppliers();
        }

        private void InitializeComponent()
        {
            // Form setup
            this.Text = "Manage Suppliers";
            this.Size = new Size(1000, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.White;
            this.Font = new Font("Segoe UI", 9);

            // Header Panel
            panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 70;
            panelHeader.BackColor = Color.DarkGreen;

            lblTitle = new Label();
            lblTitle.Text = "Supplier Management";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(300, 30);

            panelHeader.Controls.Add(lblTitle);

            // Search Panel
            Panel panelSearch = new Panel();
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Height = 50;
            panelSearch.BackColor = Color.PaleGreen;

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
            btnSearch.Click += (s, e) => { txtSearch.Clear(); LoadSuppliers(); };

            panelSearch.Controls.AddRange(new Control[] { lblSearch, txtSearch, btnSearch });

            // Form Panel (Left side)
            panelForm = new Panel();
            panelForm.Dock = DockStyle.Left;
            panelForm.Width = 350;
            panelForm.BackColor = Color.White;
            panelForm.BorderStyle = BorderStyle.FixedSingle;

            // Labels
            lblSupplierName = new Label { Text = "Supplier Name:", Location = new Point(20, 30), Size = new Size(100, 20), Font = new Font("Segoe UI", 9, FontStyle.Bold) };
            lblContactPerson = new Label { Text = "Contact Person:", Location = new Point(20, 70), Size = new Size(100, 20) };
            lblPhone = new Label { Text = "Phone:", Location = new Point(20, 110), Size = new Size(100, 20) };
            lblEmail = new Label { Text = "Email:", Location = new Point(20, 150), Size = new Size(100, 20) };
            lblAddress = new Label { Text = "Address:", Location = new Point(20, 190), Size = new Size(100, 20) };

            // TextBoxes
            txtSupplierName = new TextBox { Location = new Point(130, 28), Size = new Size(180, 25) };
            txtContactPerson = new TextBox { Location = new Point(130, 68), Size = new Size(180, 25) };
            txtPhone = new TextBox { Location = new Point(130, 108), Size = new Size(180, 25) };
            txtEmail = new TextBox { Location = new Point(130, 148), Size = new Size(180, 25) };
            txtAddress = new TextBox { Location = new Point(130, 188), Size = new Size(180, 80), Multiline = true };

            // Buttons
            btnAdd = new Button { Text = "Add", Location = new Point(20, 290), Size = new Size(70, 35), BackColor = Color.LightGreen, Font = new Font("Segoe UI", 9, FontStyle.Bold) };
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
                lblSupplierName, lblContactPerson, lblPhone, lblEmail, lblAddress,
                txtSupplierName, txtContactPerson, txtPhone, txtEmail, txtAddress,
                btnAdd, btnUpdate, btnDelete, btnClear
            });

            // Grid Panel (Right side)
            panelGrid = new Panel();
            panelGrid.Dock = DockStyle.Fill;
            panelGrid.BackColor = Color.White;

            dataGridViewSuppliers = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.Fixed3D,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };

            dataGridViewSuppliers.SelectionChanged += DataGridViewSuppliers_SelectionChanged;
            panelGrid.Controls.Add(dataGridViewSuppliers);

            // Add panels to form
            this.Controls.AddRange(new Control[] { panelGrid, panelForm, panelSearch, panelHeader });
        }

        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT SupplierID, SupplierName, ContactPerson, Phone, Email, Address, CreatedDate FROM Suppliers ORDER BY SupplierName";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewSuppliers.DataSource = dt;

                    // Format column headers
                    if (dataGridViewSuppliers.Columns.Count > 0)
                    {
                        dataGridViewSuppliers.Columns["SupplierName"].HeaderText = "Supplier Name";
                        dataGridViewSuppliers.Columns["ContactPerson"].HeaderText = "Contact Person";
                        dataGridViewSuppliers.Columns["CreatedDate"].HeaderText = "Created Date";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading suppliers: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadSuppliers();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT * FROM Suppliers 
                                   WHERE SupplierName LIKE @Search 
                                   OR ContactPerson LIKE @Search 
                                   OR Email LIKE @Search 
                                   OR Address LIKE @Search";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    adapter.SelectCommand.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewSuppliers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching suppliers: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                MessageBox.Show("Please enter supplier name!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSupplierName.Focus();
                return;
            }

            if (!IsValidEmail(txtEmail.Text) && !string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please enter a valid email address!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Suppliers (SupplierName, ContactPerson, Phone, Email, Address) 
                                   VALUES (@Name, @ContactPerson, @Phone, @Email, @Address)";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@Name", txtSupplierName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ContactPerson", txtContactPerson.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Supplier added successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                    LoadSuppliers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (currentSupplierId == 0)
            {
                MessageBox.Show("Please select a supplier to update!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Suppliers SET SupplierName=@Name, ContactPerson=@ContactPerson, 
                                   Phone=@Phone, Email=@Email, Address=@Address 
                                   WHERE SupplierID=@SupplierID";

                    SqlCommand cmd = new SqlCommand(query, connection);
                    cmd.Parameters.AddWithValue("@SupplierID", currentSupplierId);
                    cmd.Parameters.AddWithValue("@Name", txtSupplierName.Text.Trim());
                    cmd.Parameters.AddWithValue("@ContactPerson", txtContactPerson.Text.Trim());
                    cmd.Parameters.AddWithValue("@Phone", txtPhone.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Address", txtAddress.Text.Trim());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Supplier updated successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ClearFields();
                    LoadSuppliers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating supplier: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (currentSupplierId == 0)
            {
                MessageBox.Show("Please select a supplier to delete!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Are you sure you want to delete this supplier?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM Suppliers WHERE SupplierID=@SupplierID";

                        SqlCommand cmd = new SqlCommand(query, connection);
                        cmd.Parameters.AddWithValue("@SupplierID", currentSupplierId);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Supplier deleted successfully!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        ClearFields();
                        LoadSuppliers();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting supplier: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void DataGridViewSuppliers_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridViewSuppliers.CurrentRow != null && dataGridViewSuppliers.CurrentRow.Cells["SupplierID"].Value != null)
            {
                DataGridViewRow row = dataGridViewSuppliers.CurrentRow;
                currentSupplierId = Convert.ToInt32(row.Cells["SupplierID"].Value);
                txtSupplierName.Text = row.Cells["SupplierName"].Value.ToString();
                txtContactPerson.Text = row.Cells["ContactPerson"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            }
        }

        private void ClearFields()
        {
            currentSupplierId = 0;
            txtSupplierName.Clear();
            txtContactPerson.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtSupplierName.Focus();
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true; // Empty email is allowed

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}