using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio_UES_Inventario.Inventario_Formularios
{
    public partial class frmHistorialSolicitud : Form
    {
        public frmHistorialSolicitud()
        {
            InitializeComponent();
        }

        Actualizar ac = new Actualizar();

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string consulta = "";
            if (string.IsNullOrEmpty(txtExpediente.Text))
            {
                MessageBox.Show("Campo Nombre vacío.");
            }
            else if (dtpFechaInicio.Checked)
            {
                consulta = "select * from Historial where IDAlumno = "+txtExpediente.Text+" and Fecha";
            }
            dgvHistorialSolicitud.DataSource = ac.Actualizar_gridview(consulta);
        }

        public void actualizar_grid()
        {
            string consulta = "select * from Historial";
            dgvHistorialSolicitud.DataSource = ac.Actualizar_gridview(consulta);
        }

        private void frmHistorialSolicitud_Load(object sender, EventArgs e)
        {
            actualizar_grid();
        }
    }
}
