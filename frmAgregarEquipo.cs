using System;
using System.Windows.Forms;

namespace Laboratorio_UES_Inventario
{
    public partial class frmAgregarEquipo : Form
    {
        public frmAgregarEquipo()
        {
            InitializeComponent();
        }

        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();
        Actualizar ac = new Actualizar();

        private void btnAgregarEquipo_Click(object sender, EventArgs e)
        {
            bd.Agregar_Material_Solicitado(Convert.ToInt64(txtCodigo.Text), Convert.ToInt32(txtCantidad.Text));
            this.Hide();
            txtCantidad.Text = "";
            txtCodigo.Text = "";
            txtDescripcion.Text = "";
        }

        private void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            string consulta = "Update equipos set Disponibilidad = 'Agotado' where Cantidad = 0 " +
                "Update equipos set Disponibilidad = 'Disponible' where Cantidad > 0 " +
                "Select * from Equipos";
            GV_Agregar.DataSource = ac.Actualizar_gridview(consulta);
        }

        private void frmAgregarEquipo_Load(object sender, EventArgs e)
        {
            string consulta = "Update equipos set Disponibilidad = 'Agotado' where Cantidad = 0 " +
                "Update equipos set Disponibilidad = 'Disponible' where Cantidad > 0 " +
                "Select * from Equipos";
            GV_Agregar.DataSource = ac.Actualizar_gridview(consulta);
        }

        private void btnBuscarEquipo_Click(object sender, EventArgs e)
        {
            GV_Agregar.DataSource = bd.BuscarPorCodigo(Convert.ToInt32(txtCodigo.Text));
            var registro = bd.BuscarPorCodigo(Convert.ToInt64(txtCodigo.Text));
            foreach (var dato in registro)
            {
                txtDescripcion.Text = dato.Descripción;
            }
        }

        private void frmAgregarEquipo_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
            txtCantidad.Text = "";
            txtCodigo.Text = "";
            txtDescripcion.Text = "";
        }
    }
}
