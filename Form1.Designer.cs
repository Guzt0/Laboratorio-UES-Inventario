
namespace Laboratorio_UES_Inventario
{
    partial class Form1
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
            this.GV_Equipos = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.solicitudToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmAñadirSolicitud = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmCancelarSolicitud = new System.Windows.Forms.ToolStripMenuItem();
            this.inventarioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmAgregarMaterial = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmEliminarMaterial = new System.Windows.Forms.ToolStripMenuItem();
            this.alumnosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmAgregarAlumno = new System.Windows.Forms.ToolStripMenuItem();
            this.mitmEliminarAlumno = new System.Windows.Forms.ToolStripMenuItem();
            this.btnActualizar = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GV_Equipos)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // GV_Equipos
            // 
            this.GV_Equipos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GV_Equipos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GV_Equipos.Location = new System.Drawing.Point(12, 62);
            this.GV_Equipos.Name = "GV_Equipos";
            this.GV_Equipos.ReadOnly = true;
            this.GV_Equipos.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.GV_Equipos.Size = new System.Drawing.Size(699, 169);
            this.GV_Equipos.TabIndex = 0;
            this.GV_Equipos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GV_Equipos_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Lista de Equipos";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.solicitudToolStripMenuItem,
            this.inventarioToolStripMenuItem,
            this.alumnosToolStripMenuItem});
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
            this.mitmCancelarSolicitud});
            this.solicitudToolStripMenuItem.Name = "solicitudToolStripMenuItem";
            this.solicitudToolStripMenuItem.Size = new System.Drawing.Size(65, 20);
            this.solicitudToolStripMenuItem.Text = "Solicitud";
            // 
            // mitmAñadirSolicitud
            // 
            this.mitmAñadirSolicitud.Name = "mitmAñadirSolicitud";
            this.mitmAñadirSolicitud.Size = new System.Drawing.Size(165, 22);
            this.mitmAñadirSolicitud.Text = "Anadir Solicitud";
            this.mitmAñadirSolicitud.Click += new System.EventHandler(this.mitmAñadirSolicitud_Click);
            // 
            // mitmCancelarSolicitud
            // 
            this.mitmCancelarSolicitud.Name = "mitmCancelarSolicitud";
            this.mitmCancelarSolicitud.Size = new System.Drawing.Size(165, 22);
            this.mitmCancelarSolicitud.Text = "Calcelar Solicitud";
            this.mitmCancelarSolicitud.Click += new System.EventHandler(this.mitmCancelarSolicitud_Click);
            // 
            // inventarioToolStripMenuItem
            // 
            this.inventarioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mitmAgregarMaterial,
            this.mitmEliminarMaterial});
            this.inventarioToolStripMenuItem.Name = "inventarioToolStripMenuItem";
            this.inventarioToolStripMenuItem.Size = new System.Drawing.Size(72, 20);
            this.inventarioToolStripMenuItem.Text = "Inventario";
            // 
            // mitmAgregarMaterial
            // 
            this.mitmAgregarMaterial.Name = "mitmAgregarMaterial";
            this.mitmAgregarMaterial.Size = new System.Drawing.Size(224, 22);
            this.mitmAgregarMaterial.Text = "Agregar Equipo y/o Material";
            // 
            // mitmEliminarMaterial
            // 
            this.mitmEliminarMaterial.Name = "mitmEliminarMaterial";
            this.mitmEliminarMaterial.Size = new System.Drawing.Size(224, 22);
            this.mitmEliminarMaterial.Text = "Eliminar Equipo y/o Material";
            // 
            // alumnosToolStripMenuItem
            // 
            this.alumnosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mitmAgregarAlumno,
            this.mitmEliminarAlumno});
            this.alumnosToolStripMenuItem.Name = "alumnosToolStripMenuItem";
            this.alumnosToolStripMenuItem.Size = new System.Drawing.Size(67, 20);
            this.alumnosToolStripMenuItem.Text = "Alumnos";
            // 
            // mitmAgregarAlumno
            // 
            this.mitmAgregarAlumno.Name = "mitmAgregarAlumno";
            this.mitmAgregarAlumno.Size = new System.Drawing.Size(163, 22);
            this.mitmAgregarAlumno.Text = "Agregar Alumno";
            // 
            // mitmEliminarAlumno
            // 
            this.mitmEliminarAlumno.Name = "mitmEliminarAlumno";
            this.mitmEliminarAlumno.Size = new System.Drawing.Size(163, 22);
            this.mitmEliminarAlumno.Text = "Eliminar Alumno";
            // 
            // btnActualizar
            // 
            this.btnActualizar.Location = new System.Drawing.Point(636, 27);
            this.btnActualizar.Name = "btnActualizar";
            this.btnActualizar.Size = new System.Drawing.Size(75, 23);
            this.btnActualizar.TabIndex = 4;
            this.btnActualizar.Text = "Actualizar";
            this.btnActualizar.UseVisualStyleBackColor = true;
            this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(736, 450);
            this.Controls.Add(this.btnActualizar);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GV_Equipos);
            this.Controls.Add(this.menuStrip1);
            this.Name = "Form1";
            this.Text = "Laboratorio UES";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GV_Equipos)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView GV_Equipos;
        private System.Windows.Forms.Label label1;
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
        private System.Windows.Forms.Button btnActualizar;
    }
}

