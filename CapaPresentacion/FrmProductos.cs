using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaEntidad;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmProductos : Form
    {
        private ClsProductoBL objBL = new ClsProductoBL();
        private ClsCategoriaBL objCategoriaBL = new ClsCategoriaBL();
        private int idSeleccionado = 0;

        public FrmProductos()
        {
            InitializeComponent();
        }

        private void FrmProductos_Load(object sender, EventArgs e)
        {
            CargarCategorias();
            CargarDatos();
            Limpiar();
        }

        private void CargarCategorias()
        {
            cmbCategoria.DataSource = objCategoriaBL.Listar();
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "Id";
        }

        private void CargarDatos()
        {
            dgvProductos.DataSource = objBL.Listar();
            dgvProductos.Columns["Categoria"].Visible = false;
        }

        private void Limpiar()
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            if (cmbCategoria.Items.Count > 0)
                cmbCategoria.SelectedIndex = 0;
            idSeleccionado = 0;
            btnGuardar.Text = "Guardar";
            btnEliminar.Enabled = false;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string mensaje;
            ClsProducto obj = new ClsProducto()
            {
                Id = idSeleccionado,
                Nombre = txtNombre.Text.Trim(),
                Precio = decimal.TryParse(txtPrecio.Text, out decimal precio) ? precio : 0,
                Stock = int.TryParse(txtStock.Text, out int stock) ? stock : 0,
                CategoriaId = Convert.ToInt32(cmbCategoria.SelectedValue)
            };

            bool resultado;
            if (idSeleccionado == 0)
                resultado = objBL.Registrar(obj, out mensaje);
            else
                resultado = objBL.Editar(obj, out mensaje);

            if (!string.IsNullOrEmpty(mensaje))
                MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (resultado)
            {
                MessageBox.Show("Producto guardado correctamente", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarDatos();
                Limpiar();
            }
            else
                MessageBox.Show("No se pudo guardar el producto", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProductos.Rows[e.RowIndex];
                idSeleccionado = Convert.ToInt32(row.Cells["Id"].Value);
                txtNombre.Text = row.Cells["Nombre"].Value.ToString();
                txtPrecio.Text = row.Cells["Precio"].Value.ToString();
                txtStock.Text = row.Cells["Stock"].Value.ToString();
                cmbCategoria.SelectedValue = Convert.ToInt32(row.Cells["CategoriaId"].Value);
                btnGuardar.Text = "Editar";
                btnEliminar.Enabled = true;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado != 0)
            {
                if (MessageBox.Show("¿Estás seguro de eliminar el producto?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    string mensaje;
                    bool resultado = objBL.Eliminar(idSeleccionado, out mensaje);
                    if (!string.IsNullOrEmpty(mensaje))
                        MessageBox.Show(mensaje, "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    else if (resultado)
                    {
                        MessageBox.Show("Producto eliminado correctamente", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CargarDatos();
                        Limpiar();
                    }
                    else
                        MessageBox.Show("No se pudo eliminar el producto", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
