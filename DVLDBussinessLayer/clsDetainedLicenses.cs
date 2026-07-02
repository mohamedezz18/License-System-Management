using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLDBussinessLayer
{
    public class clsDetainedLicenses
    {
        private enum enModeDetainedLicenses { AddNew = 0, Update = 1 };
        private enModeDetainedLicenses ModeDetainedLicenses = enModeDetainedLicenses.AddNew;

        public int DetainID {  get; set; }
        public int LicenseID {  get; set; }
        public clsLicense License;
        public int ReleaseApplicationID {  get; set; }
        public clsApplication ReleaseApplication;
        public float FineFees {  get; set; }
        public DateTime DetainDate {  get; set; }
        public DateTime ReleaseDate {  get; set; }
        public bool IsReleased {  get; set; }
        public  int ReleasedByUserID {  get; set; }
        public int CreatedByUserID { get; set; }

        private clsDetainedLicenses(int detainID, int licenseID, int releaseApplicationID, float fineFees,
                           DateTime detainDate, DateTime releaseDate, bool isReleased, int releasedByUserID, int createdByUserID)
        {
            DetainID = detainID;
            LicenseID = licenseID;
            ReleaseApplicationID = releaseApplicationID;
            FineFees = fineFees;
            DetainDate = detainDate;
            ReleaseDate = releaseDate;
            IsReleased = isReleased;
            ReleasedByUserID = releasedByUserID;
            ModeDetainedLicenses = enModeDetainedLicenses.Update;
            ReleaseApplication = clsApplication.GetApplicationByID(releaseApplicationID);
            License = clsLicense.FindLicenseByID(licenseID);
            CreatedByUserID = createdByUserID;
        }

        public clsDetainedLicenses()
        {
            DetainID = -1;
            LicenseID = -1;
            ReleaseApplicationID = -1;
            FineFees = 0.0f;
            DetainDate = DateTime.Now;
            ReleaseDate = DateTime.Now;
            IsReleased = false;
            ReleasedByUserID = -1;
            CreatedByUserID = -1;
            ModeDetainedLicenses = enModeDetainedLicenses.AddNew;
        }

        static public clsDetainedLicenses FindDetainedLicensesByLicenseID(int LicenseID)
        {
            int tmp_DetainID = -1, tmp_ReleaseApplicationID = -1,
                tmp_ReleasedByUserID = -1, tmp_CreatedByUserID = -1;
            float tmp_FineFees = 0;
            DateTime tmp_DetainDate = DateTime.Now, tmp_ReleaseDate = DateTime.Now;
            bool tmp_IsReleased = false;

            if(DetainedLicenseData.GetDetainedLicenseByID(LicenseID,ref tmp_DetainID, 
               ref tmp_ReleaseApplicationID, ref tmp_FineFees,ref tmp_DetainDate, ref
                tmp_ReleaseDate, ref tmp_IsReleased, ref tmp_ReleasedByUserID,ref tmp_CreatedByUserID))
            {
                return new clsDetainedLicenses(tmp_DetainID, LicenseID, tmp_ReleaseApplicationID,
                    tmp_FineFees, tmp_DetainDate, tmp_ReleaseDate, tmp_IsReleased, tmp_ReleasedByUserID, tmp_CreatedByUserID);
            }
            else
            {
                return null;
            }

        }

        private bool _AddNew()
        {
            this.DetainID = DetainedLicenseData.AddDetainedLicense(this.LicenseID, this.ReleaseApplicationID, this.FineFees,
                this.DetainDate, this.ReleaseDate, this.IsReleased, this.ReleasedByUserID,this.CreatedByUserID);

            return (this.DetainID != -1);
        }

        private bool _Update()
        {
            return DetainedLicenseData.UpdateDetainedLicense(this.DetainID, this.LicenseID, this.ReleaseApplicationID, this.FineFees,
                this.DetainDate, this.ReleaseDate, this.IsReleased, this.ReleasedByUserID, this.CreatedByUserID);
        }

        public bool SaveDetainedLicense()
        {
            switch (ModeDetainedLicenses)
            {
                case enModeDetainedLicenses.AddNew:
                    {
                        if (_AddNew())
                        {
                            ModeDetainedLicenses = enModeDetainedLicenses.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enModeDetainedLicenses.Update:
                    {
                        return _Update();
                    }
                default:
                    return false;
            }
        }

        static public bool CheckIfLicenseDetained(int LicenseID)
        {
            return DetainedLicenseData.IfLicenseDetained(LicenseID);
        }

    }
}
