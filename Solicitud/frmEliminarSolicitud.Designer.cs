
namespace Laboratorio_UES_Inventario
{
    partial class frmEliminarSolicitud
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
            this.GV_SolicitudEliminar = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtExpediente = new System.Windows.Forms.TextBox();
            this.txtNombreAlumno = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCarreraAlumno = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnBuscarExpediente = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.GV_SolicitudEliminar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // GV_SolicitudEliminar
            // 
            this.GV_SolicitudEliminar.AllowUserToAddRows = false;
            this.GV_SolicitudEliminar.AllowUserToDeleteRows = false;
            this.GV_SolicitudEliminar.AllowUserToResizeColumns = false;
            this.GV_SolicitudEliminar.AllowUserToResizeRows = false;
            this.GV_SolicitudEliminar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GV_SolicitudEliminar.BackgroundColor = System.Drawing.SystemColors.ControlLight;
            this.GV_SolicitudEliminar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GV_SolicitudEliminar.Location = new System.Drawing.Point(33, 188);
            this.GV_SolicitudEliminar.Name = "GV_SolicitudEliminar";
            this.GV_SolicitudEliminar.ReadOnly = true;
            this.GV_SolicitudEliminar.RowHeadersVisible = false;
            this.GV_SolicitudEliminar.ScrollBars = System.Windows.Forms.ScrollBars.Horizontal;
            this.GV_SolicitudEliminar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.GV_SolicitudEliminar.Size = new System.Drawing.Size(518, 160);
            this.GV_SolicitudEliminar.TabIndex = 1;
            this.GV_SolicitudEliminar.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GV_SolicitudEliminar_CellDoubleClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Expediente";
            // 
            // txtExpediente
            // 
            this.txtExpediente.Location = new System.Drawing.Point(96, 36);
            this.txtExpediente.Name = "txtExpediente";
            this.txtExpediente.Size = new System.Drawing.Size(212, 20);
            this.txtExpediente.TabIndex = 3;
            // 
            // txtNombreAlumno
            // 
            this.txtNombreAlumno.Location = new System.Drawing.Point(96, 71);
            this.txtNombreAlumno.Name = "txtNombreAlumno";
            this.txtNombreAlumno.ReadOnly = true;
            this.txtNombreAlumno.Size = new System.Drawing.Size(212, 20);
            this.txtNombreAlumno.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(46, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(44, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Nombre";
            // 
            // txtCarreraAlumno
            // 
            this.txtCarreraAlumno.Location = new System.Drawing.Point(96, 108);
            this.txtCarreraAlumno.Name = "txtCarreraAlumno";
            this.txtCarreraAlumno.ReadOnly = true;
            this.txtCarreraAlumno.Size = new System.Drawing.Size(212, 20);
            this.txtCarreraAlumno.TabIndex = 7;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(49, 111);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Carrera";
            // 
            // btnBuscarExpediente
            // 
            this.btnBuscarExpediente.Location = new System.Drawing.Point(314, 34);
            this.btnBuscarExpediente.Name = "btnBuscarExpediente";
            this.btnBuscarExpediente.Size = new System.Drawing.Size(75, 23);
            this.btnBuscarExpediente.TabIndex = 8;
            this.btnBuscarExpediente.Text = "Buscar";
            this.btnBuscarExpediente.UseVisualStyleBackColor = true;
            this.btnBuscarExpediente.Click += new System.EventHandler(this.btnBuscarExpediente_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 164);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(138, 13);
            this.label5.TabIndex = 13;
            this.label5.Text = "Lista de Equipos Prestados:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Laboratorio_UES_Inventario.Properties.Resources.Logo3;
            this.pictureBox1.Location = new System.Drawing.Point(476, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(78, 127);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 14;
            this.pictureBox1.TabStop = false;
            // 
            // frmEliminarSolicitud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(581, 371);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnBuscarExpediente);
            this.Controls.Add(this.txtCarreraAlumno);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNombreAlumno);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtExpediente);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GV_SolicitudEliminar);
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(597, 410);
            this.MinimumSize = new System.Drawing.Size(597, 410);
            this.Name = "frmEliminarSolicitud";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Cancelar Solicitud";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmEliminarSolicitud_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.GV_SolicitudEliminar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView GV_SolicitudEliminar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtExpediente;
        private System.Windows.Forms.TextBox txtNombreAlumno;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCarreraAlumno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnBuscarExpediente;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}