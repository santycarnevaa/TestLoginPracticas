namespace TestLogin
{
    partial class preguntasSeguridadForm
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
            lblPregunta1 = new Label();
            lblPregunta2 = new Label();
            lblPregunta3 = new Label();
            txtPregunta2 = new TextBox();
            txtPregunta1 = new TextBox();
            txtPregunta3 = new TextBox();
            btnAceptar = new Button();
            SuspendLayout();
            // 
            // lblPregunta1
            // 
            lblPregunta1.AutoSize = true;
            lblPregunta1.Location = new Point(209, 34);
            lblPregunta1.Name = "lblPregunta1";
            lblPregunta1.Size = new Size(64, 15);
            lblPregunta1.TabIndex = 0;
            lblPregunta1.Text = "Pregunta 1";
            // 
            // lblPregunta2
            // 
            lblPregunta2.AutoSize = true;
            lblPregunta2.Location = new Point(209, 78);
            lblPregunta2.Name = "lblPregunta2";
            lblPregunta2.Size = new Size(64, 15);
            lblPregunta2.TabIndex = 1;
            lblPregunta2.Text = "Pregunta 2";
            // 
            // lblPregunta3
            // 
            lblPregunta3.AutoSize = true;
            lblPregunta3.Location = new Point(209, 122);
            lblPregunta3.Name = "lblPregunta3";
            lblPregunta3.Size = new Size(64, 15);
            lblPregunta3.TabIndex = 2;
            lblPregunta3.Text = "Pregunta 3";
            // 
            // txtPregunta2
            // 
            txtPregunta2.Location = new Point(190, 96);
            txtPregunta2.Name = "txtPregunta2";
            txtPregunta2.Size = new Size(100, 23);
            txtPregunta2.TabIndex = 2;
            // 
            // txtPregunta1
            // 
            txtPregunta1.Location = new Point(190, 52);
            txtPregunta1.Name = "txtPregunta1";
            txtPregunta1.Size = new Size(100, 23);
            txtPregunta1.TabIndex = 1;
            // 
            // txtPregunta3
            // 
            txtPregunta3.Location = new Point(190, 140);
            txtPregunta3.Name = "txtPregunta3";
            txtPregunta3.Size = new Size(100, 23);
            txtPregunta3.TabIndex = 3;
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(190, 182);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(100, 23);
            btnAceptar.TabIndex = 4;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // preguntasSeguridadForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(479, 282);
            Controls.Add(btnAceptar);
            Controls.Add(txtPregunta3);
            Controls.Add(txtPregunta1);
            Controls.Add(txtPregunta2);
            Controls.Add(lblPregunta3);
            Controls.Add(lblPregunta2);
            Controls.Add(lblPregunta1);
            Name = "preguntasSeguridadForm";
            Text = "preguntasSeguridadForm";
            Load += preguntasSeguridadForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPregunta1;
        private Label lblPregunta2;
        private Label lblPregunta3;
        private TextBox txtPregunta2;
        private TextBox txtPregunta1;
        private TextBox txtPregunta3;
        private Button btnAceptar;
    }
}