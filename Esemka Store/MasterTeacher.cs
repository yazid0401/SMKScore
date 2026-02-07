using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Esemka_Store
{

    public partial class MasterTeacher : Form
    {
        bool isNewData;


        public void LoadData(string valueKeyword = "")
        {
            string Query = @"select * from Teacher where TeacherName like '%" + valueKeyword + "%' or Gender like'%" + valueKeyword + "%'";

            var DataCheck = DbHelper.GetDataByQuery(Query);
            DgViewData.Rows.Clear();
            foreach (DataRow row in DataCheck.Rows)
            {
                DgViewData.Rows.Add(row["TeacherID"], row["TeacherName"], row["BirthDate"], row["Gender"], row["PhoneNumber"], row["Email"], row["Password"], row["Role"], "Update");
            }
        }

        void MasterTeacher_formClosed  (object sender, FormClosedEventArgs e)
        {

        }

        public MasterTeacher(bool isNewData)
        {
            InitializeComponent();
            this.isNewData = isNewData;
        }
        

        

        private void MasterTeacher_Load(object sender, EventArgs e)
        { 
            LoadData();
            semula();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadData(txtSearch.Text);
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string Query = "";
            if (controlCore.IsValidEmpty(this))
            {
                MessageBox.Show("Semua field wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                string teacherName = txtBoxNameTeacher.Text.Replace("'", "''");
                string birthDate = DtpBirthDate.Value.ToString("yyyy-MM-dd");
                string gender = (GenderMale.Checked ? "M" : "F").Replace("'", "''");
                string phone = txtBoxPhoneNum.Text.Replace("'", "''");
                string email = txtBoxEmail.Text.Replace("'", "''");
                string password = txtBoxPassword.Text.Replace("'", "''");
                string role = CbRole.Text.Replace("'", "''");

                if (gender.Length > 1)
                {
                    MessageBox.Show("Gender hanya boleh 1 karakter (contoh: 'M' atau 'F')");
                    return;
                }

                Query = "INSERT INTO Teacher (TeacherName, BirthDate, Gender, PhoneNumber, Email, Password, Role) VALUES (" +
                        "'" + teacherName + "', " +
                        "'" + birthDate + "', " +
                        "'" + gender + "', " +
                        "'" + phone + "', " +
                        "'" + email + "', " +
                        "'" + password + "', " +
                        "'" + role + "')";
            }

            DbHelper.ExecuteQuery(Query);
            LoadData();
            semula();
            DataClear("");
            MessageBox.Show("Success Insert data!");

        }

        private void GenderMale_CheckedChanged(object sender, EventArgs e)
        {
            
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            menuTerkunci(true);
            modeInsert(false);
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            menuTerkunci(false);
            DataClear("");
            btnSave.Enabled = true;
            semula();
            GlobalVariabel.CurrentTeacherCell = null;
        }
        

        private void DgViewData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            GenderFemale.Checked = false;
            GenderMale.Checked = false;
            int gender = 0;
            for(int i=0;i<DgViewData.ColumnCount;i++) if (DgViewData.Columns[i].HeaderText == "Gender")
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
                txtBoxTeacherID.Enabled = false;
                btnInsert.Enabled = false;
                btnSave.Enabled = false;
                update();
                //if (DgViewData[gender, e.RowIndex].Value + "" == "M") GenderMale.Checked = true;
                //else if (DgViewData[gender, e.RowIndex].Value + "" == "F") GenderFemale.Checked = true;
            }
        }
        private void stringName ()
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string Query = "";
            if (GlobalVariabel.CurrentTeacherCell == null )
            {
                MessageBox.Show("Silakan pilih data yang ingin diupdate dari tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                    string TeacherName = txtBoxNameTeacher.Text.Replace("'", "''");
                    string BirthDate = DtpBirthDate.Value.ToString("yyyy-MM-dd");
                    string gender = (GenderMale.Checked ? "M" : "F").Replace("'", "''");
                    string PhoneNum = txtBoxPhoneNum.Text.Replace("'", "''");
                    string Email = txtBoxEmail.Text.Replace("'", "''");
                    string Password = txtBoxPassword.Text.Replace("'", "''");
                    string Role = CbRole.Text.Replace("'", "''");
                    if (gender.Length > 1)
                    {
                        MessageBox.Show("Gender hanya boleh 1 karakter (contoh: 'M' atau 'F')");
                        return;
                    }

                    Query = "update Teacher set " +
                                   "TeacherName = '" + TeacherName + "'," +
                                   "BirthDate = '" + BirthDate + "'," +
                                   "Gender = '" + gender + "'," +
                                   "PhoneNumber = '" + PhoneNum + "'," +
                                   "Email = '" + Email + "'," +
                                   "Password = '" + Password + "'," +
                                   "Role = '" + Role + "' " +
                                   "where TeacherID = '" + GlobalVariabel.CurrentTeacherCell + "'";
                

                
            }
            
            //if (isNewData)
            //{

            //    string TeacherName = txtBoxNameTeacher.Text.Replace("'", "''");
            //    string BirthDate = DtpBirthDate.Value.ToString("yyyy-MM-dd");
            //    string gender = (GenderMale.Checked ? "M" : "F").Replace("'", "''");
            //    string PhoneNum = txtBoxPhoneNum.Text.Replace("'", "''");
            //    string Email = txtBoxEmail.Text.Replace("'", "''");
            //    string Password = txtBoxPassword.Text.Replace("'", "''");
            //    string Role = CbRole.Text.Replace("'", "''");


            //    string role = CbRole.Text.Replace("'", "''");

            //    if (gender.Length > 1)
            //    {
            //        MessageBox.Show("Gender hanya boleh 1 karakter (contoh: 'M' atau 'F')");
            //        return;
            //    }

            //    Query = "update Student set " +
            //                   "TeacherName = '" + TeacherName + "'," +
            //                   "BirthDate = '" + BirthDate + "'," +
            //                   "Gender = '" + gender + "'," +
            //                   "PhoneNumber = '" + PhoneNum + "'," +
            //                   "Email = '" + Email + "'," +
            //                   "Password = '" + Password + "'," +
            //                   "Role = '" + Role + "' " +
            //                   "where TeacherID = '" + GlobalVariabel.CurrentTeacherCell + "'";
            //}

            DbHelper.ExecuteQuery(Query);
            LoadData();
            MessageBox.Show("Success Update data!");
        }

        private void MasterTeacher_FormClosed_1(object sender, FormClosedEventArgs e)
        {
            new AdminMenu().Show();
        }
        void update()
        {
            string Query = "select * from Teacher where TeacherID = '" + GlobalVariabel.CurrentTeacherCell + "'";
            var DataCheck = DbHelper.GetDataByQuery(Query);
            var DataRow = DataCheck.Rows[0];

            txtBoxTeacherID.Text = DataRow["TeacherId"].ToString();
            txtBoxNameTeacher.Text = DataRow["TeacherName"].ToString();
            DtpBirthDate.Text = DataRow["BirthDate"].ToString();
            txtBoxPhoneNum.Text = DataRow["PhoneNumber"].ToString();
            txtBoxEmail.Text = DataRow["Email"].ToString();
            txtBoxPassword.Text = DataRow["Password"].ToString();
            CbRole.Text = DataRow["Role"].ToString();

        }
        private void  DataClear(string okeGas)
        {
            txtBoxNameTeacher.Text = okeGas;
            txtBoxTeacherID.Text = okeGas;
            DtpBirthDate.Text = okeGas;
            txtBoxPhoneNum.Text = okeGas;
            txtBoxEmail.Text = okeGas;
            txtBoxPassword.Text = okeGas;
            CbRole.Text = okeGas;
            GenderFemale.Checked = false;
            GenderMale.Checked = false; 
            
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
            txtBoxTeacherID.Enabled = benar;
            txtBoxNameTeacher.Enabled = benar;
            txtBoxEmail.Enabled = benar;
            txtBoxPassword.Enabled = benar;
            GenderMale.Enabled = benar;
            GenderFemale.Enabled = benar;
            txtBoxPhoneNum.Enabled = benar;
            CbRole.Enabled = benar;
            DtpBirthDate.Enabled = benar;
            btnSave.Enabled = benar;
            btnCancel.Enabled = benar;
        }

        private void DgViewData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            string Query = "";
            if (GlobalVariabel.CurrentTeacherCell == null)
            {
                MessageBox.Show("Silakan pilih data yang ingin di hapus dari tabel terlebih dahulu!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                Query = "Delete From Teacher Where TeacherID = '" + GlobalVariabel.CurrentTeacherCell + "'";
            }

            DbHelper.ExecuteQuery(Query);
            LoadData();
            DataClear("");
            semula();
            MessageBox.Show("Success Delete data!");
        }
        //void menuTerbuka()
        //{
        //    txtBoxTeacherID.Enabled = true;
        //    txtBoxNameTeacher.Enabled = true;
        //    txtBoxEmail.Enabled = true;
        //    txtBoxPassword.Enabled = true;
        //    txtBoxGender.Enabled = true;
        //    txtBoxPhoneNum.Enabled = true;
        //    CbRole.Enabled = true;
        //    DtpBirthDate.Enabled = true;
        //}
    }
}
