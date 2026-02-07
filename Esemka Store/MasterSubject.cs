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
    public partial class MasterSubject : Form
    {
        bool IsNewData;
        public MasterSubject(bool IsNewData)
        {
            InitializeComponent();
            this.IsNewData = IsNewData;
        }

        private void MasterSubject_Load(object sender, EventArgs e)
        {
            LoadData();
            semula();
        }

        public void LoadData(string valueKeyword = "")
        {
            string Query = @"select * from Subject where SubjectName like '%" + valueKeyword + "%'";

            var DataCheck = DbHelper.GetDataByQuery(Query);
            DgViewData.Rows.Clear();
            foreach (DataRow row in DataCheck.Rows)
            {
                DgViewData.Rows.Add(row["SubjectID"], row["SubjectName"], row["MinimumCriteria"], row["IsPractice"]);
            }
        }
        void update()
        {
            string Query = "select * from Subject where SubjectID = '" + GlobalVariabel.CurrentTeacherCell + "'";
            var DataCheck = DbHelper.GetDataByQuery(Query);
            var DataRow = DataCheck.Rows[0];

            txtBoxSubjectID.Text = DataRow["SubjectID"].ToString();
            txtBoxNameSubject.Text = DataRow["SubjectName"].ToString();
            chckBoxIsPractice.Text = DataRow["IsPractice"].ToString();
            upDwnMinimum.Value = int.Parse(DataRow["MinimumCriteria"].ToString()); 
            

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

                string SubjectName = txtBoxNameSubject.Text.Replace("'", "''");
                string MinimumCriteria = upDwnMinimum.Value.ToString("yyyy-MM-dd");
                string IsPractice = chckBoxIsPractice.Checked ? "1" : "0";
                Query = "INSERT INTO Subject (SubjectName, MinimumCriteria, IsPractice) VALUES (" +
                        "'" + SubjectName + "', " +
                        "'" + MinimumCriteria + "', " +
                        "'" + IsPractice + "')";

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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            menuTerkunci(false);
            DataClear("");
            semula();
        }

        private void DgViewData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            chckBoxIsPractice.Checked = false;
            int gender = 0;
            for (int i = 0; i < DgViewData.ColumnCount; i++) if (DgViewData.Columns[i].HeaderText == "IsPractice")
                {
                    gender = i;
                    break;
                }
            if (DgViewData[gender, e.RowIndex].Value + "" == "1") chckBoxIsPractice.Checked = true;
            else if (DgViewData[gender, e.RowIndex].Value + "" == "0") chckBoxIsPractice.Checked = true;


            if (e.ColumnIndex == 0 ||
                e.ColumnIndex == 1 ||
                e.ColumnIndex == 2 ||
                e.ColumnIndex == 3 
                )
            {
                GlobalVariabel.CurrentTeacherCell = DgViewData.CurrentRow.Cells[0].Value.ToString();
                menuTerkunci(true);
                txtBoxSubjectID.Enabled = false;
                btnInsert.Enabled = false;
                update();

            }
        }

        private void MasterSubject_FormClosed(object sender, FormClosedEventArgs e)
        {
            new AdminMenu().Show();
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

                string SubjectName = txtBoxNameSubject.Text.Replace("'", "''");
                string MinimumCriteria = upDwnMinimum.Value.ToString("yyyy-MM-dd");
                string IsPractice = chckBoxIsPractice.Checked ? "1" : "0";


                Query = "update Subject set " +
                               "SubjectName = '" + SubjectName + "'," +
                               "MinimumCriteria = '" + MinimumCriteria + "'," +
                               "IsPractice = '" + IsPractice + "'," +
                               "where SubjectID = '" + GlobalVariabel.CurrentTeacherCell + "'";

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
                Query = "Delete From Subject Where SubjectID = '" + GlobalVariabel.CurrentTeacherCell + "'";
            }

            DbHelper.ExecuteQuery(Query);
            LoadData();
            semula();
            DataClear("");
            MessageBox.Show("Success Delete data!");
            GlobalVariabel.CurrentTeacherCell = null;
        }
        private void DataClear(string okeGas)
        {
            txtBoxNameSubject.Text = okeGas;
            txtBoxSubjectID.Text = okeGas;
            chckBoxIsPractice.Checked = false;
            upDwnMinimum.Enabled = false;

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
            txtBoxSubjectID.Enabled = benar;
            txtBoxNameSubject.Enabled = benar;
            upDwnMinimum.Enabled = benar;
            chckBoxIsPractice.Checked = benar;
            btnSave.Enabled = benar;
            btnCancel.Enabled = benar;
        }
    }
}
