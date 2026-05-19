namespace TestLogin
{
    public partial class Inicio : Form
    {
        public Inicio()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            Form registroForm = new Registro();
            registroForm.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Form loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }
    }
}
