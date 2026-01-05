using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailLitePOS.Forms
{
    public partial class DashboardForm : Form
    {
        private readonly string _role;

        public DashboardForm(string role)
        {
            InitializeComponent();
            _role = role;
            lblWelcome.Text = "Welcome (" + _role + ")";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Restart();
        }
    }
}
