using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Esemka_Store
{
    public partial class EvaluatorMenu : Form
    {
        public EvaluatorMenu()
        {
            InitializeComponent();
        }

        private void btnManageTeacher_Click(object sender, EventArgs e)
        {
            
        }

        private void EvaluatorMenu_Load(object sender, EventArgs e)
        {
            UserLabel.Text = GlobalVariabel.CurrentName;
        }

        private void EvaluatorMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            new FormLogin().Show();
        }

        private void UserLabel_Click(object sender, EventArgs e)
        {
        }
    }
}
