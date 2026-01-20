namespace AdoNetPracticaMartes
{
    partial class Form01Practica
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
            label1 = new Label();
            cmbHospitales = new ComboBox();
            label2 = new Label();
            txtSumaSalarial = new TextBox();
            txtMediaSalarial = new TextBox();
            label3 = new Label();
            txtNumeroPersonas = new TextBox();
            label4 = new Label();
            label5 = new Label();
            lstEmpleadosHospital = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(36, 36);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "Hospitales";
            // 
            // cmbHospitales
            // 
            cmbHospitales.FormattingEnabled = true;
            cmbHospitales.Location = new Point(36, 54);
            cmbHospitales.Name = "cmbHospitales";
            cmbHospitales.Size = new Size(139, 23);
            cmbHospitales.TabIndex = 1;
            cmbHospitales.SelectedIndexChanged += cmbHospitales_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(36, 136);
            label2.Name = "label2";
            label2.Size = new Size(76, 15);
            label2.TabIndex = 2;
            label2.Text = "Suma salarial";
            // 
            // txtSumaSalarial
            // 
            txtSumaSalarial.Enabled = false;
            txtSumaSalarial.Location = new Point(36, 154);
            txtSumaSalarial.Name = "txtSumaSalarial";
            txtSumaSalarial.Size = new Size(139, 23);
            txtSumaSalarial.TabIndex = 3;
            // 
            // txtMediaSalarial
            // 
            txtMediaSalarial.Enabled = false;
            txtMediaSalarial.Location = new Point(36, 214);
            txtMediaSalarial.Name = "txtMediaSalarial";
            txtMediaSalarial.Size = new Size(139, 23);
            txtMediaSalarial.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(36, 196);
            label3.Name = "label3";
            label3.Size = new Size(79, 15);
            label3.TabIndex = 4;
            label3.Text = "Media salarial";
            // 
            // txtNumeroPersonas
            // 
            txtNumeroPersonas.Enabled = false;
            txtNumeroPersonas.Location = new Point(36, 273);
            txtNumeroPersonas.Name = "txtNumeroPersonas";
            txtNumeroPersonas.Size = new Size(139, 23);
            txtNumeroPersonas.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 255);
            label4.Name = "label4";
            label4.Size = new Size(71, 15);
            label4.TabIndex = 6;
            label4.Text = "Nº personas";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(214, 36);
            label5.Name = "label5";
            label5.Size = new Size(112, 15);
            label5.TabIndex = 8;
            label5.Text = "Empleados Hospital";
            // 
            // lstEmpleadosHospital
            // 
            lstEmpleadosHospital.FormattingEnabled = true;
            lstEmpleadosHospital.Location = new Point(214, 54);
            lstEmpleadosHospital.Name = "lstEmpleadosHospital";
            lstEmpleadosHospital.Size = new Size(224, 244);
            lstEmpleadosHospital.TabIndex = 9;
            // 
            // Form01Practica
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(473, 450);
            Controls.Add(lstEmpleadosHospital);
            Controls.Add(label5);
            Controls.Add(txtNumeroPersonas);
            Controls.Add(label4);
            Controls.Add(txtMediaSalarial);
            Controls.Add(label3);
            Controls.Add(txtSumaSalarial);
            Controls.Add(label2);
            Controls.Add(cmbHospitales);
            Controls.Add(label1);
            Name = "Form01Practica";
            Text = "Form01Practica";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbHospitales;
        private Label label2;
        private TextBox txtSumaSalarial;
        private TextBox txtMediaSalarial;
        private Label label3;
        private TextBox txtNumeroPersonas;
        private Label label4;
        private Label label5;
        private ListBox lstEmpleadosHospital;
    }
}