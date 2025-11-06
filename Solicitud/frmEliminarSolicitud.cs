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
    public partial class frmEliminarSolicitud : Form
    {
        public frmEliminarSolicitud()
        {
            InitializeComponent();
        }

        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();
        Actualizar ac = new Actualizar();

        private void btnBuscarExpediente_Click(object sender, EventArgs e)
        {
            long numEjem = 0;
            if (long.TryParse(txtExpediente.Text, out numEjem))
            {
                string msj = "";
                var registro = bd.BuscarPorExpediente(Convert.ToInt64(txtExpediente.Text), ref msj);
                bool existe = registro.Any();
                if (existe == true)
                {
                    registro = bd.BuscarPorExpediente(Convert.ToInt64(txtExpediente.Text), ref msj);
                    foreach (var dato in registro)
                    {
                        txtNombreAlumno.Text = dato.Nombre;
                        txtCarreraAlumno.Text = dato.Carrera;
                    }
                    string consulta = "select IDSolicitud, Fecha, Count(IDSolicitud) as 'Cantidad de material o equipo' " +
                        "from Solicitud where IDAlumno = " + txtExpediente.Text + "group by IDSolicitud, Fecha";
                    GV_SolicitudEliminar.DataSource = ac.Actualizar_gridview(consulta);
                }
                else
                {
                    MessageBox.Show(msj, "Error", MessageBoxButtons.OK);
                    txtCarreraAlumno.Text = "";
                    txtNombreAlumno.Text = "";
                    GV_SolicitudEliminar.DataSource = "";
                }
            }
        }

        private void frmEliminarSolicitud_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        private void GV_SolicitudEliminar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            long numSolicitud = Convert.ToInt64(GV_SolicitudEliminar.CurrentRow.Cells[0].Value);
            MostarEquipos(numSolicitud);
        }

        public void MostarEquipos(long numSolicitud)
        {
            string consulta = "";
            Form Tabla_de_equipos = new Form()
            {
                Width = 500,
                Height = 350
            };
            Tabla_de_equipos.Text = "Consulta de Equipos";
            Tabla_de_equipos.StartPosition = FormStartPosition.CenterScreen;

            Label lblEquipos = new Label() { Left = 40, Top = 26, Width = 140, Text = "Equipos de la Solicitud "+numSolicitud+":" };
            Button btnEquipos = new Button() { Left = 342, Top = 20, Width = 100, Text = "Cancelar Solicitud" };

            Tabla_de_equipos.Controls.Add(lblEquipos);
            Tabla_de_equipos.Controls.Add(btnEquipos);

            DataGridView dgvTabla_de_equipos = new DataGridView()
            {
                Left = 40,
                Top = 60,
                Width = 400,
                Height = 200,
                RowHeadersVisible = false,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize,
                MultiSelect = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false,
                AllowUserToOrderColumns = false,
                AllowUserToResizeRows = false,
                AllowDrop = false,
                AllowUserToResizeColumns = false,
                AllowUserToDeleteRows = false
            };

            btnEquipos.Click += Clic;

            void Clic(object sender, EventArgs e)
            {
                DialogResult result = MessageBox.Show("¿Estás seguro de querer cancelar esta solicitud?",
                "Cancelar solicitud", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    int Max = dgvTabla_de_equipos.RowCount;
                    for (int i = 0; i < Max; i++)
                    {
                        bd.Devolución_de_equipos_cancelados(numSolicitud, Convert.ToInt64(dgvTabla_de_equipos.Rows[i].Cells[0].Value));
                    }
                    bd.Eliminar_Solicitud(numSolicitud);
                    consulta = "select IDSolicitud, Fecha, Count(IDSolicitud) as 'Cantidad de material o equipo' " +
                        "from Solicitud where IDAlumno = " + txtExpediente.Text + "group by IDSolicitud, Fecha";
                    GV_SolicitudEliminar.DataSource = ac.Actualizar_gridview(consulta);
                    MessageBox.Show("¡Solicitud Cancelada!");
                    Tabla_de_equipos.Hide();
                }
            }


            consulta = "Select S.IDEquipo, S.Cantidad, E.Descripción " +
                "from Solicitud S " +
                "inner join equipos E " +
                "on S.IDEquipo = E.Codigo " +
                "where S.IDSolicitud = " + numSolicitud;
            dgvTabla_de_equipos.DataSource = ac.Actualizar_gridview(consulta);

            Tabla_de_equipos.Controls.Add(dgvTabla_de_equipos);
            Tabla_de_equipos.ShowDialog();
        }
        
    }
}
