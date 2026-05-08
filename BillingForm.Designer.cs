// namespace HospitalApp
// {
//     partial class BillingForm
//     {
//         private System.ComponentModel.IContainer components = null;
//         private System.Windows.Forms.DataGridView dgvBills;
//         private System.Windows.Forms.ComboBox cmbApp;
//         private System.Windows.Forms.TextBox txtAmount;
//         private System.Windows.Forms.TextBox txtTax;
//         private System.Windows.Forms.ComboBox cmbStatus;
//         private System.Windows.Forms.ComboBox cmbMethod;
//         private System.Windows.Forms.Button btnAdd;
//         private System.Windows.Forms.Button btnDelete;

//         protected override void Dispose(bool disposing)
//         {
//             if (disposing && (components != null)) components.Dispose();
//             base.Dispose(disposing);
//         }

//         private void InitializeComponent()
//         {
//             this.dgvBills = new System.Windows.Forms.DataGridView();
//             this.cmbApp = new System.Windows.Forms.ComboBox();
//             this.txtAmount = new System.Windows.Forms.TextBox();
//             this.txtTax = new System.Windows.Forms.TextBox();
//             this.cmbStatus = new System.Windows.Forms.ComboBox();
//             this.cmbMethod = new System.Windows.Forms.ComboBox();
//             this.btnAdd = new System.Windows.Forms.Button();
//             this.btnDelete = new System.Windows.Forms.Button();
//             ((System.ComponentModel.ISupportInitialize)(this.dgvBills)).BeginInit();
//             this.SuspendLayout();

//             // dgvBills
//             this.dgvBills.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//             this.dgvBills.Location = new System.Drawing.Point(12, 12);
//             this.dgvBills.Size = new System.Drawing.Size(560, 200);
//             this.dgvBills.Name = "dgvBills";
//             this.dgvBills.TabIndex = 0;
//             this.dgvBills.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBills_CellClick);

//             // cmbApp
//             this.cmbApp.Location = new System.Drawing.Point(12, 230);
//             this.cmbApp.Size = new System.Drawing.Size(200, 21);
//             this.cmbApp.Name = "cmbApp";
//             this.cmbApp.TabIndex = 1;

//             // txtAmount
//             this.txtAmount.Location = new System.Drawing.Point(12, 260);
//             this.txtAmount.Size = new System.Drawing.Size(200, 20);
//             this.txtAmount.Name = "txtAmount";
//             this.txtAmount.TabIndex = 2;

//             // txtTax
//             this.txtTax.Location = new System.Drawing.Point(12, 290);
//             this.txtTax.Size = new System.Drawing.Size(200, 20);
//             this.txtTax.Text = "14.0";
//             this.txtTax.Name = "txtTax";
//             this.txtTax.TabIndex = 3;

//             // cmbStatus
//             this.cmbStatus.Items.AddRange(new object[] { "Paid", "Unpaid" });
//             this.cmbStatus.Location = new System.Drawing.Point(12, 320);
//             this.cmbStatus.Size = new System.Drawing.Size(200, 21);
//             this.cmbStatus.Name = "cmbStatus";
//             this.cmbStatus.TabIndex = 4;
//             this.cmbStatus.SelectedIndex = 0;

//             // cmbMethod
//             this.cmbMethod.Items.AddRange(new object[] { "Cash", "Card", "Insurance" });
//             this.cmbMethod.Location = new System.Drawing.Point(12, 350);
//             this.cmbMethod.Size = new System.Drawing.Size(200, 21);
//             this.cmbMethod.Name = "cmbMethod";
//             this.cmbMethod.TabIndex = 5;
//             this.cmbMethod.SelectedIndex = 0;

//             // btnAdd
//             this.btnAdd.Text = "Add Bill";
//             this.btnAdd.Location = new System.Drawing.Point(230, 230);
//             this.btnAdd.Size = new System.Drawing.Size(100, 30);
//             this.btnAdd.Name = "btnAdd";
//             this.btnAdd.TabIndex = 6;
//             this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

//             // btnDelete
//             this.btnDelete.Text = "Delete Selected";
//             this.btnDelete.Location = new System.Drawing.Point(230, 270);
//             this.btnDelete.Size = new System.Drawing.Size(110, 30);
//             this.btnDelete.Name = "btnDelete";
//             this.btnDelete.TabIndex = 7;
//             this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

//             // Form
//             this.ClientSize = new System.Drawing.Size(600, 450);
//             this.Controls.Add(this.btnDelete);
//             this.Controls.Add(this.btnAdd);
//             this.Controls.Add(this.cmbMethod);
//             this.Controls.Add(this.cmbStatus);
//             this.Controls.Add(this.txtTax);
//             this.Controls.Add(this.txtAmount);
//             this.Controls.Add(this.cmbApp);
//             this.Controls.Add(this.dgvBills);
//             this.Text = "Billing Management";
//             this.Name = "BillingForm";
//             ((System.ComponentModel.ISupportInitialize)(this.dgvBills)).EndInit();
//             this.ResumeLayout(false);
//             this.PerformLayout();
//         }
//     }
// }
namespace HospitalApp
{
    partial class BillingForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvBills;
        private System.Windows.Forms.ComboBox cmbApp;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.TextBox txtTax;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbMethod;
        private System.Windows.Forms.Button btnAdd;
       
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnClear;
        // New Labels
        private System.Windows.Forms.Label lblApp, lblAmount, lblTax, lblStatus, lblMethod, lblMessage;

        private void InitializeComponent()
        {
            this.dgvBills = new System.Windows.Forms.DataGridView();
            this.cmbApp = new System.Windows.Forms.ComboBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.txtTax = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbMethod = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
          
            this.btnUpdate = new System.Windows.Forms.Button();
            // Add these lines inside InitializeComponent() for each ComboBox
this.cmbApp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
this.cmbMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            
            // Initializing Labels
            this.lblApp = new System.Windows.Forms.Label() { Text = "Appointment:", Location = new System.Drawing.Point(12, 233), Size = new System.Drawing.Size(80, 20) };
            this.lblAmount = new System.Windows.Forms.Label() { Text = "Amount:", Location = new System.Drawing.Point(12, 263), Size = new System.Drawing.Size(80, 20) };
            this.lblTax = new System.Windows.Forms.Label() { Text = "Tax %:", Location = new System.Drawing.Point(12, 293), Size = new System.Drawing.Size(80, 20) };
            this.lblStatus = new System.Windows.Forms.Label() { Text = "Status:", Location = new System.Drawing.Point(12, 323), Size = new System.Drawing.Size(80, 20) };
            this.lblMethod = new System.Windows.Forms.Label() { Text = "Method:", Location = new System.Drawing.Point(12, 353), Size = new System.Drawing.Size(80, 20) };
            this.lblMessage = new System.Windows.Forms.Label() { 
                Text = "No appointments available to bill.", 
                ForeColor = System.Drawing.Color.Red, 
                Location = new System.Drawing.Point(340, 235), 
                Size = new System.Drawing.Size(200, 20), 
                Visible = false 
            };

            ((System.ComponentModel.ISupportInitialize)(this.dgvBills)).BeginInit();
            this.SuspendLayout();

            this.btnUpdate.Text = "Update Bill";
            this.btnUpdate.Location = new System.Drawing.Point(310, 310); // Placed below Delete button
            this.btnUpdate.Size = new System.Drawing.Size(110, 30);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnClear = new System.Windows.Forms.Button();
            this.btnClear.Text = "Clear / New Bill";
            this.btnClear.Location = new System.Drawing.Point(310, 350); // Position it below Update
            this.btnClear.Size = new System.Drawing.Size(110, 30);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.Controls.Add(this.btnClear);

            // 4. Add it to the Form Controls
            this.Controls.Add(this.btnUpdate);

            // dgvBills
            this.dgvBills.Location = new System.Drawing.Point(12, 12);
            this.dgvBills.Size = new System.Drawing.Size(560, 200);
            this.dgvBills.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBills_CellClick);

            // Inputs (Adjusted X to 100 to make room for labels)
            this.cmbApp.Location = new System.Drawing.Point(100, 230);
            this.cmbApp.Size = new System.Drawing.Size(200, 21);

            this.txtAmount.Location = new System.Drawing.Point(100, 260);
            this.txtAmount.Size = new System.Drawing.Size(200, 20);

            this.txtTax.Location = new System.Drawing.Point(100, 290);
            this.txtTax.Size = new System.Drawing.Size(200, 20);
            this.txtTax.Text = "14.0";

            this.cmbStatus.Items.AddRange(new object[] { "Paid", "Unpaid" });
            this.cmbStatus.Location = new System.Drawing.Point(100, 320);
            this.cmbStatus.Size = new System.Drawing.Size(200, 21);

            this.cmbMethod.Items.AddRange(new object[] { "Cash", "Card", "Insurance" });
            this.cmbMethod.Location = new System.Drawing.Point(100, 350);
            this.cmbMethod.Size = new System.Drawing.Size(200, 21);

            // Buttons
            this.btnAdd.Text = "Add Bill";
            this.btnAdd.Location = new System.Drawing.Point(310, 270); 
            this.btnAdd.Size = new System.Drawing.Size(100, 30);
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

          

            // Form
            this.ClientSize = new System.Drawing.Size(600, 450);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { 
                this.lblApp, this.lblAmount, this.lblTax, this.lblStatus, this.lblMethod, this.lblMessage,
                 this.btnAdd, this.cmbMethod, this.cmbStatus, this.txtTax, this.txtAmount, this.cmbApp, this.dgvBills 
            });
            this.Text = "Billing Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvBills)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}