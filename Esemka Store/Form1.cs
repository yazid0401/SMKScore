using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Esemka_Store
{
    public partial class FormLogin : Form
    {
        

        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

            textBox1.Text = "ataylor@yahoo.com";
            textBox2.Text = "Adam12345";
        }
        
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string query = "SELECT * FROM Teacher WHERE Email = " + "'" + textBox1.Text + "'";
            string query1 = "select * from Teacher where Email = '" + textBox1.Text + "' and Password = '" + textBox2.Text + "'";
            var DataCheck = DbHelper.GetDataByQuery(query1);
            GlobalVariabel.CurrentName = DataCheck.Rows[0]["TeacherName"] + "";
            if (DataCheck.Rows.Count != 0 ) 
            {

                foreach (DataRow dr in DataCheck.Rows)
                {
                    //if (textBox1.Text == "ataylor@yahoo.com" && textBox2.Text == "Adam12345")
                    if (dr["Role"] + "" == "Admin")
                    {
                        new AdminMenu().Show();
                        this.Hide();
                    }
                    else if (dr["Role"] + "" == "Evaluator")
                    {
                        MessageBox.Show("Evaluator page");
                        new EvaluatorMenu().Show();
                        this.Hide();
                    }
                }
                
            }
            else if (textBox1.Text.Length <= 0 || textBox2.Text.Length <= 0)
            {
                MessageBox.Show("All field cannot be empty!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show("Your Email or password is incorrect please try again", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
