namespace HospitalApp
{
    partial class PatientsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader    = new System.Windows.Forms.Panel();
            this.lblTitle       = new System.Windows.Forms.Label();
            this.panelLeft      = new System.Windows.Forms.Panel();
            this.lblPID         = new System.Windows.Forms.Label();
            this.txtPID         = new System.Windows.Forms.TextBox();
            this.lblFName       = new System.Windows.Forms.Label();
            this.txtFName       = new System.Windows.Forms.TextBox();
            this.lblLName       = new System.Windows.Forms.Label();
            this.txtLName       = new System.Windows.Forms.TextBox();
            this.lblGender      = new System.Windows.Forms.Label();
            this.cmbGender      = new System.Windows.Forms.ComboBox();
            this.lblDOB         = new System.Windows.Forms.Label();
            this.dtpDOB         = new System.Windows.Forms.DateTimePicker();
            this.lblRoom        = new System.Windows.Forms.Label();
            this.cmbRoom        = new System.Windows.Forms.ComboBox();
            this.btnAdd         = new System.Windows.Forms.Button();
            this.btnUpdate      = new System.Windows.Forms.Button();
            this.btnDelete      = new System.Windows.Forms.Button();
            this.btnBack        = new System.Windows.Forms.Button();
            this.panelRight     = new System.Windows.Forms.Panel();
            this.lblSearch      = new System.Windows.Forms.Label();
            this.txtSearch      = new System.Windows.Forms.TextBox();
            this.btnSearch      = new System.Windows.Forms.Button();
            this.btnRefresh     = new System.Windows.Forms.Button();
            this.dgvPatients    = new System.Windows.Forms.DataGridView();
            this.lblCount       = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).BeginInit();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.FromArgb(41,128,185);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 55;
            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Text = "👤  Patient Management";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // panelLeft (form fields)
            this.panelLeft.Location = new System.Drawing.Point(10, 65);
            this.panelLeft.Size = new System.Drawing.Size(280, 490);
            this.panelLeft.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblPID, this.txtPID,
                this.lblFName, this.txtFName,
                this.lblLName, this.txtLName,
                this.lblGender, this.cmbGender,
                this.lblDOB, this.dtpDOB,
                this.lblRoom, this.cmbRoom,
                this.btnAdd, this.btnUpdate, this.btnDelete, this.btnBack
            });

            int lx=10, tx=100, lw=85, tw=165, rowH=38, curY=10;

            // PID (read-only)
            this.lblPID.Text="Patient ID:"; this.lblPID.Location=new System.Drawing.Point(lx,curY+3); this.lblPID.Size=new System.Drawing.Size(lw,20);
            this.txtPID.Location=new System.Drawing.Point(tx,curY); this.txtPID.Size=new System.Drawing.Size(tw,24); this.txtPID.ReadOnly=true; this.txtPID.BackColor=System.Drawing.Color.LightGray;
            curY+=rowH;

            this.lblFName.Text="First Name:"; this.lblFName.Location=new System.Drawing.Point(lx,curY+3); this.lblFName.Size=new System.Drawing.Size(lw,20);
            this.txtFName.Location=new System.Drawing.Point(tx,curY); this.txtFName.Size=new System.Drawing.Size(tw,24);
            curY+=rowH;

            this.lblLName.Text="Last Name:"; this.lblLName.Location=new System.Drawing.Point(lx,curY+3); this.lblLName.Size=new System.Drawing.Size(lw,20);
            this.txtLName.Location=new System.Drawing.Point(tx,curY); this.txtLName.Size=new System.Drawing.Size(tw,24);
            curY+=rowH;

            this.lblGender.Text="Gender:"; this.lblGender.Location=new System.Drawing.Point(lx,curY+3); this.lblGender.Size=new System.Drawing.Size(lw,20);
            this.cmbGender.Location=new System.Drawing.Point(tx,curY); this.cmbGender.Size=new System.Drawing.Size(tw,24);
            this.cmbGender.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGender.Items.AddRange(new object[]{"M","F"});
            curY+=rowH;

            this.lblDOB.Text="Date of Birth:"; this.lblDOB.Location=new System.Drawing.Point(lx,curY+3); this.lblDOB.Size=new System.Drawing.Size(lw,20);
            this.dtpDOB.Location=new System.Drawing.Point(tx,curY); this.dtpDOB.Size=new System.Drawing.Size(tw,24);
            this.dtpDOB.Format=System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDOB.Value=System.DateTime.Today.AddYears(-30);
            curY+=rowH;

            this.lblRoom.Text="Room No:"; this.lblRoom.Location=new System.Drawing.Point(lx,curY+3); this.lblRoom.Size=new System.Drawing.Size(lw,20);
            this.cmbRoom.Location=new System.Drawing.Point(tx,curY); this.cmbRoom.Size=new System.Drawing.Size(tw,24);
            this.cmbRoom.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;
            curY+=rowH+10;

            // Buttons
            System.Drawing.Color[] bc = {System.Drawing.Color.FromArgb(39,174,96), System.Drawing.Color.FromArgb(230,126,34), System.Drawing.Color.FromArgb(192,57,43), System.Drawing.Color.FromArgb(127,140,141)};
            string[] bl = {"➕ Add","✏️ Update","🗑 Delete","⬅ Back"};
            System.Windows.Forms.Button[] bArr = {btnAdd,btnUpdate,btnDelete,btnBack};
            for(int i=0;i<bArr.Length;i++){
                bArr[i].Text=bl[i]; bArr[i].BackColor=bc[i]; bArr[i].ForeColor=System.Drawing.Color.White;
                bArr[i].FlatStyle=System.Windows.Forms.FlatStyle.Flat; bArr[i].FlatAppearance.BorderSize=0;
                bArr[i].Font=new System.Drawing.Font("Segoe UI",10F,System.Drawing.FontStyle.Bold);
                bArr[i].Size=new System.Drawing.Size(260,36); bArr[i].Location=new System.Drawing.Point(10,curY+i*42);
                bArr[i].Cursor=System.Windows.Forms.Cursors.Hand;
            }
            this.btnAdd.Click+=new System.EventHandler(this.btnAdd_Click);
            this.btnUpdate.Click+=new System.EventHandler(this.btnUpdate_Click);
            this.btnDelete.Click+=new System.EventHandler(this.btnDelete_Click);
            this.btnBack.Click+=new System.EventHandler(this.btnBack_Click);

            // panelRight
            this.panelRight.Location = new System.Drawing.Point(300,65);
            this.panelRight.Size = new System.Drawing.Size(680,490);
            this.panelRight.Controls.AddRange(new System.Windows.Forms.Control[]{
                this.lblSearch,this.txtSearch,this.btnSearch,this.btnRefresh,this.dgvPatients,this.lblCount});

            this.lblSearch.Text="Search:"; this.lblSearch.Location=new System.Drawing.Point(5,12); this.lblSearch.Size=new System.Drawing.Size(55,22);
            this.txtSearch.Location=new System.Drawing.Point(65,8); this.txtSearch.Size=new System.Drawing.Size(250,26);
            this.btnSearch.Text="🔍 Search"; this.btnSearch.Location=new System.Drawing.Point(325,7); this.btnSearch.Size=new System.Drawing.Size(110,28);
            this.btnSearch.BackColor=System.Drawing.Color.FromArgb(41,128,185); this.btnSearch.ForeColor=System.Drawing.Color.White;
            this.btnSearch.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnSearch.FlatAppearance.BorderSize=0;
            this.btnSearch.Click+=new System.EventHandler(this.btnSearch_Click);
            this.btnRefresh.Text="🔄 Refresh"; this.btnRefresh.Location=new System.Drawing.Point(445,7); this.btnRefresh.Size=new System.Drawing.Size(110,28);
            this.btnRefresh.BackColor=System.Drawing.Color.FromArgb(127,140,141); this.btnRefresh.ForeColor=System.Drawing.Color.White;
            this.btnRefresh.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnRefresh.FlatAppearance.BorderSize=0;
            this.btnRefresh.Click+=new System.EventHandler(this.btnRefresh_Click);

            this.dgvPatients.Location=new System.Drawing.Point(5,42); this.dgvPatients.Size=new System.Drawing.Size(668,420);
            this.dgvPatients.ReadOnly=true; this.dgvPatients.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPatients.MultiSelect=false; this.dgvPatients.AllowUserToAddRows=false;
            this.dgvPatients.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPatients.BackgroundColor=System.Drawing.Color.White;
            this.dgvPatients.ColumnHeadersDefaultCellStyle.BackColor=System.Drawing.Color.FromArgb(41,128,185);
            this.dgvPatients.ColumnHeadersDefaultCellStyle.ForeColor=System.Drawing.Color.White;
            this.dgvPatients.ColumnHeadersDefaultCellStyle.Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold);
            this.dgvPatients.EnableHeadersVisualStyles=false;
            this.dgvPatients.SelectionChanged+=new System.EventHandler(this.dgvPatients_SelectionChanged);

            this.lblCount.Location=new System.Drawing.Point(5,467); this.lblCount.Size=new System.Drawing.Size(300,20);
            this.lblCount.Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Italic);
            this.lblCount.ForeColor=System.Drawing.Color.Gray;

            // MainForm
            this.ClientSize=new System.Drawing.Size(995,570);
            this.Controls.AddRange(new System.Windows.Forms.Control[]{this.panelHeader,this.panelLeft,this.panelRight});
            this.Text="Hospital – Patients"; this.StartPosition=System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle=System.Windows.Forms.FormBorderStyle.FixedSingle; this.MaximizeBox=false;
            this.Load+=new System.EventHandler(this.PatientsForm_Load);

            this.panelHeader.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPatients)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader, panelLeft, panelRight;
        private System.Windows.Forms.Label lblTitle, lblPID, lblFName, lblLName, lblGender, lblDOB, lblRoom, lblSearch, lblCount;
        private System.Windows.Forms.TextBox txtPID, txtFName, txtLName, txtSearch;
        private System.Windows.Forms.ComboBox cmbGender, cmbRoom;
        private System.Windows.Forms.DateTimePicker dtpDOB;
        private System.Windows.Forms.Button btnAdd, btnUpdate, btnDelete, btnBack, btnSearch, btnRefresh;
        private System.Windows.Forms.DataGridView dgvPatients;
    }
}
