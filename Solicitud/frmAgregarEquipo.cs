using System;
using System.Windows.Forms;
using System.Linq;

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
            int numEjem = 0;
            string msj = "";
            if (int.TryParse(txtCantidad.Text, out numEjem) && string.IsNullOrEmpty(txtDescripcion.Text) == false) //Comprueba si se puede convertir a numero
            {
                bd.Agregar_Material_Solicitado(Convert.ToInt64(txtCodigo.Text), Convert.ToInt32(txtCantidad.Text), ref msj);
                if (string.IsNullOrEmpty(msj)) {
                    this.Hide();
                    txtCantidad.Text = "";
                    txtCodigo.Text = "";
                    txtDescripcion.Text = "";
                    actualizar_grid();
                }
                else
                {
                    MessageBox.Show("La Cantidad está fuera del rango.", "Error", MessageBoxButtons.OK);
                }
            }
            else
            {
                MessageBox.Show("Equipo no existente.", "Error", MessageBoxButtons.OK);
                txtCodigo.Text = "";
                txtDescripcion.Text = "";
            }
        }

        private void btnMostrarTodo_Click(object sender, EventArgs e)
        {
            actualizar_grid();
        }

        private void frmAgregarEquipo_Load(object sender, EventArgs e)
        {
            actualizar_grid();
        }

        private void btnBuscarEquipo_Click(object sender, EventArgs e)
        {
            long numEjem = 0;
            if (long.TryParse(txtCodigo.Text, out numEjem))
            {
                string msj = "";
                var registro = bd.BuscarPorCodigo(Convert.ToInt64(txtCodigo.Text), ref msj);
                bool existe = registro.Any();
                if (existe == true)
                {
                    registro = bd.BuscarPorCodigo(Convert.ToInt64(txtCodigo.Text), ref msj);
                    foreach (var dato in registro)
                    {
                        txtDescripcion.Text = dato.Descripción;
                    }
                    GV_Agregar.DataSource = bd.BuscarPorCodigo(Convert.ToInt32(txtCodigo.Text), ref msj);
                }
                else
                {
                    MessageBox.Show(msj, "Error", MessageBoxButtons.OK);
                    txtDescripcion.Text = "";
                }
            }
        }

        private void frmAgregarEquipo_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
            txtCantidad.Text = "";
            txtCodigo.Text = "";
            txtDescripcion.Text = "";
            actualizar_grid();
        }

        private void frmAgregarEquipo_Enter(object sender, EventArgs e)
        {

        }

        public void actualizar_grid()
        {
            string consulta = "Update equipos set Disponibilidad = 'Agotado' where Cantidad = 0 " +
                "Update equipos set Disponibilidad = 'Disponible' where Cantidad > 0 " +
                "Select * from equipos";
            GV_Agregar.DataSource = ac.Actualizar_gridview(consulta);
        }
    }
}
