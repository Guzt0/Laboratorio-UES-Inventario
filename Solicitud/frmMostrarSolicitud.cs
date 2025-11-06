using Laboratorio_UES_Inventario.Solicitud;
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
    public partial class frmMostrarSolicitud : Form
    {
        public frmMostrarSolicitud()
        {
            InitializeComponent();
        }

        Actualizar ac = new Actualizar();
        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();

        private void btnBuscarExpediente_Click(object sender, EventArgs e)
        {
            long numEjem = 0;
            if (long.TryParse(txtExpediente.Text, out numEjem)) //Comprueba que lo escrito sean numeros
            {
                string msj = "";
                var registro = bd.BuscarPorExpediente(Convert.ToInt64(txtExpediente.Text), ref msj);
                bool existe = registro.Any();
                if (existe == true) //Se comprueba primero que el exista
                {
                    registro = bd.BuscarPorExpediente(Convert.ToInt64(txtExpediente.Text), ref msj); //A partir de aquí si existe busca la info del alumno 
                    foreach (var dato in registro)
                    {
                        txtNombreAlumno.Text = dato.Nombre;
                        txtCarreraAlumno.Text = dato.Carrera;
                    }
                    string consulta = "select IDSolicitud, Fecha, Count(IDSolicitud) as 'Numero de materiales o equipo' " +
                        "from Solicitud where IDAlumno = "+ txtExpediente.Text +"group by IDSolicitud, Fecha";
                    GV_MostrarSolicitud.DataSource = ac.Actualizar_gridview(consulta); //Consulta para rellenar la tabla
                }
                else
                {
                    MessageBox.Show(msj, "Error", MessageBoxButtons.OK);
                    txtCarreraAlumno.Text = "";
                    txtNombreAlumno.Text = "";
                    GV_MostrarSolicitud.DataSource = "";
                }
            }
        }

        private void frmMostrarSolicitud_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
            txtExpediente.Text = "";
        }

        public void Actualizar_grid()
        {
            string consulta = "select S.IDSolicitud, A.Nombre, " +
                "Count(IDSolicitud) as 'Numero de materiales y/o equipo', " +
                "SUM(Cantidad) as 'Cantidad Total', S.Fecha " +
                "from Solicitud S " +
                "inner join Alumnos A " +
                "on S.IDAlumno = A.Expediente " +
                "group by S.IDSolicitud, S.Fecha, A.Nombre";
            GV_MostrarSolicitud.DataSource = ac.Actualizar_gridview(consulta);
        }

        private void btnMostrarTodoSoli_Click(object sender, EventArgs e)
        {
            Actualizar_grid();
        }

        private void frmMostrarSolicitud_Load(object sender, EventArgs e)
        {
            Actualizar_grid();
        }

        private void GV_MostrarSolicitud_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            long ID = Convert.ToInt64(GV_MostrarSolicitud.CurrentRow.Cells[0].Value);
            frmCerrarSolicitud c = new frmCerrarSolicitud(ID);
            c.ShowDialog();
        }

        private void btnBuscarPorNombre_Click(object sender, EventArgs e)
        {
            string consulta = "select S.IDSolicitud, CONCAT(A.Nombre, ' ', A.Apellido_Paterno, ' ', A.Apellido_Materno) as Nombre, S.Fecha, Count(IDSolicitud) as 'Cantidad de material o equipo', SUM(Cantidad) as 'Cantidad Total' " +
                        "from Solicitud S " +
                        "inner join Alumnos A " +
                        "on S.IDAlumno = A.Expediente " +
                        "where A.Nombre LIKE '%" + txtNombreAlumno.Text + "%' " +
                        "OR A.Apellido_Paterno LIKE '%" + txtNombreAlumno.Text + "%' " +
                        "OR A.Apellido_Materno LIKE '%" + txtNombreAlumno.Text + "%' " +
                        "group by IDSolicitud, Fecha, Nombre, Apellido_Paterno, Apellido_Materno";
            GV_MostrarSolicitud.DataSource = ac.Actualizar_gridview(consulta);
        }
    }
}
