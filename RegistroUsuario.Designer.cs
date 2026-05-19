namespace TestLogin
{
    partial class RegistroUsuario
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
            Usuario = new Label();
            txtUsuario = new TextBox();
            comboBox1 = new ComboBox();
            label5 = new Label();
            label3 = new Label();
            txtCorreo = new TextBox();
            label1 = new Label();
            btnRegistrar = new Button();
            textBox1 = new TextBox();
            SuspendLayout();
            // 
            // Usuario
            // 
            Usuario.AutoSize = true;
            Usuario.Location = new Point(114, 56);
            Usuario.Name = "Usuario";
            Usuario.Size = new Size(47, 15);
            Usuario.TabIndex = 15;
            Usuario.Text = "Usuario";
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(182, 53);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(147, 23);
            txtUsuario.TabIndex = 14;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Usuario", "Administrador" });
            comboBox1.Location = new Point(182, 137);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(147, 23);
            comboBox1.TabIndex = 27;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(129, 140);
            label5.Name = "label5";
            label5.Size = new Size(24, 15);
            label5.TabIndex = 26;
            label5.Text = "Rol";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(114, 100);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 25;
            label3.Text = "Correo";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(182, 97);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(147, 23);
            txtCorreo.TabIndex = 24;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(129, 179);
            label1.Name = "label1";
            label1.Size = new Size(27, 15);
            label1.TabIndex = 28;
            label1.Text = "DNI";
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(182, 237);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(109, 23);
            btnRegistrar.TabIndex = 30;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(182, 171);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(147, 23);
            textBox1.TabIndex = 31;
            // 
            // RegistroUsuario
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 370);
            Controls.Add(textBox1);
            Controls.Add(btnRegistrar);
            Controls.Add(label1);
            Controls.Add(comboBox1);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(txtCorreo);
            Controls.Add(Usuario);
            Controls.Add(txtUsuario);
            Name = "RegistroUsuario";
            Text = "RegistroUsuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Usuario;
        private TextBox txtUsuario;
        private ComboBox comboBox1;
        private Label label5;
        private Label label3;
        private TextBox txtCorreo;
        private Label label1;
        private Button btnRegistrar;
        private TextBox textBox1;
    }
}