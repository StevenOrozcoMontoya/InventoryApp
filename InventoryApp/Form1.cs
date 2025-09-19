using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace InventoryApp
{
    public partial class Form1 : Form
    {
        private int editingId = 0;

        public Form1()
        {
            InitializeComponent();
            // Suscribe eventos si no lo hiciste en el diseñador:
            this.Load += Form1_Load;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            btnNew.Click += btnNew_Click;
            btnSave.Click += btnSave_Click;
            btnDelete.Click += btnDelete_Click;
            btnRefresh.Click += btnRefresh_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Configura columnas si no las creaste en el diseñador:
            dgvProducts.AutoGenerateColumns = false;
            if (dgvProducts.Columns.Count == 0)
            {
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", DataPropertyName = "Id", Visible = false });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Nombre", DataPropertyName = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "Price",
                    HeaderText = "Precio",
                    DataPropertyName = "Price",
                    Width = 100,
                    DefaultCellStyle = new DataGridViewCellStyle { Format = "C2" } // formato moneda según cultura
                });
                dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Category", HeaderText = "Categoría", DataPropertyName = "Category", Width = 150 });
            }

            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var list = DataAccess.GetAll();
                dgvProducts.DataSource = null;
                dgvProducts.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            var prod = dgvProducts.CurrentRow.DataBoundItem as Product;
            if (prod == null) return;
            editingId = prod.Id;
            txtName.Text = prod.Name;
            txtPrice.Text = prod.Price.ToString(CultureInfo.CurrentCulture);
            txtCategory.Text = prod.Category;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearForm();
            txtName.Focus();
        }

        private void ClearForm()
        {
            editingId = 0;
            txtName.Text = "";
            txtPrice.Text = "";
            txtCategory.Text = "";
            dgvProducts.ClearSelection();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("El nombre es obligatorio.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, System.Globalization.NumberStyles.Any, CultureInfo.CurrentCulture, out decimal price))
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            var product = new Product
            {
                Id = editingId,
                Name = txtName.Text.Trim(),
                Price = price,
                Category = txtCategory.Text.Trim()
            };

            try
            {
                if (editingId == 0)
                    DataAccess.Add(product);
                else
                    DataAccess.Update(product);

                LoadProducts();
                ClearForm();
                MessageBox.Show("Guardado con éxito.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (editingId == 0)
            {
                MessageBox.Show("Selecciona un producto para eliminar.");
                return;
            }

            var ok = MessageBox.Show("¿Eliminar este producto?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (ok == DialogResult.Yes)
            {
                try
                {
                    DataAccess.Delete(editingId);
                    LoadProducts();
                    ClearForm();
                    MessageBox.Show("Eliminado.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al eliminar: " + ex.Message);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
