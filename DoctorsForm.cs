using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalApp
{
    public partial class DoctorsForm : Form
    {
        public DoctorsForm()
        {
            InitializeComponent();
        }

        private void DoctorsForm_Load(object sender, EventArgs e)
        {
            LoadDepartmentsCombo();
            LoadDoctors();
        }

        private void LoadDepartmentsCombo()
        {
            DataTable dt = new DataTable();
            SqlConnection con = DBHelper.GetConnection();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT DepID, DepName FROM Department ORDER BY DepName", con);
                SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading departments:\n" + ex.Message);
            }
            finally { con.Close(); }

            cmbDept.DisplayMember = "DepName";
            cmbDept.ValueMember = "DepID";
            cmbDept.DataSource = dt;
        }

        private void LoadDoctors()
        {
            DataTable dt = DBHelper.ExecuteReader("GetAllDoctors");
            dgvDoctors.DataSource = dt;
            lblCount.Text = $"Total doctors: {dt.Rows.Count}";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SqlParameter[] p = { new SqlParameter("@Spec", txtSearch.Text.Trim()) };
            DataTable dt = DBHelper.ExecuteReader("GetDoctorsBySpecialization", p);
            dgvDoctors.DataSource = dt;
            lblCount.Text = $"Results: {dt.Rows.Count}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear(); ClearFields(); LoadDoctors();
        }

        private void dgvDoctors_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDoctors.CurrentRow == null) return;
            DataGridViewRow row = dgvDoctors.CurrentRow;

            txtDocID.Text = row.Cells["DocID"].Value?.ToString();
            string[] parts = row.Cells["FullName"].Value?.ToString().Split(' ') ?? new string[0];
            txtFName.Text = parts.Length > 0 ? parts[0] : "";
            txtLName.Text = parts.Length > 1 ? parts[1] : "";
            txtSpec.Text = row.Cells["Specialization"].Value?.ToString();
            txtSalary.Text = row.Cells["Salary"].Value?.ToString();

            string depName = row.Cells["DepName"].Value?.ToString();
            foreach (DataRowView drv in cmbDept.Items)
                if (drv["DepName"].ToString() == depName) { cmbDept.SelectedItem = drv; break; }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            SqlParameter[] p = {
                new SqlParameter("@FName",          txtFName.Text.Trim()),
                new SqlParameter("@LName",          txtLName.Text.Trim()),
                new SqlParameter("@Specialization", txtSpec.Text.Trim()),
                new SqlParameter("@LicenseNo",      txtLicense.Text.Trim()),
                new SqlParameter("@HireDate",       dtpHire.Value.Date),
                new SqlParameter("@Salary",         decimal.Parse(txtSalary.Text)),
                new SqlParameter("@DepID",          (object)cmbDept.SelectedValue ?? DBNull.Value)
            };
            if (DBHelper.ExecuteNonQuery("InsertDoctor", p))
            {
                MessageBox.Show("Doctor added successfully!");
                ClearFields(); LoadDoctors();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDocID.Text))
            { MessageBox.Show("Select a doctor first."); return; }
            if (!ValidateInput()) return;

            SqlParameter[] p = {
                new SqlParameter("@DocID",          int.Parse(txtDocID.Text)),
                new SqlParameter("@FName",          txtFName.Text.Trim()),
                new SqlParameter("@LName",          txtLName.Text.Trim()),
                new SqlParameter("@Specialization", txtSpec.Text.Trim()),
                new SqlParameter("@Salary",         decimal.Parse(txtSalary.Text)),
                new SqlParameter("@DepID",          (object)cmbDept.SelectedValue ?? DBNull.Value)
            };
            if (DBHelper.ExecuteNonQuery("UpdateDoctor", p))
            {
                MessageBox.Show("Doctor updated!");
                ClearFields(); LoadDoctors();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtDocID.Text))
            { MessageBox.Show("Select a doctor first."); return; }

            if (MessageBox.Show($"Delete doctor ID {txtDocID.Text}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SqlParameter[] p = { new SqlParameter("@DocID", int.Parse(txtDocID.Text)) };
                if (DBHelper.ExecuteNonQuery("DeleteDoctor", p))
                {
                    MessageBox.Show("Doctor deleted.");
                    ClearFields(); LoadDoctors();
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFName.Text) || string.IsNullOrWhiteSpace(txtLName.Text) ||
                string.IsNullOrWhiteSpace(txtSpec.Text) || string.IsNullOrWhiteSpace(txtSalary.Text))
            { MessageBox.Show("All fields except License are required."); return false; }
            if (!decimal.TryParse(txtSalary.Text, out _))
            { MessageBox.Show("Salary must be a number."); return false; }
            return true;
        }

        private void ClearFields()
        {
            txtDocID.Clear(); txtFName.Clear(); txtLName.Clear();
            txtSpec.Clear(); txtSalary.Clear(); txtLicense.Clear();
            dtpHire.Value = DateTime.Today;
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();
    }
}