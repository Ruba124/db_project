using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalApp
{
    public partial class AppointmentsForm : Form
    {
        public AppointmentsForm()
        {
            InitializeComponent();
        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
            LoadPatientsCombo();
            LoadDoctorsCombo();
            LoadAppointments();
        }

        private void LoadPatientsCombo()
        {
            DataTable dt = new DataTable();
            SqlConnection con = DBHelper.GetConnection();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT PID, F_name+' '+L_name AS FullName FROM Patient ORDER BY F_name", con);
                SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
                reader.Close();
            }
            catch (Exception ex) { MessageBox.Show("Error loading patients:\n" + ex.Message); }
            finally { con.Close(); }

            cmbPatient.DisplayMember = "FullName";
            cmbPatient.ValueMember = "PID";
            cmbPatient.DataSource = dt;
        }

        private void LoadDoctorsCombo()
        {
            DataTable dt = new DataTable();
            SqlConnection con = DBHelper.GetConnection();
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT DocID, F_name+' '+L_name+' ('+Specialization+')' AS Info FROM Doctor ORDER BY F_name", con);
                SqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
                reader.Close();
            }
            catch (Exception ex) { MessageBox.Show("Error loading doctors:\n" + ex.Message); }
            finally { con.Close(); }

            cmbDoctor.DisplayMember = "Info";
            cmbDoctor.ValueMember = "DocID";
            cmbDoctor.DataSource = dt;
        }

        private void LoadAppointments()
        {
            DataTable dt = DBHelper.ExecuteReader("GetAllAppointments");
            dgvAppointments.DataSource = dt;
            lblCount.Text = $"Total appointments: {dt.Rows.Count}";
        }

        private void dgvAppointments_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAppointments.CurrentRow == null) return;
            DataGridViewRow row = dgvAppointments.CurrentRow;

            txtAppID.Text = row.Cells["AppID"].Value?.ToString();
            if (DateTime.TryParse(row.Cells["Date"].Value?.ToString(), out DateTime d))
                dtpDate.Value = d;
            if (TimeSpan.TryParse(row.Cells["Time"].Value?.ToString(), out TimeSpan t))
                dtpTime.Value = DateTime.Today.Add(t);
            txtNotes.Text = row.Cells["Notes"].Value?.ToString();

            string patName = row.Cells["PatientName"].Value?.ToString();
            string docName = row.Cells["DoctorName"].Value?.ToString();
            foreach (DataRowView drv in cmbPatient.Items)
                if (drv["FullName"].ToString() == patName) { cmbPatient.SelectedItem = drv; break; }
            foreach (DataRowView drv in cmbDoctor.Items)
                if (drv["Info"].ToString().StartsWith(docName)) { cmbDoctor.SelectedItem = drv; break; }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            SqlParameter[] p = {
                new SqlParameter("@Date",  dtpDate.Value.Date),
                new SqlParameter("@Time",  dtpTime.Value.TimeOfDay),
                new SqlParameter("@Notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim()),
                new SqlParameter("@PID",   (int)cmbPatient.SelectedValue),
                new SqlParameter("@DocID", (int)cmbDoctor.SelectedValue)
            };
            if (DBHelper.ExecuteNonQuery("InsertAppointment", p))
            {
                MessageBox.Show("Appointment added!");
                ClearFields(); LoadAppointments();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAppID.Text))
            { MessageBox.Show("Select an appointment first."); return; }

            SqlParameter[] p = {
                new SqlParameter("@AppID", int.Parse(txtAppID.Text)),
                new SqlParameter("@Date",  dtpDate.Value.Date),
                new SqlParameter("@Time",  dtpTime.Value.TimeOfDay),
                new SqlParameter("@Notes", string.IsNullOrWhiteSpace(txtNotes.Text) ? (object)DBNull.Value : txtNotes.Text.Trim()),
                new SqlParameter("@PID",   (int)cmbPatient.SelectedValue),
                new SqlParameter("@DocID", (int)cmbDoctor.SelectedValue)
            };
            if (DBHelper.ExecuteNonQuery("UpdateAppointment", p))
            {
                MessageBox.Show("Appointment updated!");
                ClearFields(); LoadAppointments();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtAppID.Text))
            { MessageBox.Show("Select an appointment first."); return; }

            if (MessageBox.Show($"Delete appointment ID {txtAppID.Text}?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                SqlParameter[] p = { new SqlParameter("@AppID", int.Parse(txtAppID.Text)) };
                if (DBHelper.ExecuteNonQuery("DeleteAppointment", p))
                {
                    MessageBox.Show("Appointment deleted.");
                    ClearFields(); LoadAppointments();
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) { ClearFields(); LoadAppointments(); }

        private void ClearFields()
        {
            txtAppID.Clear(); txtNotes.Clear();
            dtpDate.Value = DateTime.Today;
            dtpTime.Value = DateTime.Today;
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();
    }
}