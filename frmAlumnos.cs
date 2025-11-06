using Microsoft.Win32;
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
    public partial class frmAlumnos : Form
    {
        public frmAlumnos(int modo)
        {
            Modo = modo;
            InitializeComponent();
        }

        int Modo;
        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string nombreCompleto = txtNombreAlumno.Text+" "+txtApellidoPaterno.Text+" "+txtApellidoMaterno.Text;
            DialogResult result = MessageBox.Show("¿Estás seguro de querer eliminar a este alumno: "+nombreCompleto+"?",
                "Eliminar Alumno", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bd.EliminarAlumnoPorExpediente(Convert.ToInt64(txtExpediente.Text));
            }
        }

        private void frmAlumnos_Load(object sender, EventArgs e)
        {
            switch (Modo)
            {
                case 1:
                    btnEliminar.Visible = false;
                    btnModificar.Visible = false;
                    btnBuscar.Visible = false;
                    txtNombreAlumno.ReadOnly = false;
                    txtApellidoPaterno.ReadOnly = false;
                    txtApellidoMaterno.ReadOnly = false;
                    break;
                case 2:
                    btnEliminar.Location = btnAgregar.Location;
                    btnAgregar .Visible = false;
                    btnModificar.Visible = false;
                    txtNombreAlumno.ReadOnly = true;
                    txtApellidoPaterno.ReadOnly = true;
                    txtApellidoMaterno.ReadOnly = true;
                    cbxCarrera.Enabled = false;
                    break;
                case 3:
                    lblExpediente.Location = new Point(27, 25);
                    txtExpediente.Location = new Point(90,21);
                    btnBuscar.Location = new Point(318,19);
                    btnModificar.Location = new Point(315,220);
                    btnAgregar .Visible = false;
                    btnEliminar.Visible = false;
                    GroupBox gbx = new GroupBox();
                    gbx.Text = "Datos del alumno:";
                    gbx.Location = new Point(30, 55);
                    gbx.Size = new Size(360, 160);
                    this.Controls.Add(gbx);
                    gbx.Controls.Add(lblNombre);
                    gbx.Controls.Add(txtNombreAlumno);
                    lblNombre.Location = new Point(50, 20);
                    txtNombreAlumno.Location = new Point(105, 17);
                    gbx.Controls.Add(lblApellidoPaterno);
                    gbx.Controls.Add(txtApellidoPaterno);
                    lblApellidoPaterno.Location = new Point(10, 53);
                    txtApellidoPaterno.Location = new Point(105, 50);
                    gbx.Controls.Add(lblApellidoMaterno);
                    gbx.Controls.Add(txtApellidoMaterno);
                    lblApellidoMaterno.Location = new Point(10, 90);
                    txtApellidoMaterno.Location = new Point(105, 87);
                    gbx.Controls.Add(lblCarrera);
                    gbx.Controls.Add(cbxCarrera);
                    lblCarrera.Location = new Point(55, 125);
                    cbxCarrera.Location = new Point(105, 120);
                    break;
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            long Expediente = Convert.ToInt64(txtExpediente.Text);
            bd.AgregarAlumno(Expediente, txtNombreAlumno.Text, txtApellidoPaterno.Text, txtApellidoMaterno.Text, cbxCarrera.Text);
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            long Expediente = Convert.ToInt64(txtExpediente.Text);
            bd.ModificarAlumnoPorExpediente(Expediente, txtNombreAlumno.Text, txtApellidoPaterno.Text, txtApellidoMaterno.Text, cbxCarrera.Text);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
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
                    txtApellidoPaterno.Text = dato.Apellido_Paterno;
                    txtApellidoMaterno.Text = dato.Apellido_Materno;
                    cbxCarrera.Text = dato.Carrera;
                }
            }
        }
    }
}
