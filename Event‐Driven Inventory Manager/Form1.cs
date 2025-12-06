using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Event_Driven_Inventory_Manager
{
    public partial class Form1 : Form
    {
        public class Product
        {
            public string SKU { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public int Quantity { get; set; }
        }

        private readonly List<Product> _catalog = new List<Product>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbCategory.Items.AddRange(new[] { "Food", "Beverage", "Household", "Stationery", "Misc" });
            cmbFilterCategory.Items.Add("All");
            cmbFilterCategory.Items.AddRange(new[] { "Food", "Beverage", "Household", "Stationery", "Misc" });
            cmbFilterCategory.SelectedIndex = 0;

            UpdateButtonStates();
            RenderInventory();

            SetPlaceholder(txtSKU, "Enter SKU...");
            SetPlaceholder(txtName, "Enter product name...");
            SetPlaceholder(txtSearch, "Search by SKU/Name...");
        }

        private void RenderInventory(List<Product> filteredList = null)
        {
            var listToShow = filteredList ?? _catalog;
            dgInventory.Rows.Clear();
            foreach (var p in listToShow)
            {
                dgInventory.Rows.Add(p.SKU, p.Name, p.Category, p.Quantity);
            }
            UpdateTotalQuantity(listToShow);
        }

        private void UpdateTotalQuantity(List<Product> visibleProducts)
        {
            int total = visibleProducts.Sum(p => p.Quantity);
            lblTotalQty.Text = $"Total Quantity: {total}";
        }

        private void UpdateStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            string sku = txtSKU.Text.Trim();
            string name = txtName.Text.Trim();
            string category = cmbCategory.Text;
            int qty = (int)nudQuantity.Value;

            if (IsPlaceholder(txtSKU, "Enter SKU...") ||
                IsPlaceholder(txtName, "Enter product name...") ||
                string.IsNullOrEmpty(category))
            {
                UpdateStatus("Validation failed: Missing fields.");
                return;
            }

            if (_catalog.Any(p => p.SKU == sku))
            {
                UpdateStatus("Duplicate SKU – Product not added.");
                return;
            }

            _catalog.Add(new Product
            {
                SKU = sku,
                Name = name,
                Category = category,
                Quantity = qty
            });

            ClearInputs();
            RenderInventory();
            UpdateStatus($"Product {sku} added.");
        }

        private void btnUpdateStock_Click(object sender, EventArgs e)
        {
            string sku = txtSKU.Text.Trim();
            var product = _catalog.FirstOrDefault(p => p.SKU == sku);
            if (product == null)
            {
                UpdateStatus("Product not found.");
                return;
            }

            product.Quantity = (int)nudQuantity.Value;
            RenderInventory();
            UpdateStatus($"Stock updated for {sku}.");
        }

        private void btnRemoveSelected_Click(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count == 0)
            {
                UpdateStatus("No item selected.");
                return;
            }

            if (chkConfirmDelete.Checked)
            {
                DialogResult dr = MessageBox.Show("Remove selected items?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (dr == DialogResult.No) return;
            }

            foreach (DataGridViewRow row in dgInventory.SelectedRows)
            {
                string sku = row.Cells[0].Value.ToString();
                var product = _catalog.FirstOrDefault(p => p.SKU == sku);
                if (product != null)
                    _catalog.Remove(product);
            }

            RenderInventory();
            UpdateStatus("Selected items removed.");
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (_catalog.Count == 0)
            {
                UpdateStatus("Nothing to clear.");
                return;
            }

            DialogResult dr = MessageBox.Show("Clear ALL products?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dr == DialogResult.No) return;

            _catalog.Clear();
            RenderInventory();
            UpdateStatus("All products cleared.");
        }

        private void btnApplyFilter_Click(object sender, EventArgs e)
        {
            string category = cmbFilterCategory.Text;
            string text = txtSearch.Text.Trim().ToLower();
            var filtered = _catalog
                .Where(p =>
                    (category == "All" || p.Category == category) &&
                    (p.SKU.ToLower().Contains(text) || p.Name.ToLower().Contains(text)))
                .ToList();
            RenderInventory(filtered);
            UpdateStatus("Filter applied.");
        }

        private void btnResetFilter_Click(object sender, EventArgs e)
        {
            cmbFilterCategory.SelectedIndex = 0;
            txtSearch.Clear();
            RenderInventory();
            UpdateStatus("Filter reset.");
        }

        private void dgInventory_SelectionChanged(object sender, EventArgs e)
        {
            if (dgInventory.SelectedRows.Count == 0) return;
            var row = dgInventory.SelectedRows[0];
            string summary = $"{row.Cells[0].Value} | {row.Cells[1].Value} | {row.Cells[2].Value} | Qty: {row.Cells[3].Value}";
            UpdateStatus(summary);
        }

        private void AnyInputChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
        }

        private void UpdateButtonStates()
        {
            bool skuValid = !IsPlaceholder(txtSKU, "Enter SKU...") && !string.IsNullOrWhiteSpace(txtSKU.Text);
            bool nameValid = !IsPlaceholder(txtName, "Enter product name...") && !string.IsNullOrWhiteSpace(txtName.Text);
            bool categoryValid = cmbCategory.SelectedIndex >= 0;

            btnAddProduct.Enabled = skuValid && nameValid && categoryValid;
            btnUpdateStock.Enabled = skuValid;
        }

        private void ClearInputs()
        {
            txtSKU.Clear();
            txtName.Clear();
            nudQuantity.Value = 0;
            cmbCategory.SelectedIndex = -1;
            UpdateButtonStates();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
            UpdateStatus($"Category selected: {cmbCategory.Text}");
        }

        private void nudQuantity_ValueChanged(object sender, EventArgs e)
        {
            UpdateButtonStates();
            UpdateStatus($"Quantity set to {nudQuantity.Value}");
        }

        private void dgInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgInventory.Rows.Count) return;
            var row = dgInventory.Rows[e.RowIndex];
            string sku = row.Cells[0].Value.ToString();
            string name = row.Cells[1].Value.ToString();
            string category = row.Cells[2].Value.ToString();
            string quantity = row.Cells[3].Value.ToString();
            UpdateStatus($"Clicked: {sku} | {name} | {category} | Qty: {quantity}");
        }

        private void lblStatus_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This label displays system messages, status updates, and selection information.", "Status Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            AnyInputChanged(sender, e);
        }

        private void txtSKU_TextChanged(object sender, EventArgs e)
        {
            AnyInputChanged(sender, e);
        }

        private void SetPlaceholder(TextBox textbox, string placeholder)
        {
            if (string.IsNullOrWhiteSpace(textbox.Text))
            {
                textbox.ForeColor = Color.Gray;
                textbox.Text = placeholder;
            }

            textbox.GotFocus += (s, e) =>
            {
                if (textbox.Text == placeholder)
                {
                    textbox.Text = "";
                    textbox.ForeColor = Color.Black;
                }
            };

            textbox.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(textbox.Text))
                {
                    textbox.ForeColor = Color.Gray;
                    textbox.Text = placeholder;
                }
            };
        }

        private bool IsPlaceholder(TextBox tb, string placeholder)
        {
            return tb.Text == placeholder && tb.ForeColor == Color.Gray;
        }
    }
}
