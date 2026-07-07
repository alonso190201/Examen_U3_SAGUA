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
    public partial class FrmReportes : Form
    {
        private ClsProductoBL objBL = new ClsProductoBL();
        private ClsCategoriaBL objCategoriaBL = new ClsCategoriaBL();

        public FrmReportes()
        {
            InitializeComponent();
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            CargarCategorias();
        }

        private void CargarCategorias()
        {
            cmbCategoria.DataSource = objCategoriaBL.Listar();
            cmbCategoria.DisplayMember = "Nombre";
            cmbCategoria.ValueMember = "Id";
        }

        private void btnReporteGeneral_Click(object sender, EventArgs e)
        {
            List<ClsProducto> lista = objBL.Listar();
            dgvReportes.DataSource = lista;
            dgvReportes.Columns["Categoria"].Visible = false;
        }

        private void btnReportePorCategoria_Click(object sender, EventArgs e)
        {
            int categoriaId = Convert.ToInt32(cmbCategoria.SelectedValue);
            List<ClsProducto> lista = objBL.ListarPorCategoria(categoriaId);
            dgvReportes.DataSource = lista;
            dgvReportes.Columns["Categoria"].Visible = false;
        }
    }
}
