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
                        txtNombreAlumno.Text = dato.Nombre + " " + dato.Apellido_Paterno + " " + dato.Apellido_Materno;
                        txtCarreraAlumno.Text = dato.Carrera;
                    }
                }
                else
                {
                    MessageBox.Show(msj, "Error", MessageBoxButtons.OK);
                    txtCarreraAlumno.Text = "";
                    txtNombreAlumno.Text = "";
                }
            }
            else
            {
                MessageBox.Show("Expediente erroneo", "Error", MessageBoxButtons.OK);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            ag.Show();
            ag.actualizar_grid();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            string cantidad = ventanaEliminar.Show();
            int num = 0;
            if (int.TryParse(cantidad, out num) == true) //Comprueba que el texto sea un número
            {
                num = Convert.ToInt32(cantidad);
                if (num >= 1)
                {
                    bd.Eliminar_Equipo_De_Solicitud(Convert.ToInt64(GV_Solicitud.CurrentRow.Cells[0].Value), num);
                    actualizar_grid();
                }
            }
        }

        private void btnCompletar_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(txtExpediente.Text) || String.IsNullOrEmpty(txtNombreAlumno.Text))
            {
                string mensaje = "El Expediente es erroneo" + "\r\n" + "\r\n" +
                    "Por favor insertarlo conrrectamente y dar click en 'Buscar' nuevamente";
                MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK);
            }
            else
            {
                string nombre = "", carrera = "", msj = "";
                var registro = bd.BuscarPorExpediente(Convert.ToInt64(txtExpediente.Text), ref msj);
                bool existe = registro.Any();
                registro = bd.BuscarPorExpediente(Convert.ToInt64(txtExpediente.Text), ref msj);
                foreach (var dato in registro)
                {
                    nombre = dato.Nombre + " " + dato.Apellido_Paterno + " " + dato.Apellido_Materno;
                    carrera = dato.Carrera;
                }
                if (nombre == txtNombreAlumno.Text && carrera == txtCarreraAlumno.Text) //comprueba que el nombre escrito sea igual a de la base de datos consultada
                {
                    if (GV_Solicitud.Rows.Count == 0 && existe == false) //Comprueba que no este vacia la tabla y que el alumno exista
                    {
                        MessageBox.Show("La Tabla está vacía y/o expediente erroneo.", "Error", MessageBoxButtons.OK);
                    }
                    else
                    {
                        bd.Agregar_Solicitud(Convert.ToInt64(txtExpediente.Text));
                        MessageBox.Show("Se ha completado la solicitud con exito", "", MessageBoxButtons.OK);
                        this.Hide();
                        txtCarreraAlumno.Text = "";
                        txtExpediente.Text = "";
                        txtNombreAlumno.Text = "";
                    }
                }
                else
                {
                    MessageBox.Show("La información no coincide con el expediente del alumno", "", MessageBoxButtons.OK);
                }
            }
        }

        private void frmSolicitud_Activated(object sender, EventArgs e)
        {
            actualizar_grid();
        }

        private void frmSolicitud_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
        }

        public void actualizar_grid()
        {
            string consulta = "Select Codigo, Descripción, Cantidad from MaterialSolicitado";
            GV_Solicitud.DataSource = ac.Actualizar_gridview(consulta);
        }

        public static class ventanaEliminar
        {
            public static string Show()
            {
                Form inputForm = new Form()
                {
                    Width = 250,
                    Height = 175
                };
                inputForm.Text = "Cantidad";
                inputForm.StartPosition = FormStartPosition.CenterScreen;
                Label promptLabel = new Label() { Left = 40, Top = 20, Width = 200, Text = "¿Qué cantidad quiere eliminar?" };
                TextBox textBox = new TextBox() { Left = 40, Top = 50, Width = 150, Text = "0" };
                Button okButton = new Button() { Text = "Aceptar", Left = 40, Width = 60, Top = 90, DialogResult = DialogResult.OK };
                Button cancelButton = new Button() { Text = "Cancelar", Left = 120, Width = 60, Top = 90, DialogResult = DialogResult.Cancel };
                inputForm.Controls.Add(promptLabel);
                inputForm.Controls.Add(textBox);
                inputForm.Controls.Add(okButton);
                inputForm.Controls.Add(cancelButton);
                inputForm.AcceptButton = okButton;
                inputForm.CancelButton = cancelButton;

                DialogResult result = inputForm.ShowDialog();
                if (result == DialogResult.OK)
                {
                    return textBox.Text;
                }
                else
                {
                    return "";
                }
            }
        }

    }
}
