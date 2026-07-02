using DVLDBussinessLayer;
using DVLDPresentationLayer.Licenses_And_Driver;
using System;
using System.Windows.Forms;

namespace DVLDPresentationLayer.Licenses
{
    public partial class frmDetainLicense : Form
    {
        private int _LicenseID = -1;
        clsDetainedLicenses DetainedLicenses;
        public frmDetainLicense()
        {
            InitializeComponent();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // لمنع إدخال الحرف
            }
        }

        bool _CreateDetainLicense()
        {
            if(txbFess.Text.Trim() == "")
            {
                MessageBox.Show("Please Enter Fine Fees", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            DetainedLicenses = new clsDetainedLicenses();
            DetainedLicenses.LicenseID = _LicenseID;
            DetainedLicenses.DetainDate = DateTime.Now;
            DetainedLicenses.FineFees = Convert.ToSingle(txbFess.Text.Trim());
            DetainedLicenses.CreatedByUserID = clsGlobalUser.CurrentUser.UserID;
            DetainedLicenses.IsReleased = false;
            DetainedLicenses.ReleaseApplicationID = -1;
            DetainedLicenses.ReleaseDate = default;
            DetainedLicenses.ReleasedByUserID = -1;
            return true;
        }

        void _FillDetainInfo()
        {
            lblDetainDate.Text = DateTime.Now.ToString();
            lblLicenseID.Text = _LicenseID.ToString();
            lblCreatedUser.Text = clsGlobalUser.CurrentUser.UserName.ToString();
        }

        void _HandleLoadData()
        {
            llLicenseInfo.Enabled = true;
            btnDetain.Enabled = false;
            if (uclDriverLicenseInfoWithFilter.SelectedLicense.IsActive == false)
            {
                MessageBox.Show("Selected License is Not Active, choose Another license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;

            }
            if (clsDetainedLicenses.CheckIfLicenseDetained(_LicenseID))
            {
                MessageBox.Show("Selected License is Already Detained, choose Another license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);    
                return;
            }
            else
            {
                _FillDetainInfo(); 
                llLicenseInfo.Enabled = false;
                btnDetain.Enabled = true;
            }
        }

        private void llLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo licenseInfo = new frmLicenseInfo(_LicenseID);
            licenseInfo.ShowDialog();
        }

        private void llLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (uclDriverLicenseInfoWithFilter.SelectedLicense != null)
            {
                frmDriverAllLicense driverAllLicense = new frmDriverAllLicense(uclDriverLicenseInfoWithFilter.SelectedLicense.Driver.PersonID);
                driverAllLicense.ShowDialog();
            }
        }

        private void uclDriverLicenseInfoWithFilter_GetLicenseID(int obj)
        {
            _LicenseID = obj;
            _HandleLoadData();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            if(!_CreateDetainLicense())
            {
                return;
            }
            if(DetainedLicenses.SaveDetainedLicense())
            {
                MessageBox.Show("License Detained Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                llLicenseInfo.Enabled = true;
                btnDetain.Enabled = false;
                lblDetainID.Text = DetainedLicenses.DetainID.ToString();
                txbFess.Enabled = false;
            }
            else
            {
                MessageBox.Show("Failed to Detain License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

       
    }
}
