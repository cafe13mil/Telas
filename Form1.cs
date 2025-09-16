namespace Telas
{
    public partial class Form1 : Form
    {
        string[] Nome;
        string[] senha;
        string[] Login;
       

        public Form1()
        {

            InitializeComponent();
        }

        private void btnLogar_Click(object sender, EventArgs e)

        {


           

            if (txtNome.Text == "Caio" && txtSenha.Text == "123456" && txtLogin.Text == "caio@123")
            {
                Form2 f2 = new Form2(txtNome.Text);
                f2.Show();
                this.Hide();

            }

            if (txtNome.Text == "João" && txtSenha.Text == "1234" && txtLogin.Text == "João@Verdade")
            {
                Form2 f2 = new Form2(txtNome.Text);
                f2.Show();
                this.Hide();
            }
            if (txtNome.Text == "Federico" && txtSenha.Text == "12345" && txtLogin.Text == "Feder@123")
            {
                Form2 f2 = new Form2(txtNome.Text);
                f2.Show();
                this.Hide();
            }
            if (txtNome.Text == "CR7" && txtSenha.Text == "5UCL" && txtLogin.Text == "Ronaldo@7")
            {
                Form2 f2 = new Form2(txtNome.Text);
                f2.Show();
                this.Hide();
            }
            if (txtNome.Text == "Messi" && txtSenha.Text == "Goat" && txtLogin.Text == "Goat@10")
            {
                Form2 f2 = new Form2(txtNome.Text);
                f2.Show();
                this.Hide();
            }

            else 
            {
                MessageBox.Show("Senha ou Login Incorretos");



            }

        }

        private void chkExibir_CheckedChanged(object sender, EventArgs e)
        {
            txtSenha.UseSystemPasswordChar = !chkExibir.Checked;

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void txtLogin_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
