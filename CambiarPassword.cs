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
    public partial class CambiarPassword : Form
    {
        private string usuarioActual;
        public CambiarPassword(string usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CL_autenticacionUsuario gestion = new CL_autenticacionUsuario();

            string nuevaPass = txtContraNueva.Text;

            bool resultado = gestion.CambiarPassword(usuarioActual, nuevaPass);

            if (resultado)
            {
                MessageBox.Show("Contraseña cambiada correctamente");

                // volver al login o cerrar
                this.Close();
            }
            else
            {
                MessageBox.Show("Error: la contraseña no puede ser igual a una anterior o ocurrió un problema");
            }

        }
    }
}
