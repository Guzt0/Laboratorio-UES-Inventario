using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laboratorio_UES_Inventario
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();

        public void Actualizar_gridview()
        {
            string consulta = "Update equipos set Disponibilidad = 'Agotado' where Cantidad = 0 " +
                "Update equipos set Disponibilidad = 'Disponible' where Cantidad > 0 " +
                "Select * from Equipos";
            SqlDataAdapter adap = new SqlDataAdapter(consulta, bd.Connection.ConnectionString);
            DataTable tabla = new DataTable();
            adap.Fill(tabla);
            GV_Equipos.DataSource = tabla;
        }

        private void GV_Equipos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Actualizar_gridview();
        }

        private void vScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void j_Click(object sender, EventArgs e)
        {

        }

        private void mitmAñadirSolicitud_Click(object sender, EventArgs e)
        {

        }

        private void mitmCancelarSolicitud_Click(object sender, EventArgs e)
        {

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Actualizar_gridview();
        }
    }
}
