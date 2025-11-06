
namespace Laboratorio_UES_Inventario
{
    partial class frmInicio
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.solicitudToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmAñadirSolicitud = new System.Windows.Forms.ToolStripMenuItem();
            this.mostrarSolicitudToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmCancelarSolicitud = new System.Windows.Forms.ToolStripMenuItem();
            this.inventarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmAgregarMaterial = new System.Windows.Forms.ToolStripMenuItem();
            this.modificarEquipoYoMaterialToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmEliminarMaterial = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmReabastecerEquipoOMaterial = new System.Windows.Forms.ToolStripMenuItem();
            this.alumnosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmAgregarAlumno = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmEliminarAlumno = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmModificarAlumno = new System.Windows.Forms.ToolStripMenuItem();
            this.historialDeSolicitudesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label1 = new System.Windows.Forms.Label();
            this.GV_Equipos = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GV_Equipos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.solicitudToolStripMenuItem,
            this.inventarioToolStripMenuItem,
            this.alumnosToolStripMenuItem,
            this.historialDeSolicitudesToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(736, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // solicitudToolStripMenuItem
            // 
            this.solicitudToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mitmAñadirSolicitud,
            this.mostrarSolicitudToolStripMenuItem,
            this.mitmCancelarSolicitud});
            this.solicitudToolStripMenuItem.Name = "solicitudToolStripMenuItem";
            this.solicitudToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.solicitudToolStripMenuItem.Text = "Solicitud";
            // 
            // mitmAñadirSolicitud
            // 
            this.mitmAñadirSolicitud.Name = "mitmAñadirSolicitud";
            this.mitmAñadirSolicitud.Size = new System.Drawing.Size(216, 22);
            this.mitmAñadirSolicitud.Text = "Anadir Solicitud";
            this.mitmAñadirSolicitud.Click += new System.EventHandler(this.mitmAñadirSolicitud_Click);
            // 
            // mostrarSolicitudToolStripMenuItem
            // 
            this.mostrarSolicitudToolStripMenuItem.Name = "mostrarSolicitudToolStripMenuItem";
            this.mostrarSolicitudToolStripMenuItem.Size = new System.Drawing.Size(216, 22);
            this.mostrarSolicitudToolStripMenuItem.Text = "Mostrar Solicitudes Activas";
            this.mostrarSolicitudToolStripMenuItem.Click += new System.EventHandler(this.mostrarSolicitudToolStripMenuItem_Click);
            // 
            // mitmCancelarSolicitud
            // 
            this.mitmCancelarSolicitud.Name = "mitmCancelarSolicitud";
            this.mitmCancelarSolicitud.Size = new System.Drawing.Size(216, 22);
            this.mitmCancelarSolicitud.Text = "Calcelar Solicitud";
            this.mitmCancelarSolicitud.Click += new System.EventHandler(this.mitmCancelarSolicitud_Click);
            // 
            // inventarioToolStripMenuItem
            // 
            this.inventarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mitmAgregarMaterial,
            this.modificarEquipoYoMaterialToolStripMenuItem,
            this.mitmEliminarMaterial,
            this.mitmReabastecerEquipoOMaterial});
            this.inventarioToolStripMenuItem.Name = "inventarioToolStripMenuItem";
            this.inventarioToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
            this.inventarioToolStripMenuItem.Text = "Inventario";
            // 
            // mitmAgregarMaterial
            // 
            this.mitmAgregarMaterial.Name = "mitmAgregarMaterial";
            this.mitmAgregarMaterial.Size = new System.Drawing.Size(189, 22);
            this.mitmAgregarMaterial.Text = "Agregar Producto";
            this.mitmAgregarMaterial.Click += new System.EventHandler(this.mitmAgregarMaterial_Click);
            // 
            // modificarEquipoYoMaterialToolStripMenuItem
            // 
            this.modificarEquipoYoMaterialToolStripMenuItem.Name = "modificarEquipoYoMaterialToolStripMenuItem";
            this.modificarEquipoYoMaterialToolStripMenuItem.Size = new System.Drawing.Size(189, 22);
            this.modificarEquipoYoMaterialToolStripMenuItem.Text = "Modificar Producto";
            this.modificarEquipoYoMaterialToolStripMenuItem.Click += new System.EventHandler(this.modificarEquipoYoMaterialToolStripMenuItem_Click);
            // 
            // mitmEliminarMaterial
            // 
            this.mitmEliminarMaterial.Name = "mitmEliminarMaterial";
            this.mitmEliminarMaterial.Size = new System.Drawing.Size(189, 22);
            this.mitmEliminarMaterial.Text = "Eliminar Producto";
            this.mitmEliminarMaterial.Click += new System.EventHandler(this.mitmEliminarMaterial_Click);
            // 
            // mitmReabastecerEquipoOMaterial
            // 
            this.mitmReabastecerEquipoOMaterial.Name = "mitmReabastecerEquipoOMaterial";
            this.mitmReabastecerEquipoOMaterial.Size = new System.Drawing.Size(189, 22);
            this.mitmReabastecerEquipoOMaterial.Text = "Reabastecer Producto";
            // 
            // alumnosToolStripMenuItem
            // 
            this.alumnosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mitmAgregarAlumno,
            this.mitmEliminarAlumno,
            this.mitmModificarAlumno});
            this.alumnosToolStripMenuItem.Name = "alumnosToolStripMenuItem";
            this.alumnosToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.alumnosToolStripMenuItem.Text = "Alumnos";
            // 
            // mitmAgregarAlumno
            // 
            this.mitmAgregarAlumno.Name = "mitmAgregarAlumno";
            this.mitmAgregarAlumno.Size = new System.Drawing.Size(171, 22);
            this.mitmAgregarAlumno.Text = "Agregar Alumno";
            this.mitmAgregarAlumno.Click += new System.EventHandler(this.mitmAgregarAlumno_Click);
            // 
            // mitmEliminarAlumno
            // 
            this.mitmEliminarAlumno.Name = "mitmEliminarAlumno";
            this.mitmEliminarAlumno.Size = new System.Drawing.Size(171, 22);
            this.mitmEliminarAlumno.Text = "Eliminar Alumno";
            this.mitmEliminarAlumno.Click += new System.EventHandler(this.mitmEliminarAlumno_Click);
            // 
            // mitmModificarAlumno
            // 
            this.mitmModificarAlumno.Name = "mitmModificarAlumno";
            this.mitmModificarAlumno.Size = new System.Drawing.Size(171, 22);
            this.mitmModificarAlumno.Text = "Modificar Alumno";
            this.mitmModificarAlumno.Click += new System.EventHandler(this.mitmModificarAlumno_Click);
            // 
            // historialDeSolicitudesToolStripMenuItem
            // 
            this.historialDeSolicitudesToolStripMenuItem.Name = "historialDeSolicitudesToolStripMenuItem";
            this.historialDeSolicitudesToolStripMenuItem.Size = new System.Drawing.Size(139, 20);
            this.historialDeSolicitudesToolStripMenuItem.Text = "Historial de Solicitudes";
            this.historialDeSolicitudesToolStripMenuItem.Click += new System.EventHandler(this.historialDeSolicitudesToolStripMenuItem_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Lista de Productos Disponibles";
            // 
            // GV_Equipos
            // 
            this.GV_Equipos.AllowUserToAddRows = false;
            this.GV_Equipos.AllowUserToDeleteRows = false;
            this.GV_Equipos.AllowUserToResizeColumns = false;
            this.GV_Equipos.AllowUserToResizeRows = false;
            this.GV_Equipos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GV_Equipos.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.GV_Equipos.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.GV_Equipos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GV_Equipos.Location = new System.Drawing.Point(12, 62);
            this.GV_Equipos.MultiSelect = false;
            this.GV_Equipos.Name = "GV_Equipos";
            this.GV_Equipos.ReadOnly = true;
            this.GV_Equipos.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.GV_Equipos.RowHeadersVisible = false;
            this.GV_Equipos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.GV_Equipos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GV_Equipos.Size = new System.Drawing.Size(699, 276);
            this.GV_Equipos.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Laboratorio_UES_Inventario.Properties.Resources.Logo3;
            this.pictureBox1.Location = new System.Drawing.Point(644, 344);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(67, 94);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // frmInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(736, 450);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GV_Equipos);
            this.Controls.Add(this.menuStrip1);
            this.MaximumSize = new System.Drawing.Size(752, 489);
            this.MinimumSize = new System.Drawing.Size(752, 489);
            this.Name = "frmInicio";
            this.Text = "Gestor de Inventario";
            this.Activated += new System.EventHandler(this.frmInicio_Activated);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Enter += new System.EventHandler(this.frmInicio_Enter);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GV_Equipos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem solicitudToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mitmAñadirSolicitud;
        private System.Windows.Forms.ToolStripMenuItem mitmCancelarSolicitud;
        private System.Windows.Forms.ToolStripMenuItem inventarioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mitmAgregarMaterial;
        private System.Windows.Forms.ToolStripMenuItem mitmEliminarMaterial;
        private System.Windows.Forms.ToolStripMenuItem alumnosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem mitmAgregarAlumno;
        private System.Windows.Forms.ToolStripMenuItem mitmEliminarAlumno;
        private System.Windows.Forms.ToolStripMenuItem mostrarSolicitudToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripMenuItem modificarEquipoYoMaterialToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ToolStripMenuItem mitmModificarAlumno;
        private System.Windows.Forms.DataGridView GV_Equipos;
        private System.Windows.Forms.ToolStripMenuItem mitmReabastecerEquipoOMaterial;
        private System.Windows.Forms.ToolStripMenuItem historialDeSolicitudesToolStripMenuItem;
    }
}

