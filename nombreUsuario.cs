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
    public partial class nombreUsuario : Form
    {
        public nombreUsuario()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            if (txtUsuario.Text == "")
            {
                MessageBox.Show("Por favor, ingrese su nombre de usuario.");
                return;
            }
            else
            {
                LeerDatos obj = new LeerDatos();
                bool existeUsuario = obj.validarUsuarios(txtUsuario.Text);
                if (existeUsuario)
                {
                    preguntasSeguridadForm preguntasSeguridadForm = new preguntasSeguridadForm(txtUsuario.Text);
                    preguntasSeguridadForm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario no existe");
                }
            }
        }
    }
}
