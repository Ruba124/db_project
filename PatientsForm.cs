using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalApp
{
    public partial class PatientsForm : Form
    {
        public PatientsForm()
        {
            InitializeComponent();
        }

        private void PatientsForm_Load(object sender, EventArgs e)
        {
            LoadRoomsCombo();
            LoadPatients();
        }

        private void LoadRoomsCombo()
        {
            cmbRoom.Items.Clear();
            cmbRoom.Items.Add("-- None --");
            SqlConnection con = DBHelper.GetConnection();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT RoomNo FROM Room WHERE Status='Available' OR Status='Occupied' ORDER BY RoomNo", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                    cmbRoom.Items.Add(reader["RoomNo"].ToString());
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading rooms:\n" + ex.Message);
            }
            finally { con.Close(); }
            cmbRoom.SelectedIndex = 0;
        }

        private void LoadPatients()
        {
            DataTable dt = DBHelper.ExecuteReader("GetAllPatients");
            dgvPatients.DataSource = dt;
            if (dgvPatients.Columns.Count > 0)
            {
                dgvPatients.Columns["PID"].Width = 50;
                dgvPatients.Columns["FullName"].Width = 160;
                dgvPatients.Columns["Gender"].Width = 60;
                dgvPatients.Columns["Age"].Width = 50;
                dgvPatients.Columns["DOB"].Width = 110;
                dgvPatients.Columns["Room_No"].Width = 70;
            }
            lblCount.Text = $"Total patients: {dt.Rows.Count}";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string term = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(term)) { LoadPatients(); return; }
            SqlParameter[] p = { new SqlParameter("@SearchTerm", term) };
            DataTable dt = DBHelper.ExecuteReader("SearchPatients", p);
            dgvPatients.DataSource = dt;
            lblCount.Text = $"Results: {dt.Rows.Count}";
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            ClearFields();
            LoadPatients();
        }

        private void dgvPatients_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvPatients.CurrentRow == null) return;
            DataGridViewRow row = dgvPatients.CurrentRow;

            txtPID.Text = row.Cells["PID"].Value?.ToString();
            string[] parts = row.Cells["FullName"].Value?.ToString().Split(' ') ?? new string[0];
            txtFName.Text = parts.Length > 0 ? parts[0] : "";
            txtLName.Text = parts.Length > 1 ? parts[1] : "";
            cmbGender.SelectedItem = row.Cells["Gender"].Value?.ToString();

            if (DateTime.TryParse(row.Cells["DOB"].Value?.ToString(), out DateTime dob))
                dtpDOB.Value = dob;

            string room = row.Cells["Room_No"].Value?.ToString();
            cmbRoom.SelectedItem = string.IsNullOrEmpty(room) ? "-- None --" : room;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            int? roomNo = null;
            if (cmbRoom.SelectedItem?.ToString() != "-- None --")
                roomNo = int.Parse(cmbRoom.SelectedItem.ToString());

            SqlParameter[] p = {
                new SqlParameter("@FName",  txtFName.Text.Trim()),
                new SqlParameter("@LName",  txtLName.Text.Trim()),
                new SqlParameter("@Gender", cmbGender.SelectedItem.ToString()),
                new SqlParameter("@DOB",    dtpDOB.Value.Date),
                new SqlParameter("@RoomNo", (object)roomNo ?? DBNull.Value)
            };
            if (DBHelper.ExecuteNonQuery("InsertPatient", p))
            {
                MessageBox.Show("Patient added successfully!");
                ClearFields(); LoadPatients();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPID.Text))
            { MessageBox.Show("Please select a patient to update."); return; }
            if (!ValidateInput()) return;

            int? roomNo = null;
            if (cmbRoom.SelectedItem?.ToString() != "-- None --")
                roomNo = int.Parse(cmbRoom.SelectedItem.ToString());

            SqlParameter[] p = {
                new SqlParameter("@PID",    int.Parse(txtPID.Text)),
                new SqlParameter("@FName",  txtFName.Text.Trim()),
                new SqlParameter("@LName",  txtLName.Text.Trim()),
                new SqlParameter("@Gender", cmbGender.SelectedItem.ToString()),
                new SqlParameter("@DOB",    dtpDOB.Value.Date),
                new SqlParameter("@RoomNo", (object)roomNo ?? DBNull.Value)
            };
            if (DBHelper.ExecuteNonQuery("UpdatePatient", p))
            {
                MessageBox.Show("Patient updated successfully!");
                ClearFields(); LoadPatients();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPID.Text))
            { MessageBox.Show("Please select a patient to delete."); return; }

            if (MessageBox.Show($"Delete patient ID {txtPID.Text}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SqlParameter[] p = { new SqlParameter("@PID", int.Parse(txtPID.Text)) };
                if (DBHelper.ExecuteNonQuery("DeletePatient", p))
                {
                    MessageBox.Show("Patient deleted.");
                    ClearFields(); LoadPatients();
                }
            }
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFName.Text) || string.IsNullOrWhiteSpace(txtLName.Text))
            { MessageBox.Show("First and last name are required."); return false; }
            if (cmbGender.SelectedIndex < 0)
            { MessageBox.Show("Please select gender."); return false; }
            return true;
        }

        private void ClearFields()
        {
            txtPID.Clear(); txtFName.Clear(); txtLName.Clear();
            cmbGender.SelectedIndex = -1;
            dtpDOB.Value = DateTime.Today.AddYears(-30);
            cmbRoom.SelectedIndex = 0;
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();
    }
    
}