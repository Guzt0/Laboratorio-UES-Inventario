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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Laboratorio_UES_Inventario
{
    public partial class frmMaterial : Form
    {
        public frmMaterial(int Modo)
        {
            InitializeComponent();
            modo = Modo;
        }
        int modo;

        System.Drawing.Point locAgregar, locEliminar, locModificar;
        bdLaboratorioUESDataContext bd = new bdLaboratorioUESDataContext();
        Actualizar ac = new Actualizar();
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            bd.Agrega_Material(Convert.ToInt64(txtCodigo.Text), txtNombre.Text, Convert.ToInt32(txtCantidad.Text));
            string consulta = "Select * from Equipos";
            GV_AgregarMaterial.DataSource = ac.Actualizar_gridview(consulta);
            txtCodigo.Text = "";
            txtCantidad.Text = "";
            txtNombre.Text = "";
        }

        private void frmAgregarMaterial_Activated(object sender, EventArgs e)
        {
            string consulta = "Select * from Equipos";
            GV_AgregarMaterial.DataSource = ac.Actualizar_gridview(consulta);
        }

        private void frmAgregarMaterial_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Hide();
            btnAgregar.Location = locAgregar;
            btnEliminarMaterial.Location = locEliminar;
            btnModificarMaterial.Location = locModificar;
            btnAgregar.Visible = true;
            btnEliminarMaterial.Visible = true;
            btnModificarMaterial.Visible = true;
        }

        private void btnEliminarMaterial_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Estás seguro de querer eliminar este Equipo/Material?",
                "Eliminar Equipo/Material", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bd.Eliminar_Material(Convert.ToInt64(txtCodigo.Text));
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            GV_AgregarMaterial.DataSource = bd.Buscar_Por_Descripcion(txtBuscador.Text);
        }

        private void GV_AgregarMaterial_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (modo == 2)
            {
                txtCodigo.Text = Convert.ToString(GV_AgregarMaterial.CurrentRow.Cells[0].Value);
                txtNombre.Text = Convert.ToString(GV_AgregarMaterial.CurrentRow.Cells[1].Value);
            }
            else if(modo == 3)
            {
                txtCodigo.Text = Convert.ToString(GV_AgregarMaterial.CurrentRow.Cells[0].Value);
                txtNombre.Text = Convert.ToString(GV_AgregarMaterial.CurrentRow.Cells[1].Value);
                txtCantidad.Text = Convert.ToString(GV_AgregarMaterial.CurrentRow.Cells[2].Value);
            }
        }

        private void btnModificarMaterial_Click(object sender, EventArgs e)
        {
            
        }

        private void frmAgregarMaterial_Load(object sender, EventArgs e)
        {
            this.GuardarPosicionesBotones();
            switch (modo)
            {
                case 1:
                    this.Text = "Agregar Equipo";
                    btnAgregar.Visible = true;
                    btnEliminarMaterial.Visible = false;
                    btnModificarMaterial.Visible = false;
                    lblBuscador.Visible = false;
                    txtBuscador.Visible = false;
                    break;
                case 2:
                    this.Text = "Eliminar Equipo";
                    this.Width = 730;
                    //GV_AgregarMaterial.Location = new Point(GV_AgregarMaterial.Location.X +45, GV_AgregarMaterial.Location.Y);
                    btnAgregar.Visible = false;
                    btnEliminarMaterial.Visible = true;
                    txtNombre.ReadOnly = true;
                    btnEliminarMaterial.Location = txtCantidad.Location;
                    //btnBuscar.Location = txtCodigo.Location;
                    //btnBuscar.Location = new Point(btnBuscar.Location.X + 110, btnBuscar.Location.Y);
                    btnBuscar.Visible = true;
                    btnModificarMaterial.Visible = false;
                    btnMostrarTodo.Location = new Point(btnMostrarTodo.Location.X + 47, btnMostrarTodo.Location.Y);
                    btnMostrarTodo.Visible = true;
                    txtCantidad.Visible = false;
                    lblCantidad.Visible = false;
                    break;
                case 3:
                    this.Text = "Modificar Equipo";
                    btnAgregar.Visible = false;
                    btnBuscar.Visible = true;
                    btnEliminarMaterial.Visible = false;
                    btnModificarMaterial.Location = btnAgregar.Location;
                    btnModificarMaterial.Visible = true;
                    btnMostrarTodo.Visible = true;
                    break;
            }
        }

        private void GuardarPosicionesBotones()
        {
            locAgregar = btnAgregar.Location;
            locModificar = btnModificarMaterial.Location;
            locEliminar = btnEliminarMaterial.Location;
        }
    }
}
