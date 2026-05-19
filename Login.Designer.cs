namespace TestLogin
{
    partial class Login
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
            Usuario = new Label();
            btnAceptar = new Button();
            txtContra = new TextBox();
            txtUsuario = new TextBox();
            lblOlvidoContra = new LinkLabel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(215, 67);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 9;
            label1.Text = "Contraseña";
            // 
            // Usuario
            // 
            Usuario.AutoSize = true;
            Usuario.Location = new Point(56, 67);
            Usuario.Name = "Usuario";
            Usuario.Size = new Size(47, 15);
            Usuario.TabIndex = 8;
            Usuario.Text = "Usuario";
            // 
            // btnAceptar
            // 
            btnAceptar.Location = new Point(126, 157);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(75, 23);
            btnAceptar.TabIndex = 7;
            btnAceptar.Text = "Aceptar";
            btnAceptar.UseVisualStyleBackColor = true;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // txtContra
            // 
            txtContra.Location = new Point(200, 98);
            txtContra.Name = "txtContra";
            txtContra.Size = new Size(100, 23);
            txtContra.TabIndex = 6;
            // 
            // txtUsuario
            // 
            txtUsuario.Location = new Point(42, 98);
            txtUsuario.Name = "txtUsuario";
            txtUsuario.Size = new Size(100, 23);
            txtUsuario.TabIndex = 5;
            // 
            // lblOlvidoContra
            // 
            lblOlvidoContra.AutoSize = true;
            lblOlvidoContra.Location = new Point(98, 198);
            lblOlvidoContra.Name = "lblOlvidoContra";
            lblOlvidoContra.Size = new Size(128, 15);
            lblOlvidoContra.TabIndex = 10;
            lblOlvidoContra.TabStop = true;
            lblOlvidoContra.Text = "¿Olvidó su contraseña?";
            lblOlvidoContra.LinkClicked += lblOlvidoContra_LinkClicked;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(321, 249);
            Controls.Add(lblOlvidoContra);
            Controls.Add(label1);
            Controls.Add(Usuario);
            Controls.Add(btnAceptar);
            Controls.Add(txtContra);
            Controls.Add(txtUsuario);
            Name = "Login";
            Text = "Form2";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label Usuario;
        private Button btnAceptar;
        private TextBox txtContra;
        private TextBox txtUsuario;
        private LinkLabel lblOlvidoContra;
    }
}