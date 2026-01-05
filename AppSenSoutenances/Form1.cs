using System;
using System.Windows.Forms;

namespace AppSenSoutenances
{
    public partial class frmConnexion : Form
    {
        public frmConnexion()
        {
            InitializeComponent();
        }

        private void btnSeConnecter_Click(object sender, EventArgs e)
        {
            frmMDI f = new frmMDI();
            f.Show();
            this.Hide();
        }

        private void btnQuitter_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}