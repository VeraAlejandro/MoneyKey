using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MoneyKey
{
    public partial class frmDashboard : Form
    {
        public frmDashboard()
        {
            InitializeComponent();
        }

        private void btnCloseD_Click(object sender, EventArgs e)
        {
            foreach (Form Ofrmlogin in Application.OpenForms)
            {
                if (Ofrmlogin is frmLogin)
                {
                    Ofrmlogin.Show();
                    break;
                }
            }
            this.Close();
        }
    }
}
