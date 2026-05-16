using InventoryManagementSystem.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Configuration;
using System.Linq;

namespace InventoryManagementSystem
{

    public partial class Form1 : Form
    {
        private string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=InventoryDB;Integrated Security=True";
        private List<Product> GetProductsFromDatabase()
        {
            List<Product> products = new List<Product>();

            // Get connection string from App.config
            string connectionString = ConfigurationManager.ConnectionStrings["InventoryDB"].ConnectionString;

            string query = "SELECT ProductID, ProductName, Price, Quantity, Category FROM Products";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                SqlCommand command = new SqlCommand(query, connection);
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                while (reader.Read())
                {
                    products.Add(new Product
                    {
                        ProductID = reader.GetInt32(0),
                        ProductName = reader.GetString(1),
                        Price = reader.GetDecimal(2),
                        StockQuantity = reader.GetInt32(3),
                        Category = reader.IsDBNull(4) ? "N/A" : reader.GetString(4)
                    });
                }
                reader.Close();
            }

            return products;
        }

        public Form1()
        {
            InitializeComponent();
            LoadDashboardData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DisplayWelcomeMessage();
        }

        private void LoadDashboardData()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();

                    // Get total products count
                    string productsQuery = "SELECT COUNT(*) FROM Products";
                    SqlCommand productsCmd = new SqlCommand(productsQuery, connection);
                    int totalProducts = (int)productsCmd.ExecuteScalar();
                    lblTotalProducts.Text = totalProducts.ToString();

                    // Get total suppliers count - handle if table doesn't exist
                    try
                    {
                        string suppliersQuery = "SELECT COUNT(*) FROM Suppliers";
                        SqlCommand suppliersCmd = new SqlCommand(suppliersQuery, connection);
                        int totalSuppliers = (int)suppliersCmd.ExecuteScalar();
                        lblTotalSuppliers.Text = totalSuppliers.ToString();
                    }
                    catch
                    {
                        lblTotalSuppliers.Text = "0";
                    }

                    // Get low stock products
                    string lowStockQuery = "SELECT COUNT(*) FROM Products WHERE Quantity < 10";
                    SqlCommand lowStockCmd = new SqlCommand(lowStockQuery, connection);
                    int lowStockCount = (int)lowStockCmd.ExecuteScalar();
                    lblLowStock.Text = lowStockCount.ToString();
                }
            }
            catch (Exception ex)
            {
                // Handle database connection errors gracefully
                lblTotalProducts.Text = "0";
                lblTotalSuppliers.Text = "0";
                lblLowStock.Text = "0";

                // Optional: Show error in status bar instead of message box
                DisplayErrorMessage("Database connection issue - using demo data");
            }
        }

        private void DisplayWelcomeMessage()
        {
            statusStrip1.Items.Clear();
            ToolStripStatusLabel statusLabel = new ToolStripStatusLabel();
            statusLabel.Text = "Welcome to Inventory Management System - " + DateTime.Now.ToString("dddd, MMMM dd, yyyy");
            statusLabel.ForeColor = Color.DarkBlue;
            statusLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            statusStrip1.Items.Add(statusLabel);
        }

        private void DisplayErrorMessage(string message)
        {
            statusStrip1.Items.Clear();
            ToolStripStatusLabel statusLabel = new ToolStripStatusLabel();
            statusLabel.Text = message;
            statusLabel.ForeColor = Color.Red;
            statusLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            statusStrip1.Items.Add(statusLabel);
        }

        private void manageProductsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageProductsForm productsForm = new ManageProductsForm();
            productsForm.ShowDialog();
            LoadDashboardData(); // Refresh data when form closes
        }

        private void manageSuppliersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManageSuppliersForm suppliersForm = new ManageSuppliersForm();
            suppliersForm.ShowDialog();
            LoadDashboardData(); // Refresh data when form closes
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Confirm Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Inventory Management System\nVersion 1.0\n\nA comprehensive solution for managing your inventory and suppliers.",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void refreshToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LoadDashboardData();
            MessageBox.Show("Dashboard data refreshed!", "Refresh",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnPrintProducts_Click(object sender, EventArgs e)
        {

            {
                try
                {
                    printPreviewDialog1.Document = printDocument1;
                    printPreviewDialog1.ShowDialog();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Printing error: {ex.Message}", "Error",
                                   MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {


            {
                try
                {
                    // Font settings
                    Font titleFont = new Font("Arial", 18, FontStyle.Bold);
                    Font headerFont = new Font("Arial", 11, FontStyle.Bold);
                    Font contentFont = new Font("Arial", 10);
                    Font smallFont = new Font("Arial", 9);

                    // Colors
                    Color headerColor = Color.Navy;
                    Color borderColor = Color.Gray;

                    // Starting position
                    float yPos = 60;
                    float leftMargin = e.MarginBounds.Left;
                    float rightMargin = e.MarginBounds.Right;
                    float pageWidth = e.MarginBounds.Width;

                    // ===== PRINT HEADER =====
                    // Company Title
                    e.Graphics.DrawString("INVENTORY MANAGEMENT SYSTEM", titleFont,
                                         new SolidBrush(headerColor), leftMargin, yPos);
                    yPos += 35;

                    // Report Title
                    e.Graphics.DrawString("PRODUCT LIST REPORT", new Font("Arial", 14, FontStyle.Bold),
                                         Brushes.Black, leftMargin, yPos);
                    yPos += 25;

                    // Report Date
                    e.Graphics.DrawString($"Generated on: {DateTime.Now:dddd, MMMM dd, yyyy 'at' hh:mm tt}",
                                         smallFont, Brushes.DarkSlateGray, leftMargin, yPos);
                    yPos += 30;

                    // ===== PRINT TABLE HEADERS =====
                    float[] columnWidths = { 40, 150, 100, 80, 60 }; // Adjust as needed
                    string[] headers = { "ID", "PRODUCT NAME", "CATEGORY", "PRICE", "STOCK" };

                    // Draw header background
                    e.Graphics.FillRectangle(new SolidBrush(Color.LightSteelBlue),
                                           leftMargin, yPos, pageWidth, 25);

                    // Draw header text
                    float xPos = leftMargin;
                    for (int i = 0; i < headers.Length; i++)
                    {
                        e.Graphics.DrawString(headers[i], headerFont, Brushes.Black,
                                            xPos + 5, yPos + 5);
                        xPos += columnWidths[i];
                    }

                    yPos += 25;

                    // ===== PRINT PRODUCT DATA =====
                    List<Product> products = GetProductsFromDatabase();

                    // Draw product rows with alternating colors
                    bool alternateRow = false;

                    foreach (var product in products)
                    {
                        // Check if we need a new page
                        if (yPos > e.MarginBounds.Bottom - 50)
                        {
                            e.HasMorePages = true;
                            return;
                        }

                        // Alternate row colors for better readability
                        Brush rowBrush = alternateRow ? new SolidBrush(Color.White) : new SolidBrush(Color.Lavender);
                        e.Graphics.FillRectangle(rowBrush, leftMargin, yPos, pageWidth, 20);

                        // Draw product data
                        xPos = leftMargin;

                        e.Graphics.DrawString(product.ProductID.ToString(), contentFont, Brushes.Black, xPos + 5, yPos + 3);
                        xPos += columnWidths[0];

                        e.Graphics.DrawString(product.ProductName, contentFont, Brushes.Black, xPos + 5, yPos + 3);
                        xPos += columnWidths[1];

                        e.Graphics.DrawString(product.Category, contentFont, Brushes.Black, xPos + 5, yPos + 3);
                        xPos += columnWidths[2];

                        e.Graphics.DrawString($"${product.Price:F2}", contentFont, Brushes.Black, xPos + 5, yPos + 3);
                        xPos += columnWidths[3];

                        e.Graphics.DrawString(product.StockQuantity.ToString(), contentFont, Brushes.Black, xPos + 5, yPos + 3);

                        // Draw row border
                        e.Graphics.DrawLine(new Pen(borderColor, 0.5f), leftMargin, yPos + 20, leftMargin + pageWidth, yPos + 20);

                        yPos += 20;
                        alternateRow = !alternateRow;
                    }

                    // ===== PRINT FOOTER =====
                    yPos += 20;

                    // Summary
                    e.Graphics.DrawString($"Total Products: {products.Count}", headerFont,
                                         Brushes.Black, leftMargin, yPos);

                    // Total value calculation (optional)
                    decimal totalValue = products.Sum(p => p.Price * p.StockQuantity);
                    e.Graphics.DrawString($"Total Inventory Value: ${totalValue:F2}", headerFont,
                                         Brushes.Green, leftMargin + 200, yPos);

                    yPos += 25;

                    // Footer
                    e.Graphics.DrawString("Confidential - For Internal Use Only", smallFont,
                                         Brushes.DarkGray, leftMargin, yPos);

                    e.HasMorePages = false;
                }
                catch (Exception ex)
                {
                    e.Graphics.DrawString($"Error generating report: {ex.Message}",
                                         new Font("Arial", 10, FontStyle.Bold), Brushes.Red, 50, 50);
                }
            }
        }
    }
        public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public string Category { get; set; }
    }
}