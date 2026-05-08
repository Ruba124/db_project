namespace HospitalApp
{
    partial class MedicationForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvMeds;
        private System.Windows.Forms.TextBox txtCode, txtName, txtPrice, txtForm, txtCompany, txtCountry;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnClear;
        private System.Windows.Forms.Label lblCode, lblName, lblPrice, lblForm, lblExpiry, lblCompany, lblCountry, lblStatusMsg;
        private System.Windows.Forms.Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvMeds = new System.Windows.Forms.DataGridView();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.txtForm = new System.Windows.Forms.TextBox();
            this.txtCompany = new System.Windows.Forms.TextBox();
            this.txtCountry = new System.Windows.Forms.TextBox();
            this.dtpExpiry = new System.Windows.Forms.DateTimePicker();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            
            this.btnDelete = new System.Windows.Forms.Button();

// 3. Set properties
                this.btnDelete.Text = "Delete";
                this.btnDelete.Location = new System.Drawing.Point(430, 350); // Positioned below Update
                this.btnDelete.Size = new System.Drawing.Size(75, 30);
                this.btnDelete.Name = "btnDelete";
                this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // Labels
            this.lblCode = new System.Windows.Forms.Label() { Text = "Med Code:", Location = new System.Drawing.Point(12, 233), Size = new System.Drawing.Size(80, 20) };
            this.lblName = new System.Windows.Forms.Label() { Text = "Name:", Location = new System.Drawing.Point(12, 263), Size = new System.Drawing.Size(80, 20) };
            this.lblPrice = new System.Windows.Forms.Label() { Text = "Price:", Location = new System.Drawing.Point(12, 293), Size = new System.Drawing.Size(80, 20) };
            this.lblForm = new System.Windows.Forms.Label() { Text = "Form:", Location = new System.Drawing.Point(12, 323), Size = new System.Drawing.Size(80, 20) };
            this.lblExpiry = new System.Windows.Forms.Label() { Text = "Expiry:", Location = new System.Drawing.Point(280, 233), Size = new System.Drawing.Size(60, 20) };
            this.lblCompany = new System.Windows.Forms.Label() { Text = "Company:", Location = new System.Drawing.Point(280, 263), Size = new System.Drawing.Size(60, 20) };
            this.lblCountry = new System.Windows.Forms.Label() { Text = "Country:", Location = new System.Drawing.Point(280, 293), Size = new System.Drawing.Size(60, 20) };
            this.lblStatusMsg = new System.Windows.Forms.Label() { Text = "", ForeColor = System.Drawing.Color.Blue, Location = new System.Drawing.Point(12, 350), Size = new System.Drawing.Size(300, 20) };

            ((System.ComponentModel.ISupportInitialize)(this.dgvMeds)).BeginInit();
            this.SuspendLayout();

            // Grid
            this.dgvMeds.Location = new System.Drawing.Point(12, 12);
            this.dgvMeds.Size = new System.Drawing.Size(560, 200);
            this.dgvMeds.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMeds_CellClick);

            // Inputs
            this.txtCode.Location = new System.Drawing.Point(100, 230); this.txtCode.Size = new System.Drawing.Size(150, 20);
            this.txtName.Location = new System.Drawing.Point(100, 260); this.txtName.Size = new System.Drawing.Size(150, 20);
            this.txtPrice.Location = new System.Drawing.Point(100, 290); this.txtPrice.Size = new System.Drawing.Size(150, 20);
            this.txtForm.Location = new System.Drawing.Point(100, 320); this.txtForm.Size = new System.Drawing.Size(150, 20);
            this.dtpExpiry.Location = new System.Drawing.Point(350, 230); this.dtpExpiry.Size = new System.Drawing.Size(150, 20);
            this.txtCompany.Location = new System.Drawing.Point(350, 260); this.txtCompany.Size = new System.Drawing.Size(150, 20);
            this.txtCountry.Location = new System.Drawing.Point(350, 290); this.txtCountry.Size = new System.Drawing.Size(150, 20);

            // Buttons
            this.btnAdd.Text = "Add New"; this.btnAdd.Location = new System.Drawing.Point(350, 320); this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.Text = "Update"; this.btnUpdate.Location = new System.Drawing.Point(430, 320); this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            this.btnClear.Text = "Clear"; this.btnClear.Location = new System.Drawing.Point(510, 320); this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.ClientSize = new System.Drawing.Size(600, 400);
            this.Controls.AddRange(new System.Windows.Forms.Control[] { 
                this.dgvMeds, this.txtCode, this.txtName, this.txtPrice, this.txtForm, this.dtpExpiry, this.txtCompany, this.txtCountry,
                this.lblCode, this.lblName, this.lblPrice, this.lblForm, this.lblExpiry, this.lblCompany, this.lblCountry, this.lblStatusMsg,
                this.btnAdd, this.btnUpdate, this.btnClear, this.btnDelete
            });
            this.Text = "Medication Management";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeds)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}