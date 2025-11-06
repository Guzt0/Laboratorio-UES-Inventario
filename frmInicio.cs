using Laboratorio_UES_Inventario.Inventario_Formularios;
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
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();
        }

        int modo;
        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();
        Actualizar ac = new Actualizar();

        public void Actualizar_gridview()
        {
            string consulta = "Select * from Equipos";
            GV_Equipos.DataSource = ac.Actualizar_gridview(consulta);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Actualizar_gridview();
        }

        private void mitmAñadirSolicitud_Click(object sender, EventArgs e)
        {
            frmSolicitud Solicitud = new frmSolicitud();
            Solicitud.ShowDialog();
        }

        private void mitmCancelarSolicitud_Click(object sender, EventArgs e)
        {
            frmEliminarSolicitud Eliminar = new frmEliminarSolicitud();
            Eliminar.ShowDialog();
        }

        private void frmInicio_Activated(object sender, EventArgs e)
        {
            
        }

        private void mitmAgregarMaterial_Click(object sender, EventArgs e)
        {
            modo = 1;
            this.AbrirFormAgregarMaterial(modo);
        }

        private void mostrarSolicitudToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMostrarSolicitud Mostrar = new frmMostrarSolicitud();
            Mostrar.ShowDialog();
        }

        private void frmInicio_Enter(object sender, EventArgs e)
        {
            string consulta = "Select * from Equipos";
            GV_Equipos.DataSource = ac.Actualizar_gridview(consulta);
        }

        private void mitmEliminarMaterial_Click(object sender, EventArgs e)
        {
            modo = 2;
            this.AbrirFormAgregarMaterial(modo);
        }

        private void AbrirFormAgregarMaterial(int modo)
        {
            frmMaterial form = new frmMaterial(modo);
            form.ShowDialog();
        }

        private void abrirFormAlumnos(int modo)
        {
            frmAlumnos alumnos = new frmAlumnos(modo);
            alumnos.ShowDialog();
        }

        private void modificarEquipoYoMaterialToolStripMenuItem_Click(object sender, EventArgs e)
        {
            modo = 3;
            this.AbrirFormAgregarMaterial(modo);
        }

        private void mitmAgregarAlumno_Click(object sender, EventArgs e)
        {
            modo = 1;
            this.abrirFormAlumnos(modo);
        }

        private void mitmEliminarAlumno_Click(object sender, EventArgs e)
        {
            modo = 2;
            this.abrirFormAlumnos(modo);
        }

        private void mitmModificarAlumno_Click(object sender, EventArgs e)
        {
            modo = 3;
            this.abrirFormAlumnos(modo);
        }

        private void historialDeSolicitudesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmHistorialSolicitud his = new frmHistorialSolicitud();
            his.ShowDialog();
        }
    }
}
