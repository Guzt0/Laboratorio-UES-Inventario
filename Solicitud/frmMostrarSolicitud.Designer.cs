
namespace Laboratorio_UES_Inventario
{
    partial class frmMostrarSolicitud
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnBuscarExpediente = new System.Windows.Forms.Button();
            this.txtCarreraAlumno = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNombreAlumno = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtExpediente = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.GV_MostrarSolicitud = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnMostrarTodoSoli = new System.Windows.Forms.Button();
            this.btnBuscarPorNombre = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GV_MostrarSolicitud)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnBuscarExpediente
            // 
            this.btnBuscarExpediente.Location = new System.Drawing.Point(476, 36);
            this.btnBuscarExpediente.Name = "btnBuscarExpediente";
            this.btnBuscarExpediente.Size = new System.Drawing.Size(75, 23);
            this.btnBuscarExpediente.TabIndex = 15;
            this.btnBuscarExpediente.Text = "Buscar";
            this.btnBuscarExpediente.UseVisualStyleBackColor = true;
            this.btnBuscarExpediente.Click += new System.EventHandler(this.btnBuscarExpediente_Click);
            // 
            // txtCarreraAlumno
            // 
            this.txtCarreraAlumno.Location = new System.Drawing.Point(195, 110);
            this.txtCarreraAlumno.Name = "txtCarreraAlumno";
            this.txtCarreraAlumno.ReadOnly = true;
            this.txtCarreraAlumno.Size = new System.Drawing.Size(265, 20);
            this.txtCarreraAlumno.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(148, 113);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Carrera";
            // 
            // txtNombreAlumno
            // 
            this.txtNombreAlumno.Location = new System.Drawing.Point(195, 73);
            this.txtNombreAlumno.Name = "txtNombreAlumno";
            this.txtNombreAlumno.Size = new System.Drawing.Size(265, 20);
            this.txtNombreAlumno.TabIndex = 12;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(145, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 11;
            this.label2.Text = "Nombre";
            // 
            // txtExpediente
            // 
            this.txtExpediente.Location = new System.Drawing.Point(195, 38);
            this.txtExpediente.Name = "txtExpediente";
            this.txtExpediente.Size = new System.Drawing.Size(265, 20);
            this.txtExpediente.TabIndex = 10;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(129, 41);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "Expediente";
            // 
            // GV_MostrarSolicitud
            // 
            this.GV_MostrarSolicitud.AllowUserToAddRows = false;
            this.GV_MostrarSolicitud.AllowUserToDeleteRows = false;
            this.GV_MostrarSolicitud.AllowUserToResizeColumns = false;
            this.GV_MostrarSolicitud.AllowUserToResizeRows = false;
            this.GV_MostrarSolicitud.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GV_MostrarSolicitud.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GV_MostrarSolicitud.Location = new System.Drawing.Point(27, 190);
            this.GV_MostrarSolicitud.Name = "GV_MostrarSolicitud";
            this.GV_MostrarSolicitud.ReadOnly = true;
            this.GV_MostrarSolicitud.RowHeadersVisible = false;
            this.GV_MostrarSolicitud.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GV_MostrarSolicitud.Size = new System.Drawing.Size(791, 308);
            this.GV_MostrarSolicitud.TabIndex = 16;
            this.GV_MostrarSolicitud.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GV_MostrarSolicitud_CellDoubleClick);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Laboratorio_UES_Inventario.Properties.Resources.Logo3;
            this.pictureBox1.Location = new System.Drawing.Point(27, 21);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(68, 105);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 17;
            this.pictureBox1.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(34, 162);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 13);
            this.label4.TabIndex = 18;
            this.label4.Text = "Solicitudes:";
            // 
            // btnMostrarTodoSoli
            // 
            this.btnMostrarTodoSoli.Location = new System.Drawing.Point(679, 157);
            this.btnMostrarTodoSoli.Name = "btnMostrarTodoSoli";
            this.btnMostrarTodoSoli.Size = new System.Drawing.Size(139, 23);
            this.btnMostrarTodoSoli.TabIndex = 19;
            this.btnMostrarTodoSoli.Text = "Actualizar/Mostrar Todo";
            this.btnMostrarTodoSoli.UseVisualStyleBackColor = true;
            this.btnMostrarTodoSoli.Click += new System.EventHandler(this.btnMostrarTodoSoli_Click);
            // 
            // btnBuscarPorNombre
            // 
            this.btnBuscarPorNombre.Location = new System.Drawing.Point(476, 71);
            this.btnBuscarPorNombre.Name = "btnBuscarPorNombre";
            this.btnBuscarPorNombre.Size = new System.Drawing.Size(75, 23);
            this.btnBuscarPorNombre.TabIndex = 20;
            this.btnBuscarPorNombre.Text = "Buscar";
            this.btnBuscarPorNombre.UseVisualStyleBackColor = true;
            this.btnBuscarPorNombre.Click += new System.EventHandler(this.btnBuscarPorNombre_Click);
            // 
            // frmMostrarSolicitud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(847, 531);
            this.Controls.Add(this.btnBuscarPorNombre);
            this.Controls.Add(this.btnMostrarTodoSoli);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.GV_MostrarSolicitud);
            this.Controls.Add(this.btnBuscarExpediente);
            this.Controls.Add(this.txtCarreraAlumno);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNombreAlumno);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtExpediente);
            this.Controls.Add(this.label1);
            this.Name = "frmMostrarSolicitud";
            this.Text = "frmMostrarSolicitud";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMostrarSolicitud_FormClosing);
            this.Load += new System.EventHandler(this.frmMostrarSolicitud_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GV_MostrarSolicitud)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnBuscarExpediente;
        private System.Windows.Forms.TextBox txtCarreraAlumno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNombreAlumno;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtExpediente;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView GV_MostrarSolicitud;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnMostrarTodoSoli;
        private System.Windows.Forms.Button btnBuscarPorNombre;
    }
}