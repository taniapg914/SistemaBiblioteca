namespace SistemaBiblioteca
{
    partial class FormSolicitarPrestamo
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
            this.groupBoxPrestamo = new System.Windows.Forms.GroupBox();
            this.btnSolicitar = new System.Windows.Forms.Button();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.lblLibro = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.txtLibro = new System.Windows.Forms.TextBox();
            this.groupBoxPrestamo.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxPrestamo
            // 
            this.groupBoxPrestamo.Controls.Add(this.txtLibro);
            this.groupBoxPrestamo.Controls.Add(this.txtUsuario);
            this.groupBoxPrestamo.Controls.Add(this.lblLibro);
            this.groupBoxPrestamo.Controls.Add(this.lblUsuario);
            this.groupBoxPrestamo.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBoxPrestamo.Location = new System.Drawing.Point(34, 42);
            this.groupBoxPrestamo.Name = "groupBoxPrestamo";
            this.groupBoxPrestamo.Size = new System.Drawing.Size(624, 280);
            this.groupBoxPrestamo.TabIndex = 0;
            this.groupBoxPrestamo.TabStop = false;
            this.groupBoxPrestamo.Text = "Datos del Préstamo";
            // 
            // btnSolicitar
            // 
            this.btnSolicitar.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSolicitar.Location = new System.Drawing.Point(90, 362);
            this.btnSolicitar.Name = "btnSolicitar";
            this.btnSolicitar.Size = new System.Drawing.Size(325, 56);
            this.btnSolicitar.TabIndex = 1;
            this.btnSolicitar.Text = "Solicitar Prestamo";
            this.btnSolicitar.UseVisualStyleBackColor = true;
            this.btnSolicitar.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblUsuario
            // 
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Location = new System.Drawing.Point(6, 53);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Size = new System.Drawing.Size(273, 31);
            this.lblUsuario.TabIndex = 0;
            this.lblUsuario.Text = "Nombre del Usuario: ";
            // 
            // lblLibro
            // 
            this.lblLibro.AutoSize = true;
            this.lblLibro.Location = new System.Drawing.Point(6, 127);
            this.lblLibro.Name = "lblLibro";
            this.lblLibro.Size = new System.Drawing.Size(234, 31);
            this.lblLibro.TabIndex = 1;
            this.lblLibro.Text = "Nombre del Libro:";
            // 
            // txtUsuario
            // 
            this.txtUsuario.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUsuario.Location = new System.Drawing.Point(306, 53);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(236, 39);
            this.txtUsuario.TabIndex = 2;
            // 
            // txtLibro
            // 
            this.txtLibro.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLibro.Location = new System.Drawing.Point(306, 127);
            this.txtLibro.Name = "txtLibro";
            this.txtLibro.Size = new System.Drawing.Size(236, 39);
            this.txtLibro.TabIndex = 3;
            // 
            // FormSolicitarPrestamo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSolicitar);
            this.Controls.Add(this.groupBoxPrestamo);
            this.Name = "FormSolicitarPrestamo";
            this.Text = "FormSolicitarPrestamo";
            this.Load += new System.EventHandler(this.FormSolicitarPrestamo_Load);
            this.groupBoxPrestamo.ResumeLayout(false);
            this.groupBoxPrestamo.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxPrestamo;
        private System.Windows.Forms.TextBox txtLibro;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblLibro;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.Button btnSolicitar;
    }
}