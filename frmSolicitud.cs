using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio_UES_Inventario
{
    public partial class frmSolicitud : Form
    {
        public frmSolicitud()
        {
            InitializeComponent();
        }

        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();
        frmAgregarEquipo ag = new frmAgregarEquipo();
        Actualizar ac = new Actualizar();

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            var registro = bd.BuscarPorExpediente(Convert.ToInt64(txtExpediente.Text));
            foreach (var dato in registro)
            {
                txtNombreAlumno.Text = dato.Nombre;
                txtCarreraAlumno.Text = dato.Carrera;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ag.Show();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {

        }

        private void btnCompletar_Click(object sender, EventArgs e)
        {
            bd.Agregar_Solicitud(Convert.ToInt64(txtExpediente.Text), txtNombreAlumno.Text);
            MessageBox.Show("Se ha completado la solicitud con exito", "", MessageBoxButtons.OK);
            this.Hide();
            txtCarreraAlumno.Text = "";
            txtExpediente.Text = "";
            txtNombreAlumno.Text = "";
        }

        private void frmSolicitud_Activated(object sender, EventArgs e)
        {
            string consulta = "Select Codigo, Descripción, Cantidad from MaterialSolicitado";
            GV_Solicitud.DataSource = ac.Actualizar_gridview(consulta);
        }
    }
}
