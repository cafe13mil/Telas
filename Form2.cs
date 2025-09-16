using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Telas
{
    public partial class Form2 : Form
    {
        public Form2(string login)
        {
            InitializeComponent();
            lblLogon.Text = login;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            verificarEscolha();
        }

        public void verificarEscolha()
        {
            string[] escolhas = new string[3];

            if (chkCorrer.Checked)
            {
                escolhas[0] = chkCorrer.Text;
            }
            if (chkNadar.Checked)
            {
                {
                    escolhas[1] = chkNadar.Text;
                }
                if (chkPedalar.Checked)
                {
                    escolhas[2] = chkPedalar.Text;
                }
                //lblResultaddo.Text = escolhas[0] + "\n" + escolhas[1]+"\n" + escolhas[2];
                lblResultaddo.Text = string.Join("\n", escolhas);





            }
        }

        private void lblResultaddo_Click(object sender, EventArgs e)
        {

        }
    }
}
