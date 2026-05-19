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
    public partial class Registro : Form
    {
        public Registro()
        {
            InitializeComponent();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtUsuario.Text)
                || string.IsNullOrWhiteSpace(txtNombre.Text)
                || string.IsNullOrWhiteSpace(txtApellido.Text)
                || string.IsNullOrWhiteSpace(txtCorreo.Text)
                || string.IsNullOrWhiteSpace(comboBox1.Text)
                || datFecha.Value == default(DateTime)
                || datFecha.Value > DateTime.Now) // opcional: no permitir fecha futura
            {
                MessageBox.Show("Por favor, complete todos los campos correctamente.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Todos los campos completos: llamar al método de registro
            CD_escribirDatos escribir = new CD_escribirDatos();
            escribir.Registrar(txtUsuario.Text, txtNombre.Text, txtApellido.Text, txtCorreo.Text, datFecha.Value, comboBox1.Text);
            MessageBox.Show("Usuario creado correctamente");
        }
    }
}
