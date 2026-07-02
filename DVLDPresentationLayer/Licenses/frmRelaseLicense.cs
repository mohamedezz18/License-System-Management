using DVLDBussinessLayer;
using DVLDPresentationLayer.Licenses_And_Driver;
using System;
using System.Windows.Forms;

namespace DVLDPresentationLayer.Licenses
{
    public partial class frmRelaseLicense : Form
    {
        int _LicenseID = -1;
        clsDetainedLicenses DetainedLicenses;

        clsApplication NewApplication;


        public frmRelaseLicense()
        {
            InitializeComponent();
        }

        private void CreateNewApplication()
        {
            if (_LicenseID != -1 && DetainedLicenses != null)
            {
                NewApplication = new clsApplication();
                NewApplication.ApplicantPersonID = uclDriverLicenseInfoWithFilter.SelectedLicense.Driver.PersonID;
                NewApplication.ApplicationDate = DateTime.Now;
                NewApplication.ApplicationTypeID = (int)clsApplicationTypes.enApplicationTypes.ReleaseDetainedDrivingLicense;
                NewApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
                NewApplication.LastStatusDate = DateTime.Now;
                NewApplication.PaidFees = clsApplicationTypes.FindApplicationTypeByID((int)clsApplicationTypes.enApplicationTypes.ReleaseDetainedDrivingLicense).ApplicationTypeFees;
                NewApplication.CreatedByUserID = clsGlobalUser.CurrentUser.UserID;
            }
        }

        void _ReleaseLicense()
        {
            if (DetainedLicenses != null)
            {
                DetainedLicenses.IsReleased = true;
                DetainedLicenses.ReleaseApplicationID = NewApplication.ApplicationID;
                DetainedLicenses.ReleaseDate = DateTime.Now;
                DetainedLicenses.ReleasedByUserID = clsGlobalUser.CurrentUser.UserID;
            }
            else
            {
                MessageBox.Show("Failed to load Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        void _FillDetainInfo()
        {
            if (DetainedLicenses == null)
            {
                MessageBox.Show("Failed to load Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblDetainDate.Text = DetainedLicenses.DetainDate.ToString();
            lblLicenseID.Text = _LicenseID.ToString();
            lblCreatedUser.Text = DetainedLicenses.CreatedByUserID.ToString();
            lblFine.Text = DetainedLicenses.FineFees.ToString();
            lblAppFees.Text = clsApplicationTypes.FindApplicationTypeByID((int)clsApplicationTypes.enApplicationTypes.ReleaseDetainedDrivingLicense).ApplicationTypeFees.ToString();
            lblTotalFees.Text = (DetainedLicenses.FineFees + clsApplicationTypes.FindApplicationTypeByID((int)clsApplicationTypes.enApplicationTypes.ReleaseDetainedDrivingLicense).ApplicationTypeFees).ToString();
        }

        void _HandleLoadData()
        {
            llLicenseInfo.Enabled = true;
            btnRelase.Enabled = false;
            if (uclDriverLicenseInfoWithFilter.SelectedLicense.IsActive == false)
            {
                MessageBox.Show("Selected License is Not Active, choose Another license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            DetainedLicenses = clsDetainedLicenses
                .FindDetainedLicensesByLicenseID(_LicenseID);
            if (!clsDetainedLicenses.CheckIfLicenseDetained(_LicenseID))
            {
                MessageBox.Show("Selected License is Not Detained, choose Another license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            else
            {
                _FillDetainInfo();
                llLicenseInfo.Enabled = false;
                btnRelase.Enabled = true;
            }
        }

        private void uclDriverLicenseInfoWithFilter_GetLicenseID(int obj)
        {
            _LicenseID = obj;
            _HandleLoadData();
        }

        private void btnRelase_Click(object sender, EventArgs e)
        {
            CreateNewApplication();
            if (NewApplication.SaveApplication())
            {
                _ReleaseLicense();
                if (DetainedLicenses.SaveDetainedLicense())
                {
                    MessageBox.Show("License Released Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnRelase.Enabled = false;
                    NewApplication.Complete();
                    llLicenseInfo.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Failed to Release License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

        }

        private void llLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (uclDriverLicenseInfoWithFilter.SelectedLicense != null)
            {
                frmDriverAllLicense driverAllLicense = new frmDriverAllLicense(uclDriverLicenseInfoWithFilter.SelectedLicense.Driver.PersonID);
                driverAllLicense.ShowDialog();
            }
        }

        private void llLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmLicenseInfo licenseInfo = new frmLicenseInfo(_LicenseID);
            licenseInfo.ShowDialog();
        }
    }
}
