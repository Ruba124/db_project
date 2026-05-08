namespace HospitalApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle       = new System.Windows.Forms.Label();
            this.lblSubtitle    = new System.Windows.Forms.Label();
            this.btnPatients    = new System.Windows.Forms.Button();
            this.btnDoctors     = new System.Windows.Forms.Button();
            this.btnAppointments= new System.Windows.Forms.Button();
            this.btnBilling     = new System.Windows.Forms.Button();
            this.btnMedication  = new System.Windows.Forms.Button();
            this.btnExit        = new System.Windows.Forms.Button();
            this.panelTop       = new System.Windows.Forms.Panel();
            this.panelButtons   = new System.Windows.Forms.Panel();
            this.panelTop.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();

            // panelTop
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(30, 90, 150);
            this.panelTop.Controls.Add(this.lblTitle);
            this.panelTop.Controls.Add(this.lblSubtitle);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Size = new System.Drawing.Size(560, 100);

            // lblTitle
            this.lblTitle.AutoSize = false;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Text = "🏥  Hospital Management System";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;

            // lblSubtitle
            this.lblSubtitle.AutoSize = false;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.LightCyan;
            this.lblSubtitle.Text = "Phase 2 – Team 18";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.lblSubtitle.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblSubtitle.Height = 28;

            // panelButtons
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelButtons.Padding = new System.Windows.Forms.Padding(40, 30, 40, 10);
            this.panelButtons.Controls.Add(this.btnExit);
            this.panelButtons.Controls.Add(this.btnMedication);
            this.panelButtons.Controls.Add(this.btnBilling);
            this.panelButtons.Controls.Add(this.btnAppointments);
            this.panelButtons.Controls.Add(this.btnDoctors);
            this.panelButtons.Controls.Add(this.btnPatients);

            // Helper to style nav buttons
            System.Drawing.Color[] colors = {
                System.Drawing.Color.FromArgb(41,128,185),
                System.Drawing.Color.FromArgb(39,174,96),
                System.Drawing.Color.FromArgb(142,68,173),
                System.Drawing.Color.FromArgb(230,126,34),
                System.Drawing.Color.FromArgb(192,57,43),
                System.Drawing.Color.FromArgb(127,140,141)
            };
            string[] labels = {
                "👤  Patients",
                "🩺  Doctors",
                "📅  Appointments",
                "💳  Billing",
                "💊  Medication",
                "🚪  Exit"
            };
            System.Windows.Forms.Button[] btns = {
                this.btnPatients, this.btnDoctors, this.btnAppointments,
                this.btnBilling,  this.btnMedication, this.btnExit
            };

            int btnW = 460, btnH = 52, startY = 25, gap = 14;
            for (int i = 0; i < btns.Length; i++)
            {
                btns[i].Text      = labels[i];
                btns[i].BackColor = colors[i];
                btns[i].ForeColor = System.Drawing.Color.White;
                btns[i].FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btns[i].FlatAppearance.BorderSize = 0;
                btns[i].Font      = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
                btns[i].Size      = new System.Drawing.Size(btnW, btnH);
                btns[i].Location  = new System.Drawing.Point(40, startY + i * (btnH + gap));
                btns[i].Cursor    = System.Windows.Forms.Cursors.Hand;
            }

            // Wire events
            this.btnPatients.Click     += new System.EventHandler(this.btnPatients_Click);
            this.btnDoctors.Click      += new System.EventHandler(this.btnDoctors_Click);
            this.btnAppointments.Click += new System.EventHandler(this.btnAppointments_Click);
            this.btnBilling.Click      += new System.EventHandler(this.btnBilling_Click);
            this.btnMedication.Click   += new System.EventHandler(this.btnMedication_Click);
            this.btnExit.Click         += new System.EventHandler(this.btnExit_Click);

            // MainForm
            this.ClientSize = new System.Drawing.Size(560, 570);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hospital Management System";
            this.BackColor = System.Drawing.Color.WhiteSmoke;

            this.panelTop.ResumeLayout(false);
            this.panelButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label  lblTitle;
        private System.Windows.Forms.Label  lblSubtitle;
        private System.Windows.Forms.Button btnPatients;
        private System.Windows.Forms.Button btnDoctors;
        private System.Windows.Forms.Button btnAppointments;
        private System.Windows.Forms.Button btnBilling;
        private System.Windows.Forms.Button btnMedication;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Panel  panelTop;
        private System.Windows.Forms.Panel  panelButtons;
    }
}
