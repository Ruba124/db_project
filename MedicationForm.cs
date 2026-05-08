using System;
using System.Data;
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
            // Using raw SQL based on your script columns
            dgvMeds.DataSource = DBHelper.ExecuteReaderSQL("GetAllMedications");
        }

        private void btnAdd_Click(object sender, EventArgs e)
{
    // Validation
    if (string.IsNullOrWhiteSpace(txtCode.Text)) { MessageBox.Show("Code is required."); return; }
    
    decimal price;
    if (!decimal.TryParse(txtPrice.Text, out price)) {
        MessageBox.Show("Please enter a valid price.");
        return;
    }

    
    SqlParameter[] p = {
        new SqlParameter("@Code", txtCode.Text),
        new SqlParameter("@MedName", txtName.Text), // Matches @MedName in SQL script
        new SqlParameter("@Price", price),
        new SqlParameter("@Form", txtForm.Text),
        new SqlParameter("@ExpiryDate", dtpExpiry.Value), // Matches @ExpiryDate in SQL script
        new SqlParameter("@CompanyName", txtCompany.Text), // Matches @CompanyName in SQL script
        new SqlParameter("@Country", txtCountry.Text)
    };

    // Execute the procedure
    if (DBHelper.ExecuteNonQuery("InsertMedication", p))
    {
        MessageBox.Show("Medication Added Successfully!");
        ResetForm();
    }
}
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text)) return;

            string sql = "UPDATE Medication SET Med_Name=@Name, Price=@Price, Form=@Form, " +
                         "Expiry_Date=@Expiry, Company_Name=@Company, Country=@Country WHERE Code=@Code";

            SqlParameter[] p = {
                new SqlParameter("@Code", txtCode.Text),
                new SqlParameter("@Name", txtName.Text),
                new SqlParameter("@Price", decimal.Parse(txtPrice.Text)),
                new SqlParameter("@Form", txtForm.Text),
                new SqlParameter("@Expiry", dtpExpiry.Value),
                new SqlParameter("@Company", txtCompany.Text),
                new SqlParameter("@Country", txtCountry.Text)
            };

            if (DBHelper.ExecuteNonQuery(sql, p))
            {
                MessageBox.Show("Medication Updated!");
                ResetForm();
            }
        }

        private void dgvMeds_CellClick(object sender, DataGridViewCellEventArgs e)
{
    if (e.RowIndex >= 0)
    {
        DataGridViewRow row = dgvMeds.Rows[e.RowIndex];
        
        // Safety check: if the first cell is empty, it's likely the "New Row" at the bottom
        if (row.Cells["Code"].Value == null || row.Cells["Code"].Value == DBNull.Value)
        {
            ResetForm();
            return;
        }

        txtCode.Text = row.Cells["Code"].Value?.ToString();
        txtCode.ReadOnly = true; 

        txtName.Text = row.Cells["Med_Name"].Value?.ToString() ?? "";
        txtPrice.Text = row.Cells["Price"].Value?.ToString() ?? "0";
        txtForm.Text = row.Cells["Form"].Value?.ToString() ?? "";
        
        // FIX: Check for DBNull before converting the Date
        object expiryVal = row.Cells["Expiry_Date"].Value;
        if (expiryVal != null && expiryVal != DBNull.Value)
        {
            dtpExpiry.Value = Convert.ToDateTime(expiryVal);
        }
        else
        {
            dtpExpiry.Value = DateTime.Now; // Default to today if empty
        }

        txtCompany.Text = row.Cells["Company_Name"].Value?.ToString() ?? "";
        txtCountry.Text = row.Cells["Country"].Value?.ToString() ?? "";

        btnAdd.Enabled = false;
        lblStatusMsg.Text = "Editing Mode: Update or Clear to add new.";
    }
}

        private void btnClear_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            txtCode.Clear();
            txtCode.ReadOnly = false;
            txtName.Clear();
            txtPrice.Clear();
            txtForm.Clear();
            txtCompany.Clear();
            txtCountry.Clear();
            dtpExpiry.Value = DateTime.Now;
            btnAdd.Enabled = true;
            lblStatusMsg.Text = "";
            LoadMedications();
        }
        private void btnDelete_Click(object sender, EventArgs e)
{
    // Ensure a medication is selected
    if (string.IsNullOrWhiteSpace(txtCode.Text))
    {
        MessageBox.Show("Please select a medication from the table to delete.");
        return;
    }

    // Ask for confirmation to prevent accidental deletion
    DialogResult result = MessageBox.Show($"Are you sure you want to delete {txtName.Text}?", 
        "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

    if (result == DialogResult.Yes)
    {
        SqlParameter[] p = { new SqlParameter("@Code", txtCode.Text) };

        // Call the procedure using your DBHelper
        if (DBHelper.ExecuteNonQuery("DeleteMedication", p))
        {
            MessageBox.Show("Medication deleted successfully.");
            ResetForm(); // Refresh grid and clear inputs
        }
    }
}
    }
}