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
    public partial class preguntasSeguridadForm : Form
    {
        private string usuarioActual;

        public preguntasSeguridadForm(string usuario)
        {
            InitializeComponent();
            usuarioActual = usuario;
        }

        private void preguntasSeguridadForm_Load(object sender, EventArgs e)
        {
            LeerDatos datos = new LeerDatos();
            var preguntas = datos.ObtenerPreguntas(usuarioActual);
            if (preguntas.Count >= 3)
            {
                lblPregunta1.Text = preguntas[0];
                lblPregunta2.Text = preguntas[1];
                lblPregunta3.Text = preguntas[2];
            }



        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {

        }
    }
}
