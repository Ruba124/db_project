namespace HospitalApp
{
    partial class DoctorsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle    = new System.Windows.Forms.Label();
            this.panelLeft   = new System.Windows.Forms.Panel();
            this.panelRight  = new System.Windows.Forms.Panel();
            this.lblDocID    = new System.Windows.Forms.Label();
            this.txtDocID    = new System.Windows.Forms.TextBox();
            this.lblFName    = new System.Windows.Forms.Label();
            this.txtFName    = new System.Windows.Forms.TextBox();
            this.lblLName    = new System.Windows.Forms.Label();
            this.txtLName    = new System.Windows.Forms.TextBox();
            this.lblSpec     = new System.Windows.Forms.Label();
            this.txtSpec     = new System.Windows.Forms.TextBox();
            this.lblLicense  = new System.Windows.Forms.Label();
            this.txtLicense  = new System.Windows.Forms.TextBox();
            this.lblHire     = new System.Windows.Forms.Label();
            this.dtpHire     = new System.Windows.Forms.DateTimePicker();
            this.lblSalary   = new System.Windows.Forms.Label();
            this.txtSalary   = new System.Windows.Forms.TextBox();
            this.lblDept     = new System.Windows.Forms.Label();
            this.cmbDept     = new System.Windows.Forms.ComboBox();
            this.btnAdd      = new System.Windows.Forms.Button();
            this.btnUpdate   = new System.Windows.Forms.Button();
            this.btnDelete   = new System.Windows.Forms.Button();
            this.btnBack     = new System.Windows.Forms.Button();
            this.lblSearch   = new System.Windows.Forms.Label();
            this.txtSearch   = new System.Windows.Forms.TextBox();
            this.btnSearch   = new System.Windows.Forms.Button();
            this.btnRefresh  = new System.Windows.Forms.Button();
            this.dgvDoctors  = new System.Windows.Forms.DataGridView();
            this.lblCount    = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).BeginInit();
            this.SuspendLayout();

            // Header
            this.panelHeader.BackColor=System.Drawing.Color.FromArgb(39,174,96);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock=System.Windows.Forms.DockStyle.Top; this.panelHeader.Height=55;
            this.lblTitle.Dock=System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font=new System.Drawing.Font("Segoe UI",16F,System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor=System.Drawing.Color.White;
            this.lblTitle.Text="🩺  Doctor Management"; this.lblTitle.TextAlign=System.Drawing.ContentAlignment.MiddleCenter;

            // Left panel
            this.panelLeft.Location=new System.Drawing.Point(10,65);
            this.panelLeft.Size=new System.Drawing.Size(300,500);
            this.panelLeft.Controls.AddRange(new System.Windows.Forms.Control[]{
                this.lblDocID,this.txtDocID,this.lblFName,this.txtFName,this.lblLName,this.txtLName,
                this.lblSpec,this.txtSpec,this.lblLicense,this.txtLicense,this.lblHire,this.dtpHire,
                this.lblSalary,this.txtSalary,this.lblDept,this.cmbDept,
                this.btnAdd,this.btnUpdate,this.btnDelete,this.btnBack});

            int lx=5,tx=110,lw=100,tw=175,rowH=38,y=8;
            System.Windows.Forms.Label[] lbls={lblDocID,lblFName,lblLName,lblSpec,lblLicense,lblHire,lblSalary,lblDept};
            string[] ltxts={"Doctor ID:","First Name:","Last Name:","Specialization:","License No:","Hire Date:","Salary (EGP):","Department:"};
            System.Windows.Forms.Control[] flds={txtDocID,txtFName,txtLName,txtSpec,txtLicense,dtpHire,txtSalary,cmbDept};
            for(int i=0;i<lbls.Length;i++){
                lbls[i].Text=ltxts[i]; lbls[i].Location=new System.Drawing.Point(lx,y+3); lbls[i].Size=new System.Drawing.Size(lw,20);
                flds[i].Location=new System.Drawing.Point(tx,y); flds[i].Size=new System.Drawing.Size(tw,24); y+=rowH;
            }
            this.txtDocID.ReadOnly=true; this.txtDocID.BackColor=System.Drawing.Color.LightGray;
            this.dtpHire.Format=System.Windows.Forms.DateTimePickerFormat.Short;
            this.cmbDept.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;
            y+=8;
            System.Drawing.Color[] bc={System.Drawing.Color.FromArgb(39,174,96),System.Drawing.Color.FromArgb(230,126,34),System.Drawing.Color.FromArgb(192,57,43),System.Drawing.Color.FromArgb(127,140,141)};
            string[] bl={"➕ Add","✏️ Update","🗑 Delete","⬅ Back"};
            System.Windows.Forms.Button[] bArr={btnAdd,btnUpdate,btnDelete,btnBack};
            for(int i=0;i<bArr.Length;i++){
                bArr[i].Text=bl[i]; bArr[i].BackColor=bc[i]; bArr[i].ForeColor=System.Drawing.Color.White;
                bArr[i].FlatStyle=System.Windows.Forms.FlatStyle.Flat; bArr[i].FlatAppearance.BorderSize=0;
                bArr[i].Font=new System.Drawing.Font("Segoe UI",10F,System.Drawing.FontStyle.Bold);
                bArr[i].Size=new System.Drawing.Size(280,36); bArr[i].Location=new System.Drawing.Point(8,y+i*42);
                bArr[i].Cursor=System.Windows.Forms.Cursors.Hand;
            }
            this.btnAdd.Click+=new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.Click+=new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Click+=new System.EventHandler(this.btnDelete_Click);
            this.btnBack.Click+=new System.EventHandler(this.btnBack_Click);

            // Right panel
            this.panelRight.Location=new System.Drawing.Point(320,65);
            this.panelRight.Size=new System.Drawing.Size(660,490);
            this.panelRight.Controls.AddRange(new System.Windows.Forms.Control[]{
                this.lblSearch,this.txtSearch,this.btnSearch,this.btnRefresh,this.dgvDoctors,this.lblCount});

            this.lblSearch.Text="Specialization:"; this.lblSearch.Location=new System.Drawing.Point(5,12); this.lblSearch.Size=new System.Drawing.Size(95,22);
            this.txtSearch.Location=new System.Drawing.Point(105,8); this.txtSearch.Size=new System.Drawing.Size(210,26);
            this.btnSearch.Text="🔍 Search"; this.btnSearch.Location=new System.Drawing.Point(325,7); this.btnSearch.Size=new System.Drawing.Size(110,28);
            this.btnSearch.BackColor=System.Drawing.Color.FromArgb(39,174,96); this.btnSearch.ForeColor=System.Drawing.Color.White;
            this.btnSearch.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnSearch.FlatAppearance.BorderSize=0;
            this.btnSearch.Click+=new System.EventHandler(this.btnSearch_Click);
            this.btnRefresh.Text="🔄 Refresh"; this.btnRefresh.Location=new System.Drawing.Point(445,7); this.btnRefresh.Size=new System.Drawing.Size(100,28);
            this.btnRefresh.BackColor=System.Drawing.Color.FromArgb(127,140,141); this.btnRefresh.ForeColor=System.Drawing.Color.White;
            this.btnRefresh.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnRefresh.FlatAppearance.BorderSize=0;
            this.btnRefresh.Click+=new System.EventHandler(this.btnRefresh_Click);

            this.dgvDoctors.Location=new System.Drawing.Point(5,42); this.dgvDoctors.Size=new System.Drawing.Size(648,420);
            this.dgvDoctors.ReadOnly=true; this.dgvDoctors.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDoctors.MultiSelect=false; this.dgvDoctors.AllowUserToAddRows=false;
            this.dgvDoctors.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDoctors.BackgroundColor=System.Drawing.Color.White;
            this.dgvDoctors.ColumnHeadersDefaultCellStyle.BackColor=System.Drawing.Color.FromArgb(39,174,96);
            this.dgvDoctors.ColumnHeadersDefaultCellStyle.ForeColor=System.Drawing.Color.White;
            this.dgvDoctors.ColumnHeadersDefaultCellStyle.Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold);
            this.dgvDoctors.EnableHeadersVisualStyles=false;
            this.dgvDoctors.SelectionChanged+=new System.EventHandler(this.dgvDoctors_SelectionChanged);
            this.lblCount.Location=new System.Drawing.Point(5,467); this.lblCount.Size=new System.Drawing.Size(300,20);
            this.lblCount.Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Italic);
            this.lblCount.ForeColor=System.Drawing.Color.Gray;

            this.ClientSize=new System.Drawing.Size(995,570);
            this.Controls.AddRange(new System.Windows.Forms.Control[]{this.panelHeader,this.panelLeft,this.panelRight});
            this.Text="Hospital – Doctors"; this.StartPosition=System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle=System.Windows.Forms.FormBorderStyle.FixedSingle; this.MaximizeBox=false;
            this.Load+=new System.EventHandler(this.DoctorsForm_Load);

            this.panelHeader.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDoctors)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader,panelLeft,panelRight;
        private System.Windows.Forms.Label lblTitle,lblDocID,lblFName,lblLName,lblSpec,lblLicense,lblHire,lblSalary,lblDept,lblSearch,lblCount;
        private System.Windows.Forms.TextBox txtDocID,txtFName,txtLName,txtSpec,txtLicense,txtSalary,txtSearch;
        private System.Windows.Forms.DateTimePicker dtpHire;
        private System.Windows.Forms.ComboBox cmbDept;
        private System.Windows.Forms.Button btnAdd,btnUpdate,btnDelete,btnBack,btnSearch,btnRefresh;
        private System.Windows.Forms.DataGridView dgvDoctors;
    }
}
