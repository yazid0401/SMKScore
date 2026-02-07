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
    public partial class AdminMenu : Form
    {
        private List<String> AdminData;

        public AdminMenu()
        {
            InitializeComponent();
        }

        private void InitEvent()
        {
            UserLabel.Text = AdminData[1];
            IFrame.SetBounds(this, UserLabel, 0.95f, 0.025f, UserLabel.Width, UserLabel.Height);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            new MasterSubject(true).Show();
        }

        private void AdminMenu_Load(object sender, EventArgs e)
        {

            UserLabel.Text = GlobalVariabel.CurrentName;
        }

        private void AdminMenu_FormClosed(object sender, FormClosedEventArgs e)
        {
            new FormLogin().Show();
        }

        private void btnManageTeacher_Click(object sender, EventArgs e)
        {
            new MasterTeacher(true).Show();
            this.Hide();
        }

        private void btnManageStudent_Click(object sender, EventArgs e)
        {
            new MasterStudent(true).Show();
            this.Hide();
        }
    }
}
