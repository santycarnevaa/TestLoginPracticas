using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestLogin
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
                CL_autenticacionUsuario autenticacion = new CL_autenticacionUsuario();
                bool resultado = autenticacion.Login(txtUsuario.Text, txtContra.Text);
                bool primerLogin = autenticacion.PrimerLogin(txtUsuario.Text);
            if (resultado)
                {
                    if(primerLogin)
                {           MessageBox.Show("Es tu primer login, por favor cambia tu contraseña");
                            CambiarPassword cambiarPassword = new CambiarPassword(txtUsuario.Text);
                            cambiarPassword.Show();
                            this.Hide();
                        }
                else
                    MessageBox.Show("Bienvenido al sistema");
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
        }

        private void lblOlvidoContra_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            nombreUsuario nombreUsuario = new nombreUsuario();
            nombreUsuario.Show();
            this.Hide();
        }
    }
}
