using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Esemka_Store
{
    public partial class MasterStudent : Form
    {
        bool IsNewData;
        public MasterStudent(bool isNewData)
        {
            InitializeComponent();
            this.IsNewData = isNewData;
        }

        private void MasterStudent_Load(object sender, EventArgs e)
        {
            LoadData();
            semula();
        }
        public void LoadData(string valueKeyword = "")
        {
            string Query = @"select * from Student where StudentName like '%" + valueKeyword + "%' or StudentClass like'%" + valueKeyword + "%'";

            var DataCheck = DbHelper.GetDataByQuery(Query);
            DgViewData.Rows.Clear();
            foreach (DataRow row in DataCheck.Rows)
            {
                DgViewData.Rows.Add(row["StudentID"], row["StudentName"], row["BirthDate"], row["Gender"],  row["Address"],  row["StudentClass"]);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string Query = "";
            if (controlCore.IsValidEmpty(this))
            {
                MessageBox.Show("Semua field wajib di isi", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                
                    string StudentName = txtBoxNameStudent.Text.Replace("'", "''");
                    string birthDate = DtpBirthDate.Value.ToString("yyyy-MM-dd");
                    string gender = (GenderMale.Checked ? "M" : "F").Replace("'", "''");
                    string address = txtBoxAddres.Text.Replace("'", "''");
                    string Class = CbRole.Text.Replace("'", "''");


                    string role = CbRole.Text.Replace("'", "''");

                    if (gender.Length > 1)
                    {
                        MessageBox.Show("Gender hanya boleh 1 karakter (contoh: 'M' atau 'F')");
                        return;
                    }

                    Query = "INSERT INTO Student (StudentName, BirthDate, Gender, Address, StudentClass) VALUES (" +
                            "'" + StudentName + "', " +
                            "'" + birthDate + "', " +
                            "'" + gender + "', " +
                            "'" + address + "', " +
                            "'" + role + "')";
                
            }
            DbHelper.ExecuteQuery(Query);
            LoadData();
            DataClear("");
            semula();
            MessageBox.Show("Success Insert data!");
        }
        private void btnInsert_Click(object sender, EventArgs e)
        {
            menuTerkunci(true);
            modeInsert(false);
        }

        void update()
        {
            string Query = "select * from Student where StudentID = '" + GlobalVariabel.CurrentTeacherCell + "'";
            var DataCheck = DbHelper.GetDataByQuery(Query);
            var DataRow = DataCheck.Rows[0];

            txtBoxStudentID.Text = DataRow["StudentID"].ToString();
            txtBoxNameStudent.Text = DataRow["StudentName"].ToString();
            DtpBirthDate.Text = DataRow["BirthDate"].ToString();
            txtBoxAddres.Text = DataRow["Address"].ToString();
            CbRole.Text = DataRow["StudentClass"].ToString();
            

        }
        private void DataClear(string okeGas)
        {
            txtBoxNameStudent.Text = okeGas;
            txtBoxStudentID.Text = okeGas;
            DtpBirthDate.Text = okeGas;
            txtBoxPhoneNum.Text = okeGas;
            txtBoxAddres.Text = okeGas;
            CbRole.Text =  okeGas;
            GenderMale.Checked = false;
            GenderFemale.Checked = false;
        }
        void modeInsert(bool ok)
        {
            btnUpdate.Enabled = ok;
            btnDelete.Enabled = ok;
            btnInsert.Enabled = ok;
        }

        void modeUpdate(bool s)
        {
            btnInsert.Enabled = s;
        }
        void semula()
        {
            menuTerkunci(false);
            modeInsert(true);
            modeUpdate(true);
        }

        void menuTerkunci(bool benar)
        {
            txtBoxStudentID.Enabled = benar;
            txtBoxNameStudent.Enabled = benar;
            GenderMale.Enabled = benar;
            GenderFemale.Enabled = benar;
            txtBoxPhoneNum.Enabled = benar;
            CbRole.Enabled = benar;
            txtBoxAddres.Enabled = benar;
            DtpBirthDate.Enabled = benar;
            btnSave.Enabled = benar;
            btnCancel.Enabled = benar;
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            menuTerkunci(false);
            DataClear("");
            semula();
        }

        private void DgViewData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            GenderFemale.Checked = false;
            GenderMale.Checked = false;
            int gender = 0;
            for (int i = 0; i < DgViewData.ColumnCount; i++) if (DgViewData.Columns[i].HeaderText == "Gender")
                {
                    gender = i;
                    break;
                }
            if (DgViewData[gender, e.RowIndex].Value + "" == "M") GenderMale.Checked = true;
            else if (DgViewData[gender, e.RowIndex].Value + "" == "F") GenderFemale.Checked = true;
        

            if (e.ColumnIndex == 0 ||
                e.ColumnIndex == 1 ||
                e.ColumnIndex == 2 ||
                e.ColumnIndex == 3 ||
                e.ColumnIndex == 4 ||
                e.ColumnIndex == 5 ||
                e.ColumnIndex == 6 ||
                e.ColumnIndex == 7
                )
            {
                GlobalVariabel.CurrentTeacherCell = DgViewData.CurrentRow.Cells[0].Value.ToString();
                menuTerkunci(true);
                txtBoxStudentID.Enabled = false;
                btnInsert.Enabled = false;
                update();
                
            }
        }

        private void MasterStudent_FormClosed(object sender, FormClosedEventArgs e)
        {
            new AdminMenu().Show();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string Query = "";
            if (GlobalVariabel.CurrentTeacherCell == null)
            {
                MessageBox.Show("Silakan pilih data yang ingin diupdate dari tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                
                    string StudentName = txtBoxNameStudent.Text.Replace("'", "''");
                    string birthDate = DtpBirthDate.Value.ToString("yyyy-MM-dd");
                    string gender = (GenderMale.Checked ? "M" : "F").Replace("'", "''");
                    string address = txtBoxAddres.Text.Replace("'", "''");
                    string Class = CbRole.Text.Replace("'", "''");
                    string role = CbRole.Text.Replace("'", "''");


                    Query = "update Student set " +
                                   "StudentName = '" + StudentName + "'," +
                                   "BirthDate = '" + birthDate + "'," +
                                   "Gender = '" + gender + "'," +
                                   "Address = '" + address + "'," +
                                   "StudentClass = '" + Class + "' " +
                                   "where StudentID = '" + GlobalVariabel.CurrentTeacherCell + "'";
                
            }
          
            DbHelper.ExecuteQuery(Query);
            LoadData();
            MessageBox.Show("Success Update data!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string Query = "";
            if (GlobalVariabel.CurrentTeacherCell == null)
            {
                MessageBox.Show("Silakan pilih data yang ingin diupdate dari tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            { 
                Query = "Delete From Student Where StudentID = '" + GlobalVariabel.CurrentTeacherCell + "'";
            }

            DbHelper.ExecuteQuery(Query);
            LoadData();
            semula();
            DataClear("");
            MessageBox.Show("Success Delete data!");
            GlobalVariabel.CurrentTeacherCell = null;
        }
    }
}
