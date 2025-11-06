using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio_UES_Inventario.Solicitud
{
    public partial class frmCerrarSolicitud : Form
    {
        
        public frmCerrarSolicitud(long ID)
        {
            InitializeComponent();
            id = ID;
        }

        long id;
        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();
        Actualizar ac = new Actualizar();

        private void dgvCerrarSolicitud_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            txtDescripción.Text = dgvCerrarSolicitud.CurrentRow.Cells[2].Value.ToString();
            txtCantidad.Text = dgvCerrarSolicitud.CurrentRow.Cells[1].Value.ToString();
        }

        private void frmCerrarSolicitud_Load(object sender, EventArgs e)
        {
            string consulta = "Select S.IDEquipo, S.Cantidad, E.Descripción " +
                "from Solicitud S " +
                "inner join equipos E " +
                "on S.IDEquipo = E.Codigo " +
                "where S.IDSolicitud = "+id;
            dgvCerrarSolicitud.DataSource = ac.Actualizar_gridview(consulta);
            cbxEstados.SelectedIndex = 0;
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {
            long IDEquipo = Convert.ToInt64(dgvCerrarSolicitud.CurrentRow.Cells[0].Value),
            IDSolicitud = id;
            int Cantidad = Convert.ToInt32(txtCantidad.Text);
            string Estado = cbxEstados.SelectedItem.ToString(), msj = "";
            bd.Devolver_Equipo(IDEquipo, IDSolicitud, Cantidad, Estado, ref msj);
            MessageBox.Show(msj);
            string consulta = "Select S.IDEquipo, S.Cantidad, E.Descripción " +
                "from Solicitud S " +
                "inner join equipos E " +
                "on S.IDEquipo = E.Codigo " +
                "where S.IDSolicitud = " + id;
            dgvCerrarSolicitud.DataSource = ac.Actualizar_gridview(consulta);
        }

        private void cbxEstados_SelectedIndexChanged(object sender, EventArgs e)
        {
            int Seleccionado = cbxEstados.SelectedIndex;
            switch (Seleccionado)
            {
                case 0:
                    cbxEstados.BackColor = Color.Lime;
                    break;
                case 1:
                    cbxEstados.BackColor = Color.Red;
                    break;
                case 2:
                    cbxEstados.BackColor = Color.Yellow;
                    break;
            }
        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {
            long numCantidad;
            if (long.TryParse(txtCantidad.Text, out numCantidad) == true || string.IsNullOrEmpty(txtCantidad.Text) == true || txtCantidad.Text == "0" || txtCantidad.Text == "")
            {

            }
            else
            {
                MessageBox.Show("Solo numeros por favor");
                txtCantidad.Text = "";
            }
        }

        private void btnDevolverTodo_Click(object sender, EventArgs e)
        {

        }
    }
}
