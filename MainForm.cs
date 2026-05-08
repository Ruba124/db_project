using System;
using System.Drawing;
using System.Windows.Forms;

namespace HospitalApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            PatientsForm frm = new PatientsForm();
            frm.ShowDialog();
        }

        private void btnDoctors_Click(object sender, EventArgs e)
        {
            DoctorsForm frm = new DoctorsForm();
            frm.ShowDialog();
        }

        private void btnAppointments_Click(object sender, EventArgs e)
        {
            AppointmentsForm frm = new AppointmentsForm();
            frm.ShowDialog();
        }

        private void btnBilling_Click(object sender, EventArgs e)
        {
            BillingForm frm = new BillingForm();
            frm.ShowDialog();
        }

        private void btnMedication_Click(object sender, EventArgs e)
        {
            MedicationForm frm = new MedicationForm();
            frm.ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
