using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CapaNegocio;

namespace CapaPresentacion
{
    public partial class FrmConsultas : Form
    {
        private ClsProductoBL objBL = new ClsProductoBL();

        public FrmConsultas()
        {
            InitializeComponent();
        }

        private void FrmConsultas_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            dgvConsultas.DataSource = objBL.Listar();
            dgvConsultas.Columns["Categoria"].Visible = false;
        }

        private void btnVerAgotados_Click(object sender, EventArgs e)
        {
            dgvConsultas.DataSource = objBL.ListarAgotados();
            dgvConsultas.Columns["Categoria"].Visible = false;
        }

        private void btnVerTodos_Click(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void txtBusqueda_TextChanged(object sender, EventArgs e)
        {
            string texto = txtBusqueda.Text.Trim();
            if (string.IsNullOrEmpty(texto))
                CargarDatos();
            else
            {
                dgvConsultas.DataSource = objBL.BuscarPorNombre(texto);
                dgvConsultas.Columns["Categoria"].Visible = false;
            }
        }
    }
}
