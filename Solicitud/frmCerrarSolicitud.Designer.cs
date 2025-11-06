namespace Laboratorio_UES_Inventario.Solicitud
{
    partial class frmCerrarSolicitud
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvCerrarSolicitud = new System.Windows.Forms.DataGridView();
            this.txtDescripción = new System.Windows.Forms.TextBox();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.btnDevolver = new System.Windows.Forms.Button();
            this.cbxEstados = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCerrarSolicitud)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(57, 40);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Descripción:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(27, 79);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Cantidad devuelta:";
            // 
            // dgvCerrarSolicitud
            // 
            this.dgvCerrarSolicitud.AllowUserToAddRows = false;
            this.dgvCerrarSolicitud.AllowUserToDeleteRows = false;
            this.dgvCerrarSolicitud.AllowUserToResizeColumns = false;
            this.dgvCerrarSolicitud.AllowUserToResizeRows = false;
            this.dgvCerrarSolicitud.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCerrarSolicitud.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCerrarSolicitud.Location = new System.Drawing.Point(30, 160);
            this.dgvCerrarSolicitud.MultiSelect = false;
            this.dgvCerrarSolicitud.Name = "dgvCerrarSolicitud";
            this.dgvCerrarSolicitud.ReadOnly = true;
            this.dgvCerrarSolicitud.RowHeadersVisible = false;
            this.dgvCerrarSolicitud.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCerrarSolicitud.Size = new System.Drawing.Size(479, 150);
            this.dgvCerrarSolicitud.TabIndex = 2;
            this.dgvCerrarSolicitud.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCerrarSolicitud_CellDoubleClick);
            // 
            // txtDescripción
            // 
            this.txtDescripción.Enabled = false;
            this.txtDescripción.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescripción.Location = new System.Drawing.Point(129, 37);
            this.txtDescripción.Name = "txtDescripción";
            this.txtDescripción.ReadOnly = true;
            this.txtDescripción.Size = new System.Drawing.Size(271, 22);
            this.txtDescripción.TabIndex = 3;
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(129, 76);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(172, 20);
            this.txtCantidad.TabIndex = 4;
            this.txtCantidad.TextChanged += new System.EventHandler(this.txtCantidad_TextChanged);
            // 
            // btnDevolver
            // 
            this.btnDevolver.Location = new System.Drawing.Point(325, 111);
            this.btnDevolver.Name = "btnDevolver";
            this.btnDevolver.Size = new System.Drawing.Size(75, 23);
            this.btnDevolver.TabIndex = 5;
            this.btnDevolver.Text = "Devolver";
            this.btnDevolver.UseVisualStyleBackColor = true;
            this.btnDevolver.Click += new System.EventHandler(this.btnDevolver_Click);
            // 
            // cbxEstados
            // 
            this.cbxEstados.BackColor = System.Drawing.Color.Lime;
            this.cbxEstados.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxEstados.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.cbxEstados.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cbxEstados.FormattingEnabled = true;
            this.cbxEstados.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cbxEstados.Items.AddRange(new object[] {
            "Bueno",
            "Roto",
            "Para mantenimiento"});
            this.cbxEstados.Location = new System.Drawing.Point(129, 113);
            this.cbxEstados.Name = "cbxEstados";
            this.cbxEstados.Size = new System.Drawing.Size(172, 21);
            this.cbxEstados.TabIndex = 7;
            this.cbxEstados.SelectedIndexChanged += new System.EventHandler(this.cbxEstados_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(80, 116);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Estado:";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(406, 111);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(103, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "Cancelar Equipo";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // frmCerrarSolicitud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 334);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbxEstados);
            this.Controls.Add(this.btnDevolver);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.txtDescripción);
            this.Controls.Add(this.dgvCerrarSolicitud);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "frmCerrarSolicitud";
            this.Text = "frmCerrarSolicitud";
            this.Load += new System.EventHandler(this.frmCerrarSolicitud_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCerrarSolicitud)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvCerrarSolicitud;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Button btnDevolver;
        private System.Windows.Forms.ComboBox cbxEstados;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtDescripción;
        private System.Windows.Forms.Button button1;
    }
}