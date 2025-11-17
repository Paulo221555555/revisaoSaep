using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RevisaoSaep
{
    public partial class F_Principal : Form
    {
        public F_Principal(string nome)
        {
            InitializeComponent();
            lblNome.Text = nome;
        }



        private Form frmAberto;

        private void abirFormulario(Form frm)
        {
            frmAberto?.Close();

            frmAberto = frm;

            frm.TopLevel = false;
            pnlCentral.Controls.Clear();
            pnlCentral.Controls.Add(frm);
            frm.BringToFront();
            frm.Show();
        }

        private void btnCadMateriais_Click(object sender, EventArgs e)
        {
            abirFormulario(new F_CadMateriais());
        }

        private void btnMovMateriais_Click(object sender, EventArgs e)
        {
            abirFormulario(new F_ContrMovimentacao());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            F_Login f_Login = new F_Login();
            f_Login.Show();
            this.Close();
        }

    }
}

