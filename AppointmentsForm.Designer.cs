namespace HospitalApp
{
    partial class AppointmentsForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader     = new System.Windows.Forms.Panel();
            this.lblTitle        = new System.Windows.Forms.Label();
            this.panelLeft       = new System.Windows.Forms.Panel();
            this.panelRight      = new System.Windows.Forms.Panel();
            this.lblAppID        = new System.Windows.Forms.Label();
            this.txtAppID        = new System.Windows.Forms.TextBox();
            this.lblPatient      = new System.Windows.Forms.Label();
            this.cmbPatient      = new System.Windows.Forms.ComboBox();
            this.lblDoctor       = new System.Windows.Forms.Label();
            this.cmbDoctor       = new System.Windows.Forms.ComboBox();
            this.lblDate         = new System.Windows.Forms.Label();
            this.dtpDate         = new System.Windows.Forms.DateTimePicker();
            this.lblTime         = new System.Windows.Forms.Label();
            this.dtpTime         = new System.Windows.Forms.DateTimePicker();
            this.lblNotes        = new System.Windows.Forms.Label();
            this.txtNotes        = new System.Windows.Forms.TextBox();
            this.btnAdd          = new System.Windows.Forms.Button();
            this.btnUpdate       = new System.Windows.Forms.Button();
            this.btnDelete       = new System.Windows.Forms.Button();
            this.btnBack         = new System.Windows.Forms.Button();
            this.btnRefresh      = new System.Windows.Forms.Button();
            this.dgvAppointments = new System.Windows.Forms.DataGridView();
            this.lblCount        = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelLeft.SuspendLayout();
            this.panelRight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).BeginInit();
            this.SuspendLayout();

            // Header
            this.panelHeader.BackColor=System.Drawing.Color.FromArgb(142,68,173);
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock=System.Windows.Forms.DockStyle.Top; this.panelHeader.Height=55;
            this.lblTitle.Dock=System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font=new System.Drawing.Font("Segoe UI",16F,System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor=System.Drawing.Color.White;
            this.lblTitle.Text="📅  Appointment Management";
            this.lblTitle.TextAlign=System.Drawing.ContentAlignment.MiddleCenter;

            // Left panel
            this.panelLeft.Location=new System.Drawing.Point(10,65); this.panelLeft.Size=new System.Drawing.Size(300,500);
            this.panelLeft.Controls.AddRange(new System.Windows.Forms.Control[]{
                lblAppID,txtAppID,lblPatient,cmbPatient,lblDoctor,cmbDoctor,
                lblDate,dtpDate,lblTime,dtpTime,lblNotes,txtNotes,
                btnAdd,btnUpdate,btnDelete,btnBack});

            int lx=5,tx=110,lw=100,tw=180,rowH=40,y=8;
            System.Windows.Forms.Label[] lblArr={lblAppID,lblPatient,lblDoctor,lblDate,lblTime,lblNotes};
            string[] ltxts={"Appt ID:","Patient:","Doctor:","Date:","Time:","Notes:"};
            System.Windows.Forms.Control[] fArr={txtAppID,cmbPatient,cmbDoctor,dtpDate,dtpTime,txtNotes};
            for(int i=0;i<lblArr.Length;i++){
                lblArr[i].Text=ltxts[i]; lblArr[i].Location=new System.Drawing.Point(lx,y+3); lblArr[i].Size=new System.Drawing.Size(lw,20);
                fArr[i].Location=new System.Drawing.Point(tx,y); fArr[i].Size=new System.Drawing.Size(tw,24); y+=rowH;
            }
            this.txtAppID.ReadOnly=true; this.txtAppID.BackColor=System.Drawing.Color.LightGray;
            this.cmbPatient.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDoctor.DropDownStyle=System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.dtpDate.Format=System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTime.Format=System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTime.ShowUpDown=true;
            this.txtNotes.Multiline=true; this.txtNotes.Size=new System.Drawing.Size(tw,60);
            y+=30;
            System.Drawing.Color[] bc={System.Drawing.Color.FromArgb(142,68,173),System.Drawing.Color.FromArgb(230,126,34),System.Drawing.Color.FromArgb(192,57,43),System.Drawing.Color.FromArgb(127,140,141)};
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
            this.panelRight.Location=new System.Drawing.Point(320,65); this.panelRight.Size=new System.Drawing.Size(660,490);
            this.panelRight.Controls.AddRange(new System.Windows.Forms.Control[]{btnRefresh,dgvAppointments,lblCount});
            this.btnRefresh.Text="🔄 Refresh All"; this.btnRefresh.Location=new System.Drawing.Point(5,5); this.btnRefresh.Size=new System.Drawing.Size(130,30);
            this.btnRefresh.BackColor=System.Drawing.Color.FromArgb(127,140,141); this.btnRefresh.ForeColor=System.Drawing.Color.White;
            this.btnRefresh.FlatStyle=System.Windows.Forms.FlatStyle.Flat; this.btnRefresh.FlatAppearance.BorderSize=0;
            this.btnRefresh.Click+=new System.EventHandler(this.btnRefresh_Click);
            this.dgvAppointments.Location=new System.Drawing.Point(5,42); this.dgvAppointments.Size=new System.Drawing.Size(648,420);
            this.dgvAppointments.ReadOnly=true; this.dgvAppointments.SelectionMode=System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAppointments.MultiSelect=false; this.dgvAppointments.AllowUserToAddRows=false;
            this.dgvAppointments.AutoSizeColumnsMode=System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvAppointments.BackgroundColor=System.Drawing.Color.White;
            this.dgvAppointments.ColumnHeadersDefaultCellStyle.BackColor=System.Drawing.Color.FromArgb(142,68,173);
            this.dgvAppointments.ColumnHeadersDefaultCellStyle.ForeColor=System.Drawing.Color.White;
            this.dgvAppointments.ColumnHeadersDefaultCellStyle.Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Bold);
            this.dgvAppointments.EnableHeadersVisualStyles=false;
            this.dgvAppointments.SelectionChanged+=new System.EventHandler(this.dgvAppointments_SelectionChanged);
            this.lblCount.Location=new System.Drawing.Point(5,467); this.lblCount.Size=new System.Drawing.Size(300,20);
            this.lblCount.Font=new System.Drawing.Font("Segoe UI",9F,System.Drawing.FontStyle.Italic);
            this.lblCount.ForeColor=System.Drawing.Color.Gray;

            this.ClientSize=new System.Drawing.Size(995,570);
            this.Controls.AddRange(new System.Windows.Forms.Control[]{panelHeader,panelLeft,panelRight});
            this.Text="Hospital – Appointments"; this.StartPosition=System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle=System.Windows.Forms.FormBorderStyle.FixedSingle; this.MaximizeBox=false;
            this.Load+=new System.EventHandler(this.AppointmentsForm_Load);

            this.panelHeader.ResumeLayout(false);
            this.panelLeft.ResumeLayout(false);
            this.panelRight.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAppointments)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelHeader,panelLeft,panelRight;
        private System.Windows.Forms.Label lblTitle,lblAppID,lblPatient,lblDoctor,lblDate,lblTime,lblNotes,lblCount;
        private System.Windows.Forms.TextBox txtAppID,txtNotes;
        private System.Windows.Forms.ComboBox cmbPatient,cmbDoctor;
        private System.Windows.Forms.DateTimePicker dtpDate,dtpTime;
        private System.Windows.Forms.Button btnAdd,btnUpdate,btnDelete,btnBack,btnRefresh;
        private System.Windows.Forms.DataGridView dgvAppointments;
    }
}
