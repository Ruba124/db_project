namespace HospitalApp
{
    partial class MedicationForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvMeds;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtDosage;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Button btnAdd;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvMeds = new System.Windows.Forms.DataGridView();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtDosage = new System.Windows.Forms.TextBox();
            this.txtStock = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeds)).BeginInit();
            this.SuspendLayout();

            // dgvMeds
            this.dgvMeds.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMeds.Location = new System.Drawing.Point(12, 12);
            this.dgvMeds.Size = new System.Drawing.Size(400, 200);
            this.dgvMeds.Name = "dgvMeds";
            this.dgvMeds.TabIndex = 0;

            // txtName
            this.txtName.Location = new System.Drawing.Point(12, 230);
            this.txtName.Size = new System.Drawing.Size(200, 20);
            this.txtName.Name = "txtName";
            this.txtName.TabIndex = 1;

            // txtDosage
            this.txtDosage.Location = new System.Drawing.Point(12, 260);
            this.txtDosage.Size = new System.Drawing.Size(200, 20);
            this.txtDosage.Name = "txtDosage";
            this.txtDosage.TabIndex = 2;

            // txtStock
            this.txtStock.Location = new System.Drawing.Point(12, 290);
            this.txtStock.Size = new System.Drawing.Size(200, 20);
            this.txtStock.Name = "txtStock";
            this.txtStock.TabIndex = 3;

            // btnAdd
            this.btnAdd.Text = "Add Stock";
            this.btnAdd.Location = new System.Drawing.Point(120, 230);
            this.btnAdd.Size = new System.Drawing.Size(90, 30);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.TabIndex = 4;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(450, 350);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtStock);
            this.Controls.Add(this.txtDosage);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.dgvMeds);
            this.Text = "Pharmacy Inventory";
            this.Name = "MedicationForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvMeds)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
