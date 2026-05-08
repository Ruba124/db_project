using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace HospitalApp
{
    public partial class BillingForm : Form
    {
        private int selectedBillID = -1;

        public BillingForm()
        {
            InitializeComponent();
            LoadBills();
            LoadUnbilledAppointments();
        }

        private void LoadBills()
        {
            dgvBills.DataSource = DBHelper.ExecuteReader("GetAllBills");
        }

        // private void LoadUnbilledAppointments()
        // {
        //     DataTable dt = DBHelper.ExecuteReaderSQL(
        //         "SELECT AppID, " +
        //         "CONCAT(CONVERT(varchar,Date,23),' - AppID ',AppID) AS Description " +
        //         "FROM Appointment WHERE AppID NOT IN (SELECT App_ID FROM Bill WHERE App_ID IS NOT NULL)");

        //     cmbApp.DataSource = dt;
        //     cmbApp.DisplayMember = "Description";
        //     cmbApp.ValueMember = "AppID";
        // }
        private void LoadUnbilledAppointments()
{
    // Fetching Appointment ID specifically
    DataTable dt = DBHelper.ExecuteReaderSQL(
        "SELECT AppID, " +
        "CONCAT(CONVERT(varchar,Date,23),' - AppID ',AppID) AS Description " +
        "FROM Appointment WHERE AppID NOT IN (SELECT App_ID FROM Bill WHERE App_ID IS NOT NULL)");

    cmbApp.DataSource = dt;
    cmbApp.DisplayMember = "Description";
    cmbApp.ValueMember = "AppID";

    // Logic: Disable Add Button if no appointments need billing
    if (dt == null || dt.Rows.Count == 0)
    {
        btnAdd.Enabled = false; 
        lblMessage.Text = "All appointments have bills. Use 'Update' for existing ones.";
        lblMessage.Visible = true;
    }
    else
    {
        btnAdd.Enabled = true; // KEEP IT ENABLED
        lblMessage.Visible = false;
    }
}
private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
{
    if (e.RowIndex >= 0)
    {
        DataGridViewRow row = dgvBills.Rows[e.RowIndex];
        selectedBillID = Convert.ToInt32(row.Cells[0].Value);
        
        // Fill the boxes...
        txtAmount.Text = row.Cells["Cost"].Value?.ToString();
        // ... (rest of your fields)

        // LOGIC CHANGE:
        // Don't disable btnAdd! Just show the update message.
        lblMessage.ForeColor = System.Drawing.Color.Blue; // Change color to indicate 'Info' not 'Error'
        lblMessage.Text = "Editing Bill #" + selectedBillID ;
        lblMessage.Visible = true;
        
        btnUpdate.Enabled = true; // Make sure Update is ready
    }
}
// private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
// {
//     if (e.RowIndex >= 0)
//     {
//         DataGridViewRow row = dgvBills.Rows[e.RowIndex];
        
//         // Use the Column Index 0 for ID, or use Column Name if known
//         selectedBillID = Convert.ToInt32(row.Cells[0].Value);
        
//         // Use ?. and ?? to prevent null crashes if the DB has empty cells
//         txtAmount.Text = row.Cells["Cost"].Value?.ToString() ?? "0";
//         txtTax.Text = row.Cells["Tax"].Value?.ToString() ?? "0";
        
//         string status = row.Cells["Status"].Value?.ToString() ?? "Unpaid";
//         cmbStatus.SelectedItem = status;

//         object method = row.Cells["Payment_Method"].Value;
//         if (method == DBNull.Value || method == null)
//             cmbMethod.SelectedIndex = -1;
//         else
//             cmbMethod.SelectedItem = method.ToString();

//         // UI Logic
//         btnAdd.Enabled = false; 
//         btnUpdate.Enabled = true;
//         lblMessage.Visible = true;
//         lblMessage.Text = "Mode: Updating Bill ID " + selectedBillID;
//     }
// }

// private void dgvBills_CellClick(object sender, DataGridViewCellEventArgs e)
// {
//     if (e.RowIndex >= 0)
//     {
//         DataGridViewRow row = dgvBills.Rows[e.RowIndex];
//         selectedBillID = Convert.ToInt32(row.Cells[0].Value);
        
//         // Fill the fields for updating
//         txtAmount.Text = row.Cells["Cost"].Value.ToString();
//         txtTax.Text = row.Cells["Tax"].Value.ToString();
//         cmbStatus.SelectedItem = row.Cells["Status"].Value.ToString();
//         cmbMethod.SelectedItem = row.Cells["Payment_Method"].Value.ToString();
        
//         // When updating, we show that the Bill already exists
//         btnAdd.Enabled = false; 
//         lblMessage.Visible = true;
//         lblMessage.Text = "Updating existing bill mode.";
//     }
// }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbApp.SelectedValue == null) return;

            decimal amount, tax;
            if (!decimal.TryParse(txtAmount.Text, out amount) ||
                !decimal.TryParse(txtTax.Text, out tax))
            {
                MessageBox.Show("Please enter valid numbers for Amount and Tax.");
                return;
            }
              // 1. Get the status safely
string currentStatus = cmbStatus.SelectedItem?.ToString() ?? "Unpaid";

// 2. Determine the payment method safely
object paymentMethod;

if (currentStatus == "Unpaid")
{
    paymentMethod = DBNull.Value;
}
else
{
    // Only call ToString() if an item is actually selected
    paymentMethod = cmbMethod.SelectedItem != null 
        ? (object)cmbMethod.SelectedItem.ToString() 
        : (object)DBNull.Value;
}
            SqlParameter[] p = {
                new SqlParameter("@Cost", amount),
                new SqlParameter("@Tax", tax),
               
                new SqlParameter("@Status", cmbStatus.SelectedItem.ToString()),
                new SqlParameter("@PaymentMethod", paymentMethod),
                 new SqlParameter("@AppID", cmbApp.SelectedValue),
            };

            if (DBHelper.ExecuteNonQuery("InsertBill", p))
            {
                MessageBox.Show("Bill Created!");
                LoadBills();
                LoadUnbilledAppointments();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedBillID == -1) return;

            SqlParameter[] p = { new SqlParameter("@BillID", selectedBillID) };
            if (DBHelper.ExecuteNonQuery("sp_DeleteBill", p))
            {
                LoadBills();
                LoadUnbilledAppointments();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
{
    // Ensure a bill is selected from the table first
    if (selectedBillID == -1)
    {
        MessageBox.Show("Please select a bill from the table to update.");
        return;
    }

    // 1. Get status and handle logic for NULL payment method
    string currentStatus = cmbStatus.SelectedItem?.ToString() ?? "Unpaid";
    object paymentMethod;

    if (currentStatus == "Unpaid")
    {
        paymentMethod = DBNull.Value;
    }
    else
    {
        paymentMethod = cmbMethod.SelectedItem != null 
            ? (object)cmbMethod.SelectedItem.ToString() 
            : (object)DBNull.Value;
    }

    // 2. Prepare parameters for the "UpdateBillStatus" Procedure
    SqlParameter[] p = {
        new SqlParameter("@BillID", selectedBillID),
        new SqlParameter("@Status", currentStatus),
        new SqlParameter("@PaymentMethod", paymentMethod)
    };

    // 3. Execute and Refresh
    if (DBHelper.ExecuteNonQuery("UpdateBillStatus", p))
    {
        MessageBox.Show("Bill Updated Successfully!");
        LoadBills(); // Refresh the grid
        
        // Reset state
        selectedBillID = -1;
        btnAdd.Enabled = true; // Re-enable Add if needed
        lblMessage.Visible = false;
    }
}

private void btnClear_Click(object sender, EventArgs e)
{
    ResetForm();
}

private void ResetForm()
{
    // 1. Reset the selection tracking
    selectedBillID = -1;

    // 2. Clear the input fields
    txtAmount.Clear();
    txtTax.Text = "14.0"; // Reset to default
    cmbStatus.SelectedIndex = 0;
    cmbMethod.SelectedIndex = -1;

    // 3. Logic: Check if we can Add
    if (cmbApp.Items.Count > 0)
    {
        btnAdd.Enabled = true;
        lblMessage.Visible = false;
    }
    else
    {
        btnAdd.Enabled = false;
        lblMessage.Text = "No appointments available to add.";
        lblMessage.Visible = true;
    }

    // 4. Deselect the grid row
    dgvBills.ClearSelection();
}
        
    }
}

