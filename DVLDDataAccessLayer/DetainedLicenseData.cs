using System;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace DVLDDataAccessLayer
{
    public class DetainedLicenseData
    {
        static public bool GetDetainedLicenseByID(int licenseID, ref int detainID, ref int releaseApplicationID, ref float fineFees,
            ref DateTime detainDate, ref DateTime releaseDate, ref bool isReleased, ref int releasedByUserID, ref int createdByUserID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "select * from DetainedLicenses where LicenseID = @licenseID;";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@licenseID", licenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    IsFound = true;
                    detainID = (int)reader["DetainID"];
                    createdByUserID = (int)reader["CreatedByUserID"];
                    fineFees = Convert.ToSingle(reader["FineFees"]);
                    detainDate = (DateTime)reader["DetainDate"];
                    if (reader["ReleaseDate"] != DBNull.Value)
                    {
                        releaseDate = (DateTime)reader["ReleaseDate"];
                    }
                    else
                    {
                        releaseDate = DateTime.MinValue;
                    }
                    isReleased = (bool)reader["IsReleased"];
                    if (reader["ReleasedByUserID"] != DBNull.Value)
                    {
                        releasedByUserID = (int)reader["ReleasedByUserID"];
                    }
                    else
                    {
                        releasedByUserID = -1;
                    }
                    if (reader["ReleaseApplicationID"] != DBNull.Value)
                    {
                        releaseApplicationID = (int)reader["ReleaseApplicationID"];
                    }
                    else
                    {
                        releaseApplicationID = -1;
                    }

                }
                reader.Close();
            }
            catch
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }


        static public int AddDetainedLicense(int licenseID, int releaseApplicationID, float fineFees,
                                     DateTime detainDate, DateTime releaseDate, bool isReleased, int releasedByUserID, int createdByUserID)
        {
            int DetainID = -1;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"INSERT INTO [dbo].[DetainedLicenses]
                       ([LicenseID]
                       ,[ReleaseApplicationID]
                       ,[FineFees]
                       ,[DetainDate]
                       ,[ReleaseDate]
                       ,[IsReleased]
                       ,[ReleasedByUserID]
                       ,[CreatedByUserID])
                       VALUES
                       (@licenseID, @releaseApplicationID, @fineFees, @detainDate, @releaseDate, @isReleased, @releasedByUserID, @createdByUserID);
                       SELECT SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@licenseID", licenseID);
            command.Parameters.AddWithValue("@fineFees", fineFees);
            command.Parameters.AddWithValue("@detainDate", detainDate);
            command.Parameters.AddWithValue("@isReleased", isReleased);
            command.Parameters.AddWithValue("@createdByUserID", createdByUserID);

            if (releaseApplicationID == -1)
            {
                command.Parameters.AddWithValue("@releaseApplicationID", DBNull.Value);

            }
            else
            {
                command.Parameters.AddWithValue("@releaseApplicationID", releaseApplicationID);

            }

            if (releaseDate == default)
            {
                command.Parameters.AddWithValue("@releaseDate", DBNull.Value);

            }
            else
            {
                command.Parameters.AddWithValue("@releaseDate", releaseDate);
            }

            if (releasedByUserID == -1)
            {
                command.Parameters.AddWithValue("@releasedByUserID", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@releasedByUserID", releasedByUserID);
            }

            try
            {
                connection.Open();
                object result = command.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedID))
                {
                    DetainID = insertedID;
                }
            }
            catch
            {
                
                // Handle exceptions as needed
            }
            finally
            {
                connection.Close();
            }
            return DetainID;
        }

        static public bool UpdateDetainedLicense(int detainID, int licenseID, int releaseApplicationID, float fineFees,
                                         DateTime detainDate, DateTime releaseDate, bool isReleased, int releasedByUserID, int createdByUserID)
        {
            int RowAffected = 0;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = @"UPDATE [dbo].[DetainedLicenses]
              SET [LicenseID] = @licenseID
               ,[ReleaseApplicationID] = @releaseApplicationID
               ,[FineFees] = @fineFees
               ,[DetainDate] = @detainDate
               ,[ReleaseDate] = @releaseDate
               ,[IsReleased] = @isReleased
               ,[ReleasedByUserID] = @releasedByUserID
                ,[CreatedByUserID] = @createdByUserID
          WHERE DetainID = @detainID;";

            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@detainID", detainID);
            command.Parameters.AddWithValue("@licenseID", licenseID);
            command.Parameters.AddWithValue("@fineFees", fineFees);
            command.Parameters.AddWithValue("@detainDate", detainDate);
            command.Parameters.AddWithValue("@isReleased", isReleased);
            command.Parameters.AddWithValue("@createdByUserID", createdByUserID);

            if (releaseApplicationID == -1)
            {
                command.Parameters.AddWithValue("@releaseApplicationID", DBNull.Value);

            }
            else
            {
                command.Parameters.AddWithValue("@releaseApplicationID", releaseApplicationID);

            }

            if (releaseDate == default)
            {
                command.Parameters.AddWithValue("@releaseDate", DBNull.Value);

            }
            else
            {
                command.Parameters.AddWithValue("@releaseDate", releaseDate);
            }

            if (releasedByUserID == -1)
            {
                command.Parameters.AddWithValue("@releasedByUserID", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@releasedByUserID", releasedByUserID);
            }
            try
            {
                connection.Open();
                RowAffected = command.ExecuteNonQuery();
            }
            catch
            {
                return false;
            }
            finally
            {
                connection.Close();
            }
            return (RowAffected > 0);
        }

        static public bool IfLicenseDetained(int LicenseID)
        {
            bool IsFound = false;
            SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString);
            string Query = "select Found = 1 from DetainedLicenses where LicenseID = @LicenseID and IsReleased = 0;";
            SqlCommand command = new SqlCommand(Query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                IsFound = reader.HasRows;
                reader.Close();
            }
            catch
            {
                IsFound = false;
            }
            finally
            {
                connection.Close();
            }
            return IsFound;
        }

    }
}
