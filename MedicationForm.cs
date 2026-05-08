using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalApp
{
    public partial class MedicationForm : Form
    {
        public MedicationForm()
        {
            InitializeComponent();
            LoadMedications();
        }

        private void LoadMedications()
        {
            dgvMeds.DataSource = DBHelper.ExecuteReaderSQL("SELECT * FROM Medication");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtDosage.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            int stock;
            if (!int.TryParse(txtStock.Text, out stock))
            {
                MessageBox.Show("Stock must be a whole number.");
                return;
            }

            string sql = string.Format(
                "INSERT INTO Medication (Name, Dosage, Stock) VALUES ('{0}', '{1}', {2})",
                txtName.Text.Replace("'", "''"),
                txtDosage.Text.Replace("'", "''"),
                stock);

            DBHelper.ExecuteReaderSQL(sql);
            LoadMedications();

            txtName.Text = "";
            txtDosage.Text = "";
            txtStock.Text = "";
        }
    }
}