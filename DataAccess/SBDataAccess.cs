using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlterationRecords.DataAccess
{
    public static class SBDataAccess
    {
        public static DataTable GetTailors(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelTailorList", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetUserDetails(string connectionString, string username)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@UserName", username)
                };
                return DBBase.ExecuteSP(connectionString, "SelUserDetailsByUserName", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetSchools(string connectionString)
        {
            DataTable dataTable = new DataTable();
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelSchoolList", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetMeasurementReportData(string connectionString, int dressId)
        {
            SqlParameter[] sparams = new SqlParameter[2]
            {
            new SqlParameter("@SchoolID", Convert.DBNull),
            new SqlParameter("@DressID", (dressId > 0) ? ((object)dressId) : Convert.DBNull)
            };
            return DBBase.ExecuteSP(connectionString, "SelGroupedMeasurementDataByBySchoolandDressID", sparams);
        }

        public static DataTable GetMeasurementReportDataPFC(string connectionString, int dressId)
        {
            SqlParameter[] sparams = new SqlParameter[2]
            {
            new SqlParameter("@SchoolID", Convert.DBNull),
            new SqlParameter("@DressID", (dressId > 0) ? ((object)dressId) : Convert.DBNull)
            };
            return DBBase.ExecuteSP(connectionString, "SelPFCMeasurementDataByBySchoolandDressID", sparams);
        }

        public static DataTable GetMeasurements(string connectionString, int Dress, int schoolID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@SchoolID", schoolID)
                };
                return DBBase.ExecuteSP(connectionString, "SelMeasurementsBySchoolID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetAbbrivations(string connectionString, int SchoolID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@SchoolID", SchoolID)
                };
                return DBBase.ExecuteSP(connectionString, "SelAttributeListBySchoolID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetRecruit(string connectionString, string SSN, int schoolID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[2]
                {
                new SqlParameter("@SSN", SSN),
                new SqlParameter("@SchoolID", schoolID)
                };
                return DBBase.ExecuteSP(connectionString, "SelRecruitDetailsBySSN", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetRecruitByID(string connectionString, int ID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@RecruitID", ID)
                };
                return DBBase.ExecuteSP(connectionString, "SelRecruitDetailsByRecruitID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetFilesByStatusID(string connectionString, int ID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@FileStatusID", ID)
                };
                return DBBase.ExecuteSP(connectionString, "SelFileListByFileStatusID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetLengthList(string connectionString, int dressID, int schoolID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[2]
                {
                new SqlParameter("@DressID", dressID),
                new SqlParameter("@SchoolID", schoolID)
                };
                return DBBase.ExecuteSP(connectionString, "SelLengthListByDressAndSchoolID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
            }
            return null;
        }

        public static DataTable GetSizeList(string connectionString, int dressID, int schoolID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[2]
                {
                new SqlParameter("@DressID", dressID),
                new SqlParameter("@SchoolID", schoolID)
                };
                return DBBase.ExecuteSP(connectionString, "SelSizeListByDressAndSchoolID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
            }
            return null;
        }

        public static int UpdateSFileStatus(string connectionString, DataSet ds)
        {
            int result = 0;
            try
            {
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    string commandText = string.Format("UPDATE SFile set FileStatusID = 3 Where FileID = {0}", row["FileID"]);
                    result = DBBase.ExecuteNonQuery(connectionString, commandText);
                }
                return result;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int InsertRecruitByAdmin(string connectionString, int SchoolID, string RecruitName, string SSN, string PlatoonNumber, int Component)
        {
            int num = 0;
            try
            {
                SqlParameter[] sparams = new SqlParameter[3]
                {
                new SqlParameter("@RecruitName", RecruitName),
                new SqlParameter("@SSN", SSN),
                new SqlParameter("@PlatoonNumber", PlatoonNumber)
                };
                DataTable dataTable = DBBase.ExecuteSP(connectionString, "SelRecruitDetailsBySearch", sparams);
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    return 0;
                }
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("INSERT INTO SRecruit(SchoolID, RecruitName, SSN, PlatoonNumber, UploadDate, ");
                stringBuilder.Append("Component, Gender, Verified, SessionApproved,sonabendapproved) ");
                stringBuilder.Append("Values (" + SchoolID + " ,'" + RecruitName + "','" + SSN + "','" + PlatoonNumber + "' ,'");
                stringBuilder.Append(DateTime.Now.ToString() + "', " + Component + ",'M'," + 0 + "," + 0 + "," + 0 + ")");
                return DBBase.ExecuteNonQuery(connectionString, stringBuilder.ToString());
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static string GetPfcName(string ConnectionString, string RecruitID)
        {
            try
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("SELECT dbo.[GetReversedName](RecruitName) FROM SRecruit WHERE RecruitID = " + RecruitID);
                return DBBase.ExecuteScalar(ConnectionString, stringBuilder.ToString()).ToString();
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataSet GetTotalCountbyID(string ConnectionString, int schoolID)
        {
            DataSet dataSet = new DataSet();
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@SchoolID", schoolID)
                };
                return DBBase.ExecuteSP_DS(ConnectionString, "SelMeasurementDataByFilter", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetPFCCounts(string ConnectionString, int schoolId)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@SchoolID", schoolId)
                };
                return DBBase.ExecuteSP(ConnectionString, "SelPFCRecruitsBySchoolID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetMeasurementValues(string connectionString, int platoon)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelMeasuredRecruitsForApproval", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateRecruit(string connectionString, int recruitID, int roleID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[2]
                {
                new SqlParameter("@RecruitID", recruitID),
                new SqlParameter("@RoleID", roleID)
                };
                return DBBase.ExecuteSP_DML(connectionString, "UpdateVerifiedStatusByRecruitID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateRecruitSession(string connectionString, int SessionApproved, DataTable dtRecruitsInSession)
        {
            try
            {
                int num = 0;
                foreach (DataRow row in dtRecruitsInSession.Rows)
                {
                    SqlParameter[] sparams = new SqlParameter[2]
                    {
                    new SqlParameter("@SonabendApproved", SessionApproved),
                    new SqlParameter("@RecruitID", Convert.ToInt32(row["RecruitID"]))
                    };
                    num += DBBase.ExecuteSP_DML(connectionString, "UpdateSonabendApprovedStatusByRecruitID", sparams);
                }
                return num;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable SelUser(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelUsersList", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int InsertUpdateUser(string ConnectionString, DataRow dr, bool isUpdate)
        {
            try
            {
                bool flag = dr["IsActive"].ToString() == "True";
                bool flag2 = dr["IsSuperUser"].ToString() == "True";
                long num = 0L;
                if (isUpdate)
                {
                    num = Convert.ToInt64(dr["UserID"]);
                }
                SqlParameter[] sparams = new SqlParameter[9]
                {
                new SqlParameter("@UserID", num),
                new SqlParameter("@UserName", dr["UserName"].ToString()),
                new SqlParameter("@Password", dr["Password"].ToString()),
                new SqlParameter("@RoleID", Convert.ToInt32(dr["RoleID"])),
                new SqlParameter("@Name", dr["Name"].ToString()),
                new SqlParameter("@IsActive", flag),
                new SqlParameter("@IsSuperUser", flag2),
                new SqlParameter("@EmailAddress", dr["EmailAddress"].ToString()),
                new SqlParameter("@PhoneNumber", dr["PhoneNumber"].ToString())
                };
                return DBBase.ExecuteSP_DML(ConnectionString, "InsUpdSUser", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetFileIDBySession(string connectionString, int platoon)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelApprovedFileList", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateFileStatusID(string connectionString, int FileID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@ServerFileID", FileID)
                };
                return DBBase.ExecuteSP_DML(connectionString, "UpdateFileStatusByID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static Dictionary<string, int> GetSUM(string connectionString, Dictionary<string, int> dic, int schoolID)
        {
            int value = 0;
            Dictionary<string, int> dictionary = new Dictionary<string, int>();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    if (schoolID == 0)
                    {
                        foreach (KeyValuePair<string, int> item in dic)
                        {
                            if (item.Key.ToLower().IndexOf("lastmodifieddate") > -1 || item.Key.ToLower().IndexOf("verified") > -1 || item.Key.ToLower().IndexOf("verifiedbyroleid") > -1 || item.Key.ToLower().IndexOf("sessionapproved") > -1 || item.Key.ToLower().IndexOf("sonabendapproved") > -1)
                            {
                                continue;
                            }
                            try
                            {
                                using (SqlCommand sqlCommand = new SqlCommand("SELECT SUM(RD.Value) FROM SRecruit SR INNER JOIN RecruitDressMeasurementMap RD ON SR.RecruitID = RD.RecruitID INNER JOIN SMeasurementAttribute SM ON RD.MeasurementAttributeID = SM.MeasurementAttributeID WHERE SM.ButtonName = '" + item.Key + "' AND SR.IsMeasured = 1 AND SessionApproved= 0 AND SR.IsSyncedUp = 0 AND RD.IsSyncedUp =0 ", sqlConnection))
                                {
                                    value = Convert.ToInt32(sqlCommand.ExecuteScalar());
                                }
                            }
                            catch
                            {
                                value = 0;
                            }
                            if (!dictionary.Keys.Contains(item.Key))
                            {
                                dictionary.Add(item.Key, value);
                            }
                        }
                    }
                    else
                    {
                        StringBuilder stringBuilder = new StringBuilder();
                        stringBuilder.Append("SELECT SUM(RD.Value) as Value,SM.ButtonName FROM SRecruit SR ");
                        stringBuilder.Append("INNER JOIN RecruitDressMeasurementMap RD ON SR.RecruitID = RD.RecruitID ");
                        stringBuilder.Append("INNER JOIN SMeasurementAttribute SM ON RD.MeasurementAttributeID = SM.MeasurementAttributeID ");
                        stringBuilder.Append("WHERE SM.ISDELETED=0 AND SR.IsMeasured = 1 AND SR.IsSyncedUp = 0 AND SR.SessionApproved = 0 AND ");
                        stringBuilder.Append("RD.IsSyncedUp =0 AND SR.SchoolID < 3  Group BY SM.ButtonName");
                        SqlCommand sqlCommand2 = new SqlCommand(stringBuilder.ToString(), sqlConnection);
                        SqlDataReader sqlDataReader = sqlCommand2.ExecuteReader();
                        while (sqlDataReader.Read())
                        {
                            dictionary.Add(sqlDataReader["ButtonName"].ToString(), Convert.ToInt32(sqlDataReader["Value"]));
                        }
                    }
                    sqlConnection.Close();
                    return dictionary;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetMeasurementReportValue(string connectionString, int platoon)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelMeasurementReportData", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetMeasurementReportValues(string connectionString, int platoon)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelMeasurementForSyncup", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetDMCounts(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelDMCounts", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetDMDetail(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelDMDetails", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetChevlonData(string connectionString, int schoolID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@SchoolID", schoolID)
                };
                return DBBase.ExecuteSP(connectionString, "SelChevronsDataBySchoolID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetDMButtonData(string connectionString, int schoolID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@SchoolID", schoolID)
                };
                return DBBase.ExecuteSP(connectionString, "SelDMDataBySchoolID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateRecruitVerified(string connectionString, DataTable dtRecruitsInSession)
        {
            int num = 0;
            try
            {
                foreach (DataRow row in dtRecruitsInSession.Rows)
                {
                    SqlParameter[] sparams = new SqlParameter[1]
                    {
                    new SqlParameter("@RecruitID", Convert.ToInt64(row["RecruitID"]))
                    };
                    num += DBBase.ExecuteSP_DML(connectionString, "UpdRecruitUpdatedByID", sparams);
                }
                return num;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateSupSession(string connectionString, int SessionApproved, DataTable dtRecruitsInSession, int TailorID)
        {
            int num = 0;
            try
            {
                foreach (DataRow row in dtRecruitsInSession.Rows)
                {
                    SqlParameter[] sparams = new SqlParameter[3]
                    {
                    new SqlParameter("@SessionApproved", SessionApproved),
                    new SqlParameter("@TailorUserID", TailorID),
                    new SqlParameter("@RecruitID", Convert.ToInt32(row["RecruitID"]))
                    };
                    num += DBBase.ExecuteSP_DML(connectionString, "UpdRecruitSessionApprovalByID", sparams);
                }
                return num;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateSonabendApp(string connectionString, int SonabendApproved, int schoolID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[2]
                {
                new SqlParameter("@SonabendApproved", SonabendApproved),
                new SqlParameter("@Verified", SonabendApproved)
                };
                return DBBase.ExecuteSP_DML(connectionString, "UpdSonabendApprovedStatus", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int GetFileIDByRecruit(string connectionString, int recruitID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@RecruitID", recruitID)
                };
                DataTable dataTable = DBBase.ExecuteSP(connectionString, "SelFileIDByRecruit", sparams);
                return Convert.ToInt32(dataTable.Rows[0]["SchoolID"]);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int updateSFile(string connectionString, DataRow dr)
        {
            int num = 0;
            try
            {
                string commandText = "SELECT FileID FROM SFile WHERE ServerFileID =" + dr["FileID"];
                DataTable dataTable = DBBase.ExecuteDTDataAdapter(connectionString, commandText);
                StringBuilder stringBuilder = new StringBuilder();
                if (dataTable.Rows.Count > 0)
                {
                    stringBuilder.Append(string.Concat("UPDATE SFile set FileStatusID=", dr["FileStatusID"], ",FileName='", dr["FileName"].ToString().Replace("'", "''"), "', "));
                    stringBuilder.Append(string.Concat("FileLocation='", dr["FileLocation"], "', Description='", dr["Description"].ToString().Replace("'", "''"), "', "));
                    stringBuilder.Append(string.Concat("SchoolID=", dr["SchoolID"], ", DateUploaded='", dr["DateUploaded"], "',  RecordCount=", dr["RecordCount"], " "));
                    stringBuilder.Append("WHERE ServerFileID=" + dr["FileID"]);
                    return DBBase.ExecuteNonQuery(connectionString, stringBuilder.ToString());
                }
                stringBuilder.Append("INSERT INTO SFile(FileStatusID,FileName, FileLocation, Description, SchoolID, DateUploaded, ");
                stringBuilder.Append("RecordCount, UploadedByUserID,ServerFileID,SyncToTabletUserID) ");
                stringBuilder.Append(string.Concat("Values (", dr["FileStatusID"], " ,'", dr["FileName"].ToString().Replace("'", "''"), "', "));
                stringBuilder.Append(string.Concat("'", dr["FileLocation"], "','", dr["Description"].ToString().Replace("'", "''"), "' , "));
                stringBuilder.Append(string.Concat(dr["SchoolID"], " , '", dr["DateUploaded"], "' , ", dr["RecordCount"], " , "));
                stringBuilder.Append(string.Concat(dr["UploadedByUserID"], ",", dr["FileID"], ",", 1, ")"));
                return DBBase.ExecuteNonQuery(connectionString, stringBuilder.ToString());
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateRecruitMeasured(string connectionString, int isMeasured, int recruitID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[2]
                {
                new SqlParameter("@RecruitID", recruitID),
                new SqlParameter("@IsMeasured", isMeasured)
                };
                return DBBase.ExecuteSP_DML(connectionString, "UpdIsMeasuredByRecruitID", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetRecruitByIsMeasured(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelMeasuredRecruits", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetRecruitByMeasured(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelRecruitByMeasured", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetRecruitByIsVerified(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelRecruitByIsVerifiedStatus", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetRecruitByIsVerifiedDM(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelRecruitByIsVerifiedDMStatus", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetRecruitByIsVerifiedPFC(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelRecruitByIsVerifiedPFC", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static Dictionary<int, string> GetDMMeasurements(string connectionString, int recruitID, int schoolID)
        {
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            try
            {
                SqlParameter[] sparams = new SqlParameter[2]
                {
                new SqlParameter("@RecruitID", recruitID),
                new SqlParameter("@SchooliD", schoolID)
                };
                DataTable dataTable = DBBase.ExecuteSP(connectionString, "SelDMMeasurementsByRecruitID", sparams);
                foreach (DataRow row in dataTable.Rows)
                {
                    dictionary.Add(Convert.ToInt32(row["DressID"]), CheckandReturnData(row["SizeID"]) + "," + CheckandReturnData(row["LengthID"]) + "," + CheckandReturnData(row["Count"]));
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
            }
            return dictionary;
        }

        public static Dictionary<int, string> GetPFCMeasurements(string connectionString, int recruitID, int schoolID)
        {
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            try
            {
                SqlParameter[] sparams = new SqlParameter[2]
                {
                new SqlParameter("@RecruitID", recruitID),
                new SqlParameter("@SchooliD", schoolID)
                };
                DataTable dataTable = DBBase.ExecuteSP(connectionString, "SelPFCMeasurements", sparams);
                foreach (DataRow row in dataTable.Rows)
                {
                    dictionary.Add(Convert.ToInt32(row["DressID"]), CheckandReturnData(row["Count"]));
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
            }
            return dictionary;
        }

        private static string CheckandReturnData(object data)
        {
            try
            {
                return data.ToString();
            }
            catch
            {
            }
            return "";
        }

        public static Dictionary<int, int> GetRecruitDetails1(string connectionString, int recruitID)
        {
            Dictionary<int, int> dictionary = new Dictionary<int, int>();
            DataSet dataSet = new DataSet();
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@RecruitID", recruitID)
                };
                DataTable dataTable = DBBase.ExecuteSP(connectionString, "SelRecruitDetails", sparams);
                foreach (DataRow row in dataTable.Rows)
                {
                    dictionary.Add(Convert.ToInt32(row["MeasurementAttributeID"]), Convert.ToInt32(row["Value"]));
                }
                return dictionary;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int GetRecruitCount(string connectionString, int DressID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@DressID", DressID)
                };
                DataTable dataTable = DBBase.ExecuteSP(connectionString, "SelRecruitCountByDressID", sparams);
                return dataTable.Rows.Count;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int GetRecruitCountPFC(string connectionString, int DressID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@DressID", (DressID > 0) ? ((object)DressID) : Convert.DBNull)
                };
                DataTable dataTable = DBBase.ExecuteSP(connectionString, "SelPFCRecruitCountByDressID", sparams);
                return dataTable.Rows.Count;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateSyncDownDetails(string connectionString, string syncDate, int status)
        {
            int num = 0;
            try
            {
                string commandText = "SELECT ID,LastSyncedDownDate,LastSyncUpDate FROM SSyncedDetails";
                DataSet dataSet = DBBase.ExecuteDataAdapter(connectionString, commandText);
                if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
                {
                    commandText = "UPDATE SSyncedDetails set LastSyncedDownDate ='" + syncDate + "', LastSyncDownStatus=" + status;
                    return Convert.ToInt32(DBBase.ExecuteScalar(connectionString, commandText));
                }
                commandText = "INSERT INTO SSyncedDetails(LastSyncedDownDate, LastSyncDownStatus) Values('" + syncDate + "'," + status + ")";
                return Convert.ToInt32(DBBase.ExecuteScalar(connectionString, commandText));
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateSyncUpDetails(string connectionString, string syncdate, int status)
        {
            int num = 0;
            try
            {
                string commandText = "SELECT ID,LastSyncedDownDate,LastSyncUpDate FROM SSyncedDetails";
                DataSet dataSet = DBBase.ExecuteDataAdapter(connectionString, commandText);
                if (dataSet != null && dataSet.Tables[0].Rows.Count > 0)
                {
                    commandText = "UPDATE SSyncedDetails set LastSyncUpDate ='" + syncdate + "',LastSyncUpStatus=" + status;
                    return Convert.ToInt32(DBBase.ExecuteNonQuery(connectionString, commandText));
                }
                commandText = string.Concat("INSERT INTO SSyncedDetails(LastSyncUpDate, LastSyncUpStatus) Values('", DateTime.Now, "',", status, ")");
                return Convert.ToInt32(DBBase.ExecuteNonQuery(connectionString, commandText));
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetLastSyncDownDate(string connectionString)
        {
            DataTable dataTable = new DataTable();
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelLastSyncDownDate", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetSyncDetails(string connectionString)
        {
            DataTable dataTable = new DataTable();
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelSyncDetails", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetSyncDownHistory(string connectionString)
        {
            DataTable dataTable = new DataTable();
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelSyncDownHistory", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int CopyMeasurementData(string connectionString, DataTable dataTable)
        {
            int result = 0;
            int num = 0;
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    DataSet dataSet = new DataSet();
                    int num2 = 0;
                    foreach (DataRow row in dataTable.Rows)
                    {
                        using (SqlCommand sqlCommand = new SqlCommand(string.Concat("SELECT RecruitID FROM SRecruit Where ServerRecruitID =", row["RecruitID"], " AND SchoolID =", row["SchoolID"]), sqlConnection))
                        {
                            num = Convert.ToInt32(sqlCommand.ExecuteScalar());
                        }
                        int num3 = ((row["IsFirstFit"].ToString() == "True") ? 1 : 0);
                        int num4 = ((row["IsSecondFit"].ToString() == "True") ? 1 : 0);
                        int num5 = ((row["IsThirdFit"].ToString() == "True") ? 1 : 0);
                        int num6 = ((row["IsFourthFit"].ToString() == "True") ? 1 : 0);
                        int num7 = ((row["SubsequentFit"].ToString() == "True") ? 1 : 0);
                        string text = ((row["TailorID"].ToString() != "") ? row["TailorID"].ToString() : "NULL");
                        string text2 = ((row["BoardmanID"].ToString() != "") ? row["BoardmanID"].ToString() : "NULL");
                        int num8 = ((row["IsAccelerated"].ToString() == "True") ? 1 : 0);
                        string text3 = Convert.ToDateTime(row["DateCreated"]).ToString().Split(' ')[0];
                        string text4 = ((row["SonabendUserID"].ToString() != "") ? row["SonabendUserID"].ToString() : "NULL");
                        string text5 = ((row["SupervisorUserID"].ToString() != "") ? row["SupervisorUserID"].ToString() : "NULL");
                        SqlDataAdapter sqlDataAdapter = null;
                        if (num3 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressMeasureID,RecruitID From RecruitDressMeasurementMap Where RecruitID =", num, " AND MeasurementAttributeID =", row["MeasurementAttributeID"], " AND IsFirstFit =", num3), sqlConnection);
                        }
                        else if (num4 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressMeasureID,RecruitID From RecruitDressMeasurementMap Where RecruitID =", num, " AND MeasurementAttributeID =", row["MeasurementAttributeID"], " AND IsSecondFit =", num4), sqlConnection);
                        }
                        else if (num7 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressMeasureID,RecruitID From RecruitDressMeasurementMap Where RecruitID =", num, " AND MeasurementAttributeID =", row["MeasurementAttributeID"], " AND SubsequentFit =", num7, " AND ServerRecruitMeasureID IS NOT NULL AND (ServerRecruitMeasureID = 0 OR ServerRecruitMeasureID =", row["RecruitDressMeasureID"], ")"), sqlConnection);
                        }
                        else if (num5 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressMeasureID,RecruitID,MeasurementAttributeID,Value From RecruitDressMeasurementMap Where RecruitID =", num, " AND MeasurementAttributeID =", row["MeasurementAttributeID"], " AND IsThirdFit =", num5), sqlConnection);
                        }
                        else if (num6 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressMeasureID,RecruitID,MeasurementAttributeID,Value From RecruitDressMeasurementMap Where RecruitID =", num, " AND MeasurementAttributeID =", row["MeasurementAttributeID"], " AND IsFourthFit =", num6), sqlConnection);
                        }
                        DataSet dataSet2 = new DataSet();
                        sqlDataAdapter?.Fill(dataSet2);
                        if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
                        {
                            using SqlCommand sqlCommand2 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value =", row["Value"], ",IsSyncedUp = 1, ServerRecruitMeasureID = ", row["RecruitDressMeasureID"], " Where MeasurementAttributeID =", row["MeasurementAttributeID"], " AND RecruitID =", num, " AND IsFirstFit =", num3, " AND IsSecondFit=", num4, " AND IsThirdFit=", num5, " AND IsFourthFit=", num6, " AND SubsequentFit=", num7, "  AND ServerRecruitMeasureID = 0"), sqlConnection);
                            result = Convert.ToInt32(sqlCommand2.ExecuteNonQuery());
                        }
                        else
                        {
                            using SqlCommand sqlCommand3 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSyncedUp,IsAccelerated,IsSecondFit,SubsequentFit,TailorID,BoardmanID,ServerRecruitMeasureID,SonabendUserID,SupervisorUserID,IsThirdFit,IsFourthFit) Values(", num, ",", row["SchoolID"], ",", row["DressID"], ",", row["MeasurementAttributeID"], ",", row["Value"], ",'", row["DateCreated"], "',", num3, ",1,", num8, ",", num4, ",", num7, ",", text, ",", text2, ",", row["RecruitDressMeasureID"], ",", text4, ",", text5, ",", num5, ",", num6, ")"), sqlConnection);
                            result = Convert.ToInt32(sqlCommand3.ExecuteNonQuery());
                        }
                        num2++;
                    }
                    sqlConnection.Close();
                }
                return result;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int CopyMeasurementDataDM(string connectionString, DataTable dataTable)
        {
            int result = 0;
            int num = 0;
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    DataSet dataSet = new DataSet();
                    int num2 = 0;
                    foreach (DataRow row in dataTable.Rows)
                    {
                        using (SqlCommand sqlCommand = new SqlCommand(string.Concat("SELECT RecruitID FROM SRecruit Where ServerRecruitID =", row["RecruitID"], " AND SchoolID =", row["SchoolID"]), sqlConnection))
                        {
                            num = Convert.ToInt32(sqlCommand.ExecuteScalar());
                        }
                        int num3 = ((row["IsFirstFit"].ToString() == "True") ? 1 : 0);
                        int num4 = ((row["IsSecondFit"].ToString() == "True") ? 1 : 0);
                        int num5 = ((row["IsThirdFit"].ToString() == "True") ? 1 : 0);
                        int num6 = ((row["IsFourthFit"].ToString() == "True") ? 1 : 0);
                        int num7 = ((row["SubsequentFit"].ToString() == "True") ? 1 : 0);
                        string text = ((row["TailorID"].ToString() != "") ? row["TailorID"].ToString() : "NULL");
                        string text2 = ((row["BoardmanID"].ToString() != "") ? row["BoardmanID"].ToString() : "NULL");
                        string text3 = Convert.ToDateTime(row["DateCreated"]).ToString().Split(' ')[0];
                        string text4 = ((row["SonabendUserID"].ToString() != "") ? row["SonabendUserID"].ToString() : "NULL");
                        string text5 = ((row["SupervisorUserID"].ToString() != "") ? row["SupervisorUserID"].ToString() : "NULL");
                        SqlDataAdapter sqlDataAdapter = null;
                        if (num3 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressDMID,RecruitID From sRecruitDressDMMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND IsFirstFit =", num3), sqlConnection);
                        }
                        else if (num4 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressDMID,RecruitID From sRecruitDressDMMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND IsSecondFit =", num4), sqlConnection);
                        }
                        else if (num7 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressDMID,RecruitID From sRecruitDressDMMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND SubsequentFit =", num7, " AND ServerRecruitDressDMID IS NOT NULL AND (ServerRecruitDressDMID = 0 OR ServerRecruitDressDMID =", row["RecruitDressDMID"], ")"), sqlConnection);
                        }
                        else if (num5 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressDMID,RecruitID,DressID,LengthID,SizeID,Count From sRecruitDressDMMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND IsThirdFit =", num5), sqlConnection);
                        }
                        else if (num6 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressDMID,RecruitID,DressID,LengthID,SizeID,Count From sRecruitDressDMMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND IsFourthFit =", num6), sqlConnection);
                        }
                        DataSet dataSet2 = new DataSet();
                        sqlDataAdapter?.Fill(dataSet2);
                        if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
                        {
                            using SqlCommand sqlCommand2 = new SqlCommand(string.Concat("UPDATE sRecruitDressDMMaster SET Count =", row["Count"], ",SizeID =", CheckNull(row["SizeID"]), ",LengthID =", CheckNull(row["LengthID"]), ",IsSyncedUp = 1, ServerRecruitDressDMID = ", row["RecruitDressDMID"], " Where DressID =", row["DressID"], " AND RecruitID =", num, " AND IsFirstFit =", num3, " AND IsSecondFit=", num4, " AND IsThirdFit=", num5, " AND IsFourthFit=", num6, " AND SubsequentFit=", num7, "  AND ServerRecruitDressDMID = 0"), sqlConnection);
                            result = Convert.ToInt32(sqlCommand2.ExecuteNonQuery());
                        }
                        else
                        {
                            using SqlCommand sqlCommand3 = new SqlCommand(string.Concat("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSyncedUp,IsSecondFit,SubsequentFit,TailorID,BoardmanID,ServerRecruitDressDMID,SonabendUserID,SupervisorUserID,IsThirdFit,IsFourthFit) Values(", num, ",", row["SchoolID"], ",", row["DressID"], ",", CheckNull(row["SizeID"]), ",", CheckNull(row["LengthID"]), ",", row["Count"], ",'", row["DateCreated"], "',", num3, ",1,", num4, ",", num7, ",", text, ",", text2, ",", row["RecruitDressDMID"], ",", text4, ",", text5, ",", num5, ",", num6, ")"), sqlConnection);
                            result = Convert.ToInt32(sqlCommand3.ExecuteNonQuery());
                        }
                        num2++;
                    }
                    sqlConnection.Close();
                }
                return result;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int CopyMeasurementDataPFC(string connectionString, DataTable dataTable)
        {
            int result = 0;
            int num = 0;
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    DataSet dataSet = new DataSet();
                    int num2 = 0;
                    foreach (DataRow row in dataTable.Rows)
                    {
                        using (SqlCommand sqlCommand = new SqlCommand(string.Concat("SELECT RecruitID FROM SRecruit Where ServerRecruitID =", row["RecruitID"], " AND SchoolID =", row["SchoolID"]), sqlConnection))
                        {
                            num = Convert.ToInt32(sqlCommand.ExecuteScalar());
                        }
                        int num3 = ((row["IsFirstFit"].ToString() == "True") ? 1 : 0);
                        int num4 = ((row["IsSecondFit"].ToString() == "True") ? 1 : 0);
                        int num5 = ((row["IsThirdFit"].ToString() == "True") ? 1 : 0);
                        int num6 = ((row["IsFourthFit"].ToString() == "True") ? 1 : 0);
                        int num7 = ((row["SubsequentFit"].ToString() == "True") ? 1 : 0);
                        string text = ((row["TailorID"].ToString() != "") ? row["TailorID"].ToString() : "NULL");
                        string text2 = ((row["BoardmanID"].ToString() != "") ? row["BoardmanID"].ToString() : "NULL");
                        string text3 = Convert.ToDateTime(row["DateCreated"]).ToString().Split(' ')[0];
                        string text4 = ((row["SonabendUserID"].ToString() != "") ? row["SonabendUserID"].ToString() : "NULL");
                        string text5 = ((row["SupervisorUserID"].ToString() != "") ? row["SupervisorUserID"].ToString() : "NULL");
                        SqlDataAdapter sqlDataAdapter = null;
                        if (num3 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressPFCID,RecruitID From sRecruitDressPFCMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND IsFirstFit =", num3), sqlConnection);
                        }
                        else if (num4 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressPFCID,RecruitID From sRecruitDressPFCMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND IsSecondFit =", num4), sqlConnection);
                        }
                        else if (num7 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressPFCID,RecruitID From sRecruitDressPFCMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND SubsequentFit =", num7, " AND ServerRecruitDressPFCID IS NOT NULL AND (ServerRecruitDressPFCID = 0 OR ServerRecruitDressPFCID =", row["RecruitDressPFCID"], ")"), sqlConnection);
                        }
                        else if (num5 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressPFCID,RecruitID,DressID,Count From sRecruitDressPFCMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND IsThirdFit =", num5), sqlConnection);
                        }
                        else if (num6 == 1)
                        {
                            sqlDataAdapter = new SqlDataAdapter(string.Concat("Select RecruitDressPFCID,RecruitID,DressID,Count From sRecruitDressPFCMaster Where RecruitID =", num, " AND DressID =", row["DressID"], " AND IsFourthFit =", num6), sqlConnection);
                        }
                        DataSet dataSet2 = new DataSet();
                        sqlDataAdapter?.Fill(dataSet2);
                        if (dataSet2 != null && dataSet2.Tables.Count > 0 && dataSet2.Tables[0].Rows.Count > 0)
                        {
                            using SqlCommand sqlCommand2 = new SqlCommand(string.Concat("UPDATE sRecruitDressPFCMaster SET Count =", row["Count"], ",IsSyncedUp = 1, ServerRecruitDressPFCID = ", row["RecruitDressPFCID"], " Where DressID =", row["DressID"], " AND RecruitID =", num, " AND IsFirstFit =", num3, " AND IsSecondFit=", num4, " AND IsThirdFit=", num5, " AND IsFourthFit=", num6, " AND SubsequentFit=", num7, "  AND ServerRecruitDressPFCID = 0"), sqlConnection);
                            result = Convert.ToInt32(sqlCommand2.ExecuteNonQuery());
                        }
                        else
                        {
                            using SqlCommand sqlCommand3 = new SqlCommand(string.Concat("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSyncedUp,IsSecondFit,SubsequentFit,TailorID,BoardmanID,ServerRecruitDressPFCID,SonabendUserID,SupervisorUserID,IsThirdFit,IsFourthFit) Values(", num, ",", row["SchoolID"], ",", row["DressID"], ",", row["Count"], ",'", row["DateCreated"], "',", num3, ",1,", num4, ",", num7, ",", text, ",", text2, ",", row["RecruitDressPFCID"], ",", text4, ",", text5, ",", num5, ",", num6, ")"), sqlConnection);
                            result = Convert.ToInt32(sqlCommand3.ExecuteNonQuery());
                        }
                        num2++;
                    }
                    sqlConnection.Close();
                }
                return result;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        private static string CheckNull(object data)
        {
            try
            {
                int num = Convert.ToInt32(data.ToString());
                if (num > 0)
                {
                    return num.ToString();
                }
            }
            catch
            {
            }
            return "null";
        }

        public static int UpdateSyncupStatus(string connectionString, List<string> lstRecruitIds)
        {
            int num = 0;
            try
            {
                for (int i = 0; i < lstRecruitIds.Count; i++)
                {
                    SqlParameter[] sparams = new SqlParameter[1]
                    {
                    new SqlParameter("@RecruitID", Convert.ToInt32(lstRecruitIds[i]))
                    };
                    num += DBBase.ExecuteSP_DML(connectionString, "UPDSyncupStatusByRecruitID", sparams);
                }
                return num;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetApprovedSession(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelApprovedSession", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateSyncedUpStatus(string connectionString, List<string> lstRecruitIds)
        {
            int result = 0;
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            try
            {
                sqlConnection.Open();
                for (int i = 0; i < lstRecruitIds.Count; i++)
                {
                    string text = "UPDATE RecruitDressMeasurementMap set IsSyncedUp = 1  Where RecruitID = " + lstRecruitIds[i];
                    result = DBBase.ExecuteNonQuery(sqlConnection, text.ToString());
                }
                for (int j = 0; j < lstRecruitIds.Count; j++)
                {
                    string text2 = "UPDATE sRecruitDressDMMaster set IsSyncedUp = 1  Where RecruitID = " + lstRecruitIds[j];
                    result = DBBase.ExecuteNonQuery(sqlConnection, text2.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
            finally
            {
                try
                {
                    sqlConnection.Close();
                    sqlConnection = null;
                }
                catch
                {
                }
            }
        }

        public static int GetValueofAttribute(string connectionString, string AtrributeName, int recruitID, int schoolID)
        {
            try
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("SELECT Value From RecruitDressMEasurementmap RD ");
                stringBuilder.Append("Inner Join SMeasurementattribute SM on  SM.MeasurementAttributeID = RD.MeasurementAttributeID ");
                stringBuilder.Append("Inner Join SRecruit SR on SR.RecruitID = RD.RecruitID ");
                stringBuilder.Append("where SM.ISDELETED=0 AND SR.IsMeasured =1 AND SR.IsSyncedUp =0 AND RD.SchoolID =" + schoolID);
                stringBuilder.Append(" AND SR.RecruitID =" + recruitID + " AND ButtonName='" + AtrributeName + "'");
                return Convert.ToInt32(DBBase.ExecuteScalar(connectionString, stringBuilder.ToString()));
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static Dictionary<int, string> GetRecruitDetailsByID(string connectionString, string strRecruitsArray)
        {
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            try
            {
                using SqlConnection sqlConnection = new SqlConnection(connectionString);
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand("SELECT dbo.[GetReversedName](RecruitName) as RecruitName, RecruitID FROM SRecruit WHERE RecruitID IN (" + strRecruitsArray + ")", sqlConnection);
                SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
                while (sqlDataReader.Read())
                {
                    dictionary.Add(Convert.ToInt32(sqlDataReader["RecruitID"]), sqlDataReader["RecruitName"].ToString());
                }
                sqlConnection.Close();
                return dictionary;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateAccelratedDelivery(string connectionString, int IsAccelrated)
        {
            try
            {
                string text = "UPDATE SSyncedDetails set IsAccelerated = " + IsAccelrated;
                return DBBase.ExecuteNonQuery(connectionString, text.ToString());
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static bool GetAcceleratedDelivery(string connectionString)
        {
            try
            {
                string text = "SELECT TOP 1 IsAccelerated FROM SSyncedDetails";
                bool flag;
                return flag = Convert.ToBoolean(DBBase.ExecuteScalar(connectionString, text.ToString()));
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int UpdateAccelratedDeliveryFlag(string connectionString, int IsAccelrated, DataTable dt)
        {
            int result = 0;
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();
            try
            {
                foreach (DataRow row in dt.Rows)
                {
                    string text = "UPDATE RecruitDressmeasurementmap Set IsAccelerated =1 WHERE RecruitID =" + row["RecruitID"];
                    result = DBBase.ExecuteNonQuery(sqlConnection, text.ToString());
                }
                return result;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
            finally
            {
                try
                {
                    sqlConnection.Close();
                    sqlConnection = null;
                }
                catch
                {
                }
            }
        }

        public static int UpdateAccelratedDeliveryFlag(string connectionString, int IsAccelrated, long recruitID)
        {
            int num = 0;
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();
            try
            {
                string text = "UPDATE RecruitDressmeasurementmap Set IsAccelerated =" + IsAccelrated + " WHERE RecruitID =" + recruitID.ToString();
                return DBBase.ExecuteNonQuery(sqlConnection, text.ToString());
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
            finally
            {
                try
                {
                    sqlConnection.Close();
                    sqlConnection = null;
                }
                catch
                {
                }
            }
        }

        public static DataSet GetAcceleratedDeliveryRecruit(string connectionString)
        {
            try
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("SELECT RecruitID FROM SRecruit WHERE IsMeasured = 1 ");
                stringBuilder.Append("AND SessionApproved =0 AND IsSyncedUp = 0");
                return DBBase.ExecuteDataAdapter(connectionString, stringBuilder.ToString());
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int GetAccelforRTR(string connectionString)
        {
            try
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("SELECT COUNT(RecruitID) FROM SRecruit WHERE IsMeasured = 1 AND ");
                stringBuilder.Append("IsSyncedUp = 0 AND SessionApproved = 0");
                return Convert.ToInt32(DBBase.ExecuteScalar(connectionString, stringBuilder.ToString()));
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int GetAccelforRTROnAccCount(string connectionString)
        {
            try
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("SELECT COUNT(RecruitID) FROM SRecruit WHERE IsMeasured = 1 AND IsSyncedUp = 0 AND SessionApproved = 0 ");
                stringBuilder.Append(" AND RecruitID IN (SELECT RecruitID FROM RecruitDressMeasurementMap WHERE IsAccelerated = 1 AND IsSyncedUp = 0  )");
                return Convert.ToInt32(DBBase.ExecuteScalar(connectionString, stringBuilder.ToString()));
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static void UpdateLastModifiedDate(string connectionString)
        {
            try
            {
                DBBase.ExecuteSP_DML(connectionString, "UpdLastModifiedDate", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetPlatoons(string connectionString, int schoolID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@SchoolID", schoolID)
                };
                return DBBase.ExecuteSP(connectionString, "SelPlatoons", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static DataTable GetValuesOfDress(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelValuesOfDress", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int DeleteRecruitFromSession(string connectionString, int recruitID, int verified, int session, int sonabend, int measured, int synced)
        {
            int result = 0;
            string text = "";
            bool flag = false;
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = false;
            try
            {
                using SqlConnection sqlConnection = new SqlConnection(connectionString);
                sqlConnection.Open();
                using SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
                try
                {
                    using (SqlCommand sqlCommand = new SqlCommand("DELETE FROM RecruitDressMeasurementMap Where RecruitID =" + recruitID + " AND IsSyncedUp = 0", sqlConnection, sqlTransaction))
                    {
                        result = sqlCommand.ExecuteNonQuery();
                    }
                    string text2 = DateTime.Now.ToString();
                    string commandText = "SELECT LastModifiedDate FROM SRecruit where recruitid =" + recruitID;
                    text = DBBase.ExecuteScalar(connectionString, commandText).ToString();
                    if (text != "")
                    {
                        try
                        {
                            using SqlCommand sqlCommand2 = new SqlCommand("SELECT Top(1) IsFirstFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + recruitID + "  Order by DateCreated Desc", sqlConnection, sqlTransaction);
                            flag = Convert.ToBoolean(sqlCommand2.ExecuteScalar());
                        }
                        catch
                        {
                            flag = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand3 = new SqlCommand("SELECT Top 1 IsSecondFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + recruitID + "  Order by DateCreated Desc", sqlConnection, sqlTransaction);
                            flag2 = Convert.ToBoolean(sqlCommand3.ExecuteScalar());
                        }
                        catch
                        {
                            flag2 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand4 = new SqlCommand("SELECT Top 1 IsThirdFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + recruitID + "  Order by DateCreated Desc", sqlConnection, sqlTransaction);
                            flag3 = Convert.ToBoolean(sqlCommand4.ExecuteScalar());
                        }
                        catch
                        {
                            flag3 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand5 = new SqlCommand("SELECT Top 1 IsFourthFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + recruitID + "  Order by DateCreated Desc", sqlConnection, sqlTransaction);
                            flag4 = Convert.ToBoolean(sqlCommand5.ExecuteScalar());
                        }
                        catch
                        {
                            flag4 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand6 = new SqlCommand("SELECT Top 1 IsSubsequentFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + recruitID + "  Order by DateCreated Desc", sqlConnection, sqlTransaction);
                            flag5 = Convert.ToBoolean(sqlCommand6.ExecuteScalar());
                        }
                        catch
                        {
                            flag5 = false;
                        }
                    }
                    using (SqlCommand sqlCommand7 = new SqlCommand("UPDATE SRecruit Set Verified =" + verified + ",SessionApproved = " + session + ",SonabendApproved =" + sonabend + ",IsMeasured = " + measured + ",IsFirstFit = " + (flag ? 1 : 0) + ",IsSecondFit = " + (flag2 ? 1 : 0) + ",IsThirdFit = " + (flag3 ? 1 : 0) + ",IsFourthFit = " + (flag4 ? 1 : 0) + ",IsSubsequentFit = " + (flag5 ? 1 : 0) + ",IsSyncedUp=" + synced + ",Note='' Where RecruitID =" + recruitID + " AND IsSyncedUp = 0", sqlConnection, sqlTransaction))
                    {
                        result = sqlCommand7.ExecuteNonQuery();
                    }
                    sqlTransaction.Commit();
                }
                catch (Exception ex)
                {
                    sqlTransaction.Rollback();
                    FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                    throw ex;
                }
                sqlConnection.Close();
                return result;
            }
            catch (Exception ex2)
            {
                FileLogger.WriteEntry(ex2.Message + " " + ex2.StackTrace);
                throw ex2;
            }
        }

        public static void DeleteOldRecords(string connectionString)
        {
            int num = 0;
            try
            {
                using SqlConnection sqlConnection = new SqlConnection(connectionString);
                sqlConnection.Open();
                using SqlTransaction sqlTransaction = sqlConnection.BeginTransaction();
                try
                {
                    using (SqlCommand sqlCommand = new SqlCommand(string.Concat("DELETE FROM RecruitDressMeasurementMap Where DateCreated <='", DateTime.Now.AddYears(-10).ToString("MM/dd/yyyy"), "'"), sqlConnection, sqlTransaction))
                    {
                        num = sqlCommand.ExecuteNonQuery();
                    }
                    using (SqlCommand sqlCommand2 = new SqlCommand(string.Concat("DELETE FROM SRecruit Where UploadDate<='", DateTime.Now.AddYears(-10).ToString("MM/dd/yyyy"), "'"), sqlConnection, sqlTransaction))
                    {
                        num = sqlCommand2.ExecuteNonQuery();
                    }
                    sqlTransaction.Commit();
                }
                catch (Exception ex)
                {
                    sqlTransaction.Rollback();
                    FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                    throw ex;
                }
                sqlConnection.Close();
            }
            catch (Exception ex2)
            {
                FileLogger.WriteEntry(ex2.Message + " " + ex2.StackTrace);
                throw ex2;
            }
        }

        public static DataTable GetRecruitFit(string connectionString, int recruitID)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@RecruitID", recruitID)
                };
                return DBBase.ExecuteSP(connectionString, "SelRecruitFit", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static Dictionary<string, string> GetPlatoonListInSession(string connectionString)
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string>();
            try
            {
                DataTable dataTable = DBBase.ExecuteSP(connectionString, "SelPlatoonListInSession", null);
                foreach (DataRow row in dataTable.Rows)
                {
                    if (!dictionary.Keys.Contains(row["PlatoonNumber"].ToString()))
                    {
                        dictionary.Add(row["PlatoonNumber"].ToString(), row["PlatoonNumber"].ToString());
                    }
                }
                return dictionary;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static Dictionary<int, string> GetRecruitsInPlatoon(string connectionString, string Platoon)
        {
            Dictionary<int, string> dictionary = new Dictionary<int, string>();
            DataSet dataSet = new DataSet();
            try
            {
                SqlParameter[] sparams = new SqlParameter[1]
                {
                new SqlParameter("@PlatoonNumber", Platoon)
                };
                DataTable dataTable = DBBase.ExecuteSP(connectionString, "SelRecruitsInPlatoon", sparams);
                foreach (DataRow row in dataTable.Rows)
                {
                    if (!dictionary.Keys.Contains(Convert.ToInt32(row["RecruitID"])))
                    {
                        dictionary.Add(Convert.ToInt32(row["RecruitID"]), row["RecruitName"].ToString());
                    }
                }
                return dictionary;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static void UpdateSonabendUserID(string connectionString, int UserID, DataTable dtRecruitsInSession)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            try
            {
                sqlConnection.Open();
                foreach (DataRow row in dtRecruitsInSession.Rows)
                {
                    StringBuilder stringBuilder = new StringBuilder();
                    stringBuilder.Append("Update RecruitDressMeasurementMap Set SonabendUserID = " + UserID);
                    stringBuilder.Append(" Where RecruitID = " + row["RecruitID"]);
                    DBBase.ExecuteNonQuery(sqlConnection, stringBuilder.ToString());
                    StringBuilder stringBuilder2 = new StringBuilder();
                    stringBuilder2.Append("Update sRecruitDressDMMaster Set SonabendUserID = " + UserID);
                    stringBuilder2.Append(" Where RecruitID = " + row["RecruitID"]);
                    DBBase.ExecuteNonQuery(sqlConnection, stringBuilder2.ToString());
                    StringBuilder stringBuilder3 = new StringBuilder();
                    stringBuilder3.Append("Update sRecruitDressPFCMaster Set SonabendUserID = " + UserID);
                    stringBuilder3.Append(" Where RecruitID = " + row["RecruitID"]);
                    DBBase.ExecuteNonQuery(sqlConnection, stringBuilder3.ToString());
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
            finally
            {
                try
                {
                    sqlConnection.Close();
                    sqlConnection = null;
                }
                catch
                {
                }
            }
        }

        public static void UpdateSupervisorUserID(string connectionString, int UserID, DataTable dtRecruitsInSession)
        {
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            try
            {
                sqlConnection.Open();
                foreach (DataRow row in dtRecruitsInSession.Rows)
                {
                    StringBuilder stringBuilder = new StringBuilder();
                    stringBuilder.Append("Update RecruitDressMeasurementMap Set SupervisorUserID = " + UserID);
                    stringBuilder.Append(" Where RecruitID = " + row["RecruitID"]);
                    DBBase.ExecuteNonQuery(sqlConnection, stringBuilder.ToString());
                    StringBuilder stringBuilder2 = new StringBuilder();
                    stringBuilder2.Append("Update sRecruitDressDMMaster Set SupervisorUserID = " + UserID);
                    stringBuilder2.Append(" Where RecruitID = " + row["RecruitID"]);
                    DBBase.ExecuteNonQuery(sqlConnection, stringBuilder2.ToString());
                    StringBuilder stringBuilder3 = new StringBuilder();
                    stringBuilder3.Append("Update sRecruitDressPFCMaster Set SupervisorUserID = " + UserID);
                    stringBuilder3.Append(" Where RecruitID = " + row["RecruitID"]);
                    DBBase.ExecuteNonQuery(sqlConnection, stringBuilder3.ToString());
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
            finally
            {
                try
                {
                    sqlConnection.Close();
                    sqlConnection = null;
                }
                catch
                {
                }
            }
        }

        public static DataTable GetRecruitInSession(string connectionString)
        {
            try
            {
                return DBBase.ExecuteSP(connectionString, "SelRecruitInSession", null);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int InsertMeasurements(string connectionString, Dictionary<string, int> dic, int RecruitID, string Notes, int tailorID, int SchoolID, int BoardmanID)
        {
            int num = 0;
            int num2 = 0;
            bool flag = false;
            string text = "";
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            DataTable dataTable = new DataTable();
            DataTable dataTable2 = new DataTable();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string text2 = DateTime.Now.ToString();
                    string commandText = "SELECT LastModifiedDate FROM SRecruit where recruitid =" + RecruitID;
                    text = DBBase.ExecuteScalar(connectionString, commandText).ToString();
                    if (text != "")
                    {
                        try
                        {
                            using SqlCommand sqlCommand = new SqlCommand("SELECT Top(1) IsFirstFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag2 = Convert.ToBoolean(sqlCommand.ExecuteScalar());
                        }
                        catch
                        {
                            flag2 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand2 = new SqlCommand("SELECT Top 1 IsSecondFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag5 = Convert.ToBoolean(sqlCommand2.ExecuteScalar());
                        }
                        catch
                        {
                            flag5 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand3 = new SqlCommand("SELECT Top 1 IsThirdFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag6 = Convert.ToBoolean(sqlCommand3.ExecuteScalar());
                        }
                        catch
                        {
                            flag6 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand4 = new SqlCommand("SELECT Top 1 IsFourthFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag3 = Convert.ToBoolean(sqlCommand4.ExecuteScalar());
                        }
                        catch
                        {
                            flag3 = false;
                        }
                    }
                    foreach (KeyValuePair<string, int> item in dic)
                    {
                        SqlDataAdapter sqlDataAdapter = null;
                        string key = item.Key;
                        try
                        {
                            dataTable.Rows.Clear();
                        }
                        catch
                        {
                        }
                        sqlDataAdapter = new SqlDataAdapter("SELECT MeasurementAttributeID,DressID from SMeasurementAttribute WHERE ISDELETED=0 AND ButtonName='" + key + "' AND schoolid =" + SchoolID, sqlConnection);
                        sqlDataAdapter.Fill(dataTable);
                        StringBuilder stringBuilder = new StringBuilder();
                        stringBuilder.AppendFormat("SELECT RecruitID,SchoolID,SessionApproved,IsMeasured,FileID,RecruitName,COMPONENT,");
                        stringBuilder.AppendFormat("SSN,PlatoonNumber,Rank,Gender from srecruit WHERE recruitid ={0}", RecruitID);
                        sqlDataAdapter = new SqlDataAdapter(stringBuilder.ToString(), sqlConnection);
                        sqlDataAdapter.Fill(dataTable2);
                        flag = Convert.ToBoolean(dataTable2.Rows[0]["SessionApproved"]);
                        flag4 = Convert.ToBoolean(dataTable2.Rows[0]["IsMeasured"]);
                        int value = item.Value;
                        if (dataTable.Rows.Count <= 0)
                        {
                            continue;
                        }
                        if (text == "" && !flag && !flag4)
                        {
                            using (SqlCommand sqlCommand5 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 1, ",0,0,0,0,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                            {
                                num = sqlCommand5.ExecuteNonQuery();
                            }
                            using SqlCommand sqlCommand6 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 1,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=0  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                            num2 = sqlCommand6.ExecuteNonQuery();
                        }
                        else if (flag2 && !flag3 && !flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                using SqlCommand sqlCommand7 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection);
                                num = sqlCommand7.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand8 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",", 1, ",", 0, ",0,0, ", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                                {
                                    num = sqlCommand8.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand9 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=1,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=0  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num2 = sqlCommand9.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && flag3 && !flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                using SqlCommand sqlCommand10 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection);
                                num = sqlCommand10.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand11 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",", 0, ",", 1, ",0,0,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                                {
                                    num = sqlCommand11.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand12 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=1  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num2 = sqlCommand12.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && !flag3 && flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                using SqlCommand sqlCommand13 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection);
                                num = sqlCommand13.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand14 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",", 0, ",", 0, ",1,0,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                                {
                                    num = sqlCommand14.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand15 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=1,IsFourthFit=0,IsSubsequentFit=0 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num2 = sqlCommand15.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && !flag3 && !flag5 && flag6)
                        {
                            if (!flag)
                            {
                                using (SqlCommand sqlCommand16 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection))
                                {
                                    num = sqlCommand16.ExecuteNonQuery();
                                }
                                if (num == 0)
                                {
                                    using SqlCommand sqlCommand17 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",", 0, ",", 0, ",0,1,", tailorID, ",", BoardmanID, ",0)"), sqlConnection);
                                    num = sqlCommand17.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                using (SqlCommand sqlCommand18 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",", 0, ",", 0, ",0,1,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                                {
                                    num = sqlCommand18.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand19 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=1,IsSubsequentFit=0 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num2 = sqlCommand19.ExecuteNonQuery();
                            }
                        }
                        else if (!flag)
                        {
                            using SqlCommand sqlCommand20 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection);
                            num = sqlCommand20.ExecuteNonQuery();
                        }
                        else
                        {
                            using (SqlCommand sqlCommand21 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",0,1,0,0,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                            {
                                num = sqlCommand21.ExecuteNonQuery();
                            }
                            using SqlCommand sqlCommand22 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=1 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                            num2 = sqlCommand22.ExecuteNonQuery();
                        }
                        try
                        {
                            if (item.Key.ToLower() == "more_btnaccelerated")
                            {
                                bool flag7 = false;
                                if (item.Value > 0)
                                {
                                    flag7 = true;
                                }
                                UpdateAccelratedDeliveryFlag(connectionString, flag7 ? 1 : 0, RecruitID);
                            }
                        }
                        catch (Exception ex)
                        {
                            FileLogger.WriteEntry("UpdateAccelratedDeliveryFlag Failed : " + ex.Message + " " + ex.StackTrace);
                        }
                    }
                    using (SqlCommand sqlCommand23 = new SqlCommand("UPDATE SRecruit set IsSyncedUp = 0,SessionApproved =0 ,SonabendApproved = 0,Verified=0 WHERE RecruitID =" + RecruitID, sqlConnection))
                    {
                        num = sqlCommand23.ExecuteNonQuery();
                    }
                    int num3 = Convert.ToInt32((dataTable2.Rows[0]["SchoolID"].ToString() != "") ? dataTable2.Rows[0]["SchoolID"] : ((object)0));
                    int num4 = Convert.ToInt32((dataTable2.Rows[0]["FileID"].ToString() != "") ? dataTable2.Rows[0]["FileID"] : ((object)0));
                    string text3 = dataTable2.Rows[0]["RecruitName"].ToString();
                    int num5 = ((dataTable2.Rows[0]["COMPONENT"].ToString() == "True") ? 1 : 0);
                    string text4 = ((dataTable2.Rows[0]["SSN"].ToString() == "") ? null : dataTable2.Rows[0]["SSN"].ToString());
                    string text5 = ((dataTable2.Rows[0]["PlatoonNumber"].ToString() == "") ? null : dataTable2.Rows[0]["PlatoonNumber"].ToString());
                    string text6 = ((dataTable2.Rows[0]["Rank"].ToString() == "") ? null : dataTable2.Rows[0]["Rank"].ToString());
                    string text7 = ((dataTable2.Rows[0]["Gender"].ToString() == "") ? "M" : dataTable2.Rows[0]["Gender"].ToString());
                    using (SqlCommand sqlCommand24 = new SqlCommand("UPDATE SRecruit set Note = '" + Notes + "' WHERE RecruitID =" + RecruitID, sqlConnection))
                    {
                        num = sqlCommand24.ExecuteNonQuery();
                    }
                    sqlConnection.Close();
                }
                return num;
            }
            catch (Exception ex2)
            {
                FileLogger.WriteEntry(ex2.Message + " " + ex2.StackTrace);
                throw ex2;
            }
        }

        public static int InsertMeasurementsRTR(string connectionString, Dictionary<string, int> dic, int RecruitID, string Notes, int tailorID, int SchoolID, int BoardmanID)
        {
            int result = 0;
            int num = 0;
            bool flag = false;
            string text = "";
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            DataTable dataTable = new DataTable();
            DataTable dataTable2 = new DataTable();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string text2 = DateTime.Now.ToString();
                    string commandText = "SELECT LastModifiedDate FROM SRecruit where recruitid =" + RecruitID;
                    text = DBBase.ExecuteScalar(connectionString, commandText).ToString();
                    if (text != "")
                    {
                        try
                        {
                            using SqlCommand sqlCommand = new SqlCommand("SELECT Top(1) IsFirstFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag2 = Convert.ToBoolean(sqlCommand.ExecuteScalar());
                        }
                        catch
                        {
                            flag2 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand2 = new SqlCommand("SELECT Top 1 IsSecondFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag5 = Convert.ToBoolean(sqlCommand2.ExecuteScalar());
                        }
                        catch
                        {
                            flag5 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand3 = new SqlCommand("SELECT Top 1 IsThirdFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag6 = Convert.ToBoolean(sqlCommand3.ExecuteScalar());
                        }
                        catch
                        {
                            flag6 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand4 = new SqlCommand("SELECT Top 1 IsFourthFit FROM RecruitDressMeasurementMap WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag3 = Convert.ToBoolean(sqlCommand4.ExecuteScalar());
                        }
                        catch
                        {
                            flag3 = false;
                        }
                    }
                    foreach (KeyValuePair<string, int> item in dic)
                    {
                        SqlDataAdapter sqlDataAdapter = null;
                        string key = item.Key;
                        sqlDataAdapter = new SqlDataAdapter("SELECT MeasurementAttributeID,DressID from SMeasurementAttribute WHERE ISDELETED=0 AND ButtonName='" + key + "' AND schoolid =" + SchoolID, sqlConnection);
                        sqlDataAdapter.Fill(dataTable);
                        StringBuilder stringBuilder = new StringBuilder();
                        stringBuilder.AppendFormat("SELECT RecruitID,SchoolID,SessionApproved,IsMeasured,FileID,RecruitName,COMPONENT,");
                        stringBuilder.AppendFormat("SSN,PlatoonNumber,Rank,Gender from srecruit WHERE recruitid ={0}", RecruitID);
                        sqlDataAdapter = new SqlDataAdapter(stringBuilder.ToString(), sqlConnection);
                        sqlDataAdapter.Fill(dataTable2);
                        flag = Convert.ToBoolean(dataTable2.Rows[0]["SessionApproved"]);
                        flag4 = Convert.ToBoolean(dataTable2.Rows[0]["IsMeasured"]);
                        int value = item.Value;
                        if (dataTable.Rows.Count <= 0)
                        {
                            return 0;
                        }
                        if (text == "" && !flag && !flag4)
                        {
                            using (SqlCommand sqlCommand5 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 1, ",0,0,0,0,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                            {
                                result = sqlCommand5.ExecuteNonQuery();
                            }
                            using SqlCommand sqlCommand6 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 1,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=0  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                            num = sqlCommand6.ExecuteNonQuery();
                        }
                        else if (flag2 && !flag3 && !flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                using SqlCommand sqlCommand7 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection);
                                result = sqlCommand7.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand8 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",", 1, ",", 0, ",0,0, ", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                                {
                                    result = sqlCommand8.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand9 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=1,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=0  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand9.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && flag3 && !flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                using SqlCommand sqlCommand10 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection);
                                result = sqlCommand10.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand11 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",", 0, ",", 1, ",0,0,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                                {
                                    result = sqlCommand11.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand12 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=1  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand12.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && !flag3 && flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                using SqlCommand sqlCommand13 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection);
                                result = sqlCommand13.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand14 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",", 0, ",", 0, ",1,0,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                                {
                                    result = sqlCommand14.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand15 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=1,IsFourthFit=0,IsSubsequentFit=0 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand15.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && !flag3 && !flag5 && flag6)
                        {
                            if (!flag)
                            {
                                using SqlCommand sqlCommand16 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection);
                                result = sqlCommand16.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand17 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",", 0, ",", 0, ",0,1,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                                {
                                    result = sqlCommand17.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand18 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=1,IsSubsequentFit=0 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand18.ExecuteNonQuery();
                            }
                        }
                        else if (!flag)
                        {
                            using SqlCommand sqlCommand19 = new SqlCommand(string.Concat("UPDATE RecruitDressMeasurementMap SET Value=", value, " WHERE RecruitID = ", RecruitID, " AND SchoolID=", SchoolID, " AND DressID=", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], " AND MeasurementAttributeID=", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"]), sqlConnection);
                            result = sqlCommand19.ExecuteNonQuery();
                        }
                        else
                        {
                            using (SqlCommand sqlCommand20 = new SqlCommand(string.Concat("INSERT INTO RecruitDressMeasurementMap(RecruitID,SchoolID,DressID,MeasurementAttributeID,Value,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitMeasureID) VALUES(", RecruitID, ",", SchoolID, ",", dataTable.Rows[dataTable.Rows.Count - 1]["DressID"], ",", dataTable.Rows[dataTable.Rows.Count - 1]["MeasurementAttributeID"], ",", value, ",'", text2, "',", 0, ",0,1,0,0,", tailorID, ",", BoardmanID, ",0)"), sqlConnection))
                            {
                                result = sqlCommand20.ExecuteNonQuery();
                            }
                            using SqlCommand sqlCommand21 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=1 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                            num = sqlCommand21.ExecuteNonQuery();
                        }
                        try
                        {
                            if (item.Key.ToLower() == "more_btnaccelerated")
                            {
                                bool flag7 = false;
                                if (item.Value > 0)
                                {
                                    flag7 = true;
                                }
                                UpdateAccelratedDeliveryFlag(connectionString, flag7 ? 1 : 0, RecruitID);
                            }
                        }
                        catch (Exception ex)
                        {
                            FileLogger.WriteEntry("UpdateAccelratedDeliveryFlag Failed : " + ex.Message + " " + ex.StackTrace);
                        }
                    }
                    sqlConnection.Close();
                }
                return result;
            }
            catch (Exception ex2)
            {
                FileLogger.WriteEntry(ex2.Message + " " + ex2.StackTrace);
                throw ex2;
            }
        }

        public static int InsertMeasurementsDM(string connectionString, Dictionary<string, string> dic, int RecruitID, string Notes, int tailorID, int SchoolID, int BoardmanID)
        {
            int result = 0;
            int num = 0;
            bool flag = false;
            string text = "";
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string text2 = DateTime.Now.ToString();
                    string commandText = "SELECT LastModifiedDate FROM SRecruit where recruitid =" + RecruitID;
                    text = DBBase.ExecuteScalar(connectionString, commandText).ToString();
                    if (text != "")
                    {
                        try
                        {
                            using SqlCommand sqlCommand = new SqlCommand("SELECT Top(1) IsFirstFit FROM sRecruitDressDMMaster WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag2 = Convert.ToBoolean(sqlCommand.ExecuteScalar());
                        }
                        catch
                        {
                            flag2 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand2 = new SqlCommand("SELECT Top 1 IsSecondFit FROM sRecruitDressDMMaster WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag5 = Convert.ToBoolean(sqlCommand2.ExecuteScalar());
                        }
                        catch
                        {
                            flag5 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand3 = new SqlCommand("SELECT Top 1 IsThirdFit FROM sRecruitDressDMMaster WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag6 = Convert.ToBoolean(sqlCommand3.ExecuteScalar());
                        }
                        catch
                        {
                            flag6 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand4 = new SqlCommand("SELECT Top 1 IsFourthFit FROM sRecruitDressDMMaster WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag3 = Convert.ToBoolean(sqlCommand4.ExecuteScalar());
                        }
                        catch
                        {
                            flag3 = false;
                        }
                    }
                    foreach (KeyValuePair<string, string> item in dic)
                    {
                        SqlDataAdapter sqlDataAdapter = null;
                        string key = item.Key;
                        StringBuilder stringBuilder = new StringBuilder();
                        stringBuilder.AppendFormat("SELECT RecruitID,SchoolID,SessionApproved,IsMeasured,FileID,RecruitName,COMPONENT,");
                        stringBuilder.AppendFormat("SSN,PlatoonNumber,Rank,Gender from srecruit WHERE recruitid ={0}", RecruitID);
                        sqlDataAdapter = new SqlDataAdapter(stringBuilder.ToString(), sqlConnection);
                        sqlDataAdapter.Fill(dataTable);
                        flag = Convert.ToBoolean(dataTable.Rows[0]["SessionApproved"]);
                        flag4 = Convert.ToBoolean(dataTable.Rows[0]["IsMeasured"]);
                        string[] array = item.Value.Split(',');
                        int num2 = Convert.ToInt32(array[0]);
                        int num3 = Convert.ToInt32(array[1]);
                        int num4 = Convert.ToInt32(array[2]);
                        int num5 = Convert.ToInt32(array[3]);
                        int num6 = 0;
                        using (SqlCommand sqlCommand5 = new SqlCommand("SELECT RecruitDressDMID FROM sRecruitDressDMMaster WHERE IsSyncedUp= 0 AND RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                        {
                            try
                            {
                                num6 = Convert.ToInt32(sqlCommand5.ExecuteScalar());
                            }
                            catch
                            {
                            }
                        }
                        if (text == "" && !flag && !flag4)
                        {
                            using (SqlCommand sqlCommand6 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + 1 + ",0,0,0,0," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                            {
                                result = sqlCommand6.ExecuteNonQuery();
                            }
                            using SqlCommand sqlCommand7 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 1,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=0  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                            num = sqlCommand7.ExecuteNonQuery();
                        }
                        else if (flag2 && !flag3 && !flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                if (num6 > 0)
                                {
                                    using (SqlCommand sqlCommand8 = new SqlCommand("UPDATE sRecruitDressDMMaster SET Count=" + num2 + ",SizeID=" + ((num4 > 0) ? num4.ToString() : "null") + ",LengthID=" + ((num5 > 0) ? num5.ToString() : "null") + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                    {
                                        result = sqlCommand8.ExecuteNonQuery();
                                    }
                                    continue;
                                }
                                using SqlCommand sqlCommand9 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                                result = sqlCommand9.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand10 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + 0 + "," + 1 + "," + 0 + ",0,0, " + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                                {
                                    result = sqlCommand10.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand11 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=1,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=0  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand11.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && flag3 && !flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                if (num6 > 0)
                                {
                                    using (SqlCommand sqlCommand12 = new SqlCommand("UPDATE sRecruitDressDMMaster SET Count=" + num2 + ",SizeID=" + ((num4 > 0) ? num4.ToString() : "null") + ",LengthID=" + ((num5 > 0) ? num5.ToString() : "null") + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                    {
                                        result = sqlCommand12.ExecuteNonQuery();
                                    }
                                    continue;
                                }
                                using SqlCommand sqlCommand13 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                                result = sqlCommand13.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand14 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + 0 + "," + 0 + "," + 1 + ",0,0," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                                {
                                    result = sqlCommand14.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand15 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=1  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand15.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && !flag3 && flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                if (num6 > 0)
                                {
                                    using (SqlCommand sqlCommand16 = new SqlCommand("UPDATE sRecruitDressDMMaster SET Count=" + num2 + ",SizeID=" + ((num4 > 0) ? num4.ToString() : "null") + ",LengthID=" + ((num5 > 0) ? num5.ToString() : "null") + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                    {
                                        result = sqlCommand16.ExecuteNonQuery();
                                    }
                                    continue;
                                }
                                using SqlCommand sqlCommand17 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                                result = sqlCommand17.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand18 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + 0 + "," + 0 + "," + 0 + ",1,0," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                                {
                                    result = sqlCommand18.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand19 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=1,IsFourthFit=0,IsSubsequentFit=0 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand19.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && !flag3 && !flag5 && flag6)
                        {
                            if (!flag)
                            {
                                if (num6 > 0)
                                {
                                    using (SqlCommand sqlCommand20 = new SqlCommand("UPDATE sRecruitDressDMMaster SET Count=" + num2 + ",SizeID=" + ((num4 > 0) ? num4.ToString() : "null") + ",LengthID=" + ((num5 > 0) ? num5.ToString() : "null") + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                    {
                                        result = sqlCommand20.ExecuteNonQuery();
                                    }
                                    continue;
                                }
                                using SqlCommand sqlCommand21 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                                result = sqlCommand21.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand22 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + 0 + "," + 0 + "," + 0 + ",0,1," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                                {
                                    result = sqlCommand22.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand23 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=1,IsSubsequentFit=0 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand23.ExecuteNonQuery();
                            }
                        }
                        else if (!flag)
                        {
                            if (num6 > 0)
                            {
                                using (SqlCommand sqlCommand24 = new SqlCommand("UPDATE sRecruitDressDMMaster SET Count=" + num2 + ",SizeID=" + ((num4 > 0) ? num4.ToString() : "null") + ",LengthID=" + ((num5 > 0) ? num5.ToString() : "null") + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                {
                                    result = sqlCommand24.ExecuteNonQuery();
                                }
                                continue;
                            }
                            using SqlCommand sqlCommand25 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                            result = sqlCommand25.ExecuteNonQuery();
                        }
                        else
                        {
                            using (SqlCommand sqlCommand26 = new SqlCommand("INSERT INTO sRecruitDressDMMaster(RecruitID,SchoolID,DressID,SizeID,LengthID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressDMID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + ((num4 > 0) ? num4.ToString() : "null") + "," + ((num5 > 0) ? num5.ToString() : "null") + "," + num2 + ",'" + text2 + "'," + 0 + ",0,1,0,0," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                            {
                                result = sqlCommand26.ExecuteNonQuery();
                            }
                            using SqlCommand sqlCommand27 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=1 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                            num = sqlCommand27.ExecuteNonQuery();
                        }
                    }
                    sqlConnection.Close();
                }
                return result;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static int InsertMeasurementsPFC(string connectionString, Dictionary<string, string> dic, int RecruitID, string Notes, int tailorID, int SchoolID, int BoardmanID)
        {
            int result = 0;
            int num = 0;
            bool flag = false;
            string text = "";
            bool flag2 = false;
            bool flag3 = false;
            bool flag4 = false;
            bool flag5 = false;
            bool flag6 = false;
            DataTable dataTable = new DataTable();
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(connectionString))
                {
                    sqlConnection.Open();
                    string text2 = DateTime.Now.ToString();
                    string commandText = "SELECT LastModifiedDate FROM SRecruit where recruitid =" + RecruitID;
                    text = DBBase.ExecuteScalar(connectionString, commandText).ToString();
                    if (text != "")
                    {
                        try
                        {
                            using SqlCommand sqlCommand = new SqlCommand("SELECT Top(1) IsFirstFit FROM sRecruitDressPFCMaster WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag2 = Convert.ToBoolean(sqlCommand.ExecuteScalar());
                        }
                        catch
                        {
                            flag2 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand2 = new SqlCommand("SELECT Top 1 IsSecondFit FROM sRecruitDressPFCMaster WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag5 = Convert.ToBoolean(sqlCommand2.ExecuteScalar());
                        }
                        catch
                        {
                            flag5 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand3 = new SqlCommand("SELECT Top 1 IsThirdFit FROM sRecruitDressPFCMaster WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag6 = Convert.ToBoolean(sqlCommand3.ExecuteScalar());
                        }
                        catch
                        {
                            flag6 = false;
                        }
                        try
                        {
                            using SqlCommand sqlCommand4 = new SqlCommand("SELECT Top 1 IsFourthFit FROM sRecruitDressPFCMaster WHERE RecruitID =" + RecruitID + "  Order by DateCreated Desc", sqlConnection);
                            flag3 = Convert.ToBoolean(sqlCommand4.ExecuteScalar());
                        }
                        catch
                        {
                            flag3 = false;
                        }
                    }
                    foreach (KeyValuePair<string, string> item in dic)
                    {
                        SqlDataAdapter sqlDataAdapter = null;
                        string key = item.Key;
                        StringBuilder stringBuilder = new StringBuilder();
                        stringBuilder.AppendFormat("SELECT RecruitID,SchoolID,SessionApproved,IsMeasured,FileID,RecruitName,COMPONENT,");
                        stringBuilder.AppendFormat("SSN,PlatoonNumber,Rank,Gender from srecruit WHERE recruitid ={0}", RecruitID);
                        sqlDataAdapter = new SqlDataAdapter(stringBuilder.ToString(), sqlConnection);
                        sqlDataAdapter.Fill(dataTable);
                        flag = Convert.ToBoolean(dataTable.Rows[0]["SessionApproved"]);
                        flag4 = Convert.ToBoolean(dataTable.Rows[0]["IsMeasured"]);
                        string[] array = item.Value.Split(',');
                        int num2 = Convert.ToInt32(array[0]);
                        int num3 = Convert.ToInt32(array[1]);
                        int num4 = 0;
                        using (SqlCommand sqlCommand5 = new SqlCommand("SELECT RecruitDressPFCID FROM sRecruitDressPFCMaster WHERE IsSyncedUp=0 AND RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                        {
                            try
                            {
                                num4 = Convert.ToInt32(sqlCommand5.ExecuteScalar());
                            }
                            catch
                            {
                            }
                        }
                        if (text == "" && !flag && !flag4)
                        {
                            using (SqlCommand sqlCommand6 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + 1 + ",0,0,0,0," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                            {
                                result = sqlCommand6.ExecuteNonQuery();
                            }
                            using SqlCommand sqlCommand7 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 1,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=0  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                            num = sqlCommand7.ExecuteNonQuery();
                        }
                        else if (flag2 && !flag3 && !flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                if (num4 > 0)
                                {
                                    using (SqlCommand sqlCommand8 = new SqlCommand("UPDATE sRecruitDressPFCMaster SET Count=" + num2 + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                    {
                                        result = sqlCommand8.ExecuteNonQuery();
                                    }
                                    continue;
                                }
                                using SqlCommand sqlCommand9 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                                result = sqlCommand9.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand10 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + 0 + "," + 1 + "," + 0 + ",0,0, " + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                                {
                                    result = sqlCommand10.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand11 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=1,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=0  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand11.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && flag3 && !flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                if (num4 > 0)
                                {
                                    using (SqlCommand sqlCommand12 = new SqlCommand("UPDATE sRecruitDressPFCMaster SET Count=" + num2 + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                    {
                                        result = sqlCommand12.ExecuteNonQuery();
                                    }
                                    continue;
                                }
                                using SqlCommand sqlCommand13 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                                result = sqlCommand13.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand14 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + 0 + "," + 0 + "," + 1 + ",0,0," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                                {
                                    result = sqlCommand14.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand15 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=1  WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand15.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && !flag3 && flag5 && !flag6)
                        {
                            if (!flag)
                            {
                                if (num4 > 0)
                                {
                                    using (SqlCommand sqlCommand16 = new SqlCommand("UPDATE sRecruitDressPFCMaster SET Count=" + num2 + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                    {
                                        result = sqlCommand16.ExecuteNonQuery();
                                    }
                                    continue;
                                }
                                using SqlCommand sqlCommand17 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                                result = sqlCommand17.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand18 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + 0 + "," + 0 + "," + 0 + ",1,0," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                                {
                                    result = sqlCommand18.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand19 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=1,IsFourthFit=0,IsSubsequentFit=0 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand19.ExecuteNonQuery();
                            }
                        }
                        else if (!flag2 && !flag3 && !flag5 && flag6)
                        {
                            if (!flag)
                            {
                                if (num4 > 0)
                                {
                                    using (SqlCommand sqlCommand20 = new SqlCommand("UPDATE sRecruitDressPFCMaster SET Count=" + num2 + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                    {
                                        result = sqlCommand20.ExecuteNonQuery();
                                    }
                                    continue;
                                }
                                using SqlCommand sqlCommand21 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                                result = sqlCommand21.ExecuteNonQuery();
                            }
                            else
                            {
                                using (SqlCommand sqlCommand22 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + 0 + "," + 0 + "," + 0 + ",0,1," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                                {
                                    result = sqlCommand22.ExecuteNonQuery();
                                }
                                using SqlCommand sqlCommand23 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=1,IsSubsequentFit=0 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                                num = sqlCommand23.ExecuteNonQuery();
                            }
                        }
                        else if (!flag)
                        {
                            if (num4 > 0)
                            {
                                using (SqlCommand sqlCommand24 = new SqlCommand("UPDATE sRecruitDressPFCMaster SET Count=" + num2 + " WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID + " AND DressID=" + num3, sqlConnection))
                                {
                                    result = sqlCommand24.ExecuteNonQuery();
                                }
                                continue;
                            }
                            using SqlCommand sqlCommand25 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + ((!(text == "")) ? 1 : 0) + "," + (flag2 ? 1 : 0) + "," + (flag3 ? 1 : 0) + "," + (flag5 ? 1 : 0) + "," + (flag6 ? 1 : 0) + "," + tailorID + "," + BoardmanID + ",0)", sqlConnection);
                            result = sqlCommand25.ExecuteNonQuery();
                        }
                        else
                        {
                            using (SqlCommand sqlCommand26 = new SqlCommand("INSERT INTO sRecruitDressPFCMaster(RecruitID,SchoolID,DressID,Count,DateCreated,IsFirstFit,IsSecondFit,SubsequentFit,IsThirdFit,IsFourthfit,TailorID,BoardmanID,ServerRecruitDressPFCID) VALUES(" + RecruitID + "," + SchoolID + "," + num3 + "," + num2 + ",'" + text2 + "'," + 0 + ",0,1,0,0," + tailorID + "," + BoardmanID + ",0)", sqlConnection))
                            {
                                result = sqlCommand26.ExecuteNonQuery();
                            }
                            using SqlCommand sqlCommand27 = new SqlCommand("UPDATE SRecruit set IsFirstFit = 0,IsSecondFit=0,IsThirdFit=0,IsFourthFit=0,IsSubsequentFit=1 WHERE RecruitID = " + RecruitID + " AND SchoolID=" + SchoolID, sqlConnection);
                            num = sqlCommand27.ExecuteNonQuery();
                        }
                    }
                    using (SqlCommand sqlCommand28 = new SqlCommand("UPDATE SRecruit set IsSyncedUp = 0,SessionApproved =0 ,SonabendApproved = 0,Verified=0 WHERE RecruitID =" + RecruitID, sqlConnection))
                    {
                        result = sqlCommand28.ExecuteNonQuery();
                    }
                    int num5 = Convert.ToInt32((dataTable.Rows[0]["SchoolID"].ToString() != "") ? dataTable.Rows[0]["SchoolID"] : ((object)0));
                    int num6 = Convert.ToInt32((dataTable.Rows[0]["FileID"].ToString() != "") ? dataTable.Rows[0]["FileID"] : ((object)0));
                    string text3 = dataTable.Rows[0]["RecruitName"].ToString();
                    int num7 = ((dataTable.Rows[0]["COMPONENT"].ToString() == "True") ? 1 : 0);
                    string text4 = ((dataTable.Rows[0]["SSN"].ToString() == "") ? null : dataTable.Rows[0]["SSN"].ToString());
                    string text5 = ((dataTable.Rows[0]["PlatoonNumber"].ToString() == "") ? null : dataTable.Rows[0]["PlatoonNumber"].ToString());
                    string text6 = ((dataTable.Rows[0]["Rank"].ToString() == "") ? null : dataTable.Rows[0]["Rank"].ToString());
                    string text7 = ((dataTable.Rows[0]["Gender"].ToString() == "") ? "M" : dataTable.Rows[0]["Gender"].ToString());
                    using (SqlCommand sqlCommand29 = new SqlCommand("UPDATE SRecruit set Note = '" + Notes + "' WHERE RecruitID =" + RecruitID, sqlConnection))
                    {
                        result = sqlCommand29.ExecuteNonQuery();
                    }
                    sqlConnection.Close();
                }
                return result;
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }

        public static void CopyRecruitData(string connectionString, DataTable dt)
        {
            int num = 0;
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            try
            {
                string text = ConfigurationManager.AppSettings["SSN"];
                string text2 = ConfigurationManager.AppSettings["LASTNAME"];
                string text3 = ConfigurationManager.AppSettings["FIRSTNAME"];
                string text4 = ConfigurationManager.AppSettings["Platoon"];
                string text5 = ConfigurationManager.AppSettings["COMPONENT"];
                string text6 = ConfigurationManager.AppSettings["RANK"];
                string text7 = ConfigurationManager.AppSettings["Gender"];
                sqlConnection.Open();
                int num2 = 0;
                foreach (DataRow row in dt.Rows)
                {
                    int num3 = Convert.ToInt32((row["SchoolID"].ToString() != "") ? row["SchoolID"] : ((object)0));
                    int num4 = Convert.ToInt32((row["FileID"].ToString() != "") ? row["FileID"] : ((object)0));
                    string text8 = row["RecruitName"].ToString().Replace("'", "''");
                    int num5 = ((row["COMPONENT"].ToString().Replace("'", "''") == "True") ? 1 : 0);
                    string text9 = ((row["SSN"].ToString().Replace("'", "''") == "") ? null : row["SSN"].ToString().Replace("'", "''"));
                    string text10 = ((row["PlatoonNumber"].ToString().Replace("'", "''") == "") ? null : row["PlatoonNumber"].ToString().Replace("'", "''"));
                    string text11 = ((row["Rank"].ToString().Replace("'", "''") == "") ? null : row["Rank"].ToString().Replace("'", "''"));
                    string text12 = ((row["Gender"].ToString().Replace("'", "''") == "") ? "M" : row["Gender"].ToString().Replace("'", "''"));
                    string commandText = $"SELECT recruitID,SchoolID,ServerRecruitID FROM SRecruit Where RecruitName='{text8}' AND SSN ='{text9}' AND PlatoonNumber ='{text10}' AND SchoolID ={num3}";
                    DataTable dataTable = DBBase.ExecuteDTDataAdapter(sqlConnection, commandText);
                    int num6 = ((row["Verified"].ToString() == "True") ? 1 : 0);
                    int num7 = ((row["SessionApproved"].ToString() == "True") ? 1 : 0);
                    int num8 = ((row["SonabendApproved"].ToString() == "True") ? 1 : 0);
                    bool flag = true;
                    int num9 = 0;
                    int num10 = 0;
                    int num11 = 0;
                    int num12 = 0;
                    int num13 = 0;
                    try
                    {
                        num9 = ((row["IsFirstFit"].ToString() == "True") ? 1 : 0);
                        num10 = ((row["IsSecondFit"].ToString() == "True") ? 1 : 0);
                        num11 = ((row["IsThirdFit"].ToString() == "True") ? 1 : 0);
                        num12 = ((row["IsFourthFit"].ToString() == "True") ? 1 : 0);
                        num13 = ((row["IsSubsequentFit"].ToString() == "True") ? 1 : 0);
                    }
                    catch
                    {
                        flag = false;
                    }
                    string text13 = row["LastModifiedDate"].ToString();
                    StringBuilder stringBuilder = new StringBuilder();
                    if (dataTable.Rows.Count > 0)
                    {
                        string text14 = dataTable.Rows[0]["ServerRecruitID"].ToString();
                        stringBuilder.Append("UPDATE SRecruit SET Verified =" + num6 + ",SessionApproved = " + num7 + ", ");
                        if (text13 != "")
                        {
                            stringBuilder.Append("LastModifiedDate = '" + text13 + "', ");
                            if (text14 != "")
                            {
                                stringBuilder.Append("IsSyncedUp = 1, ");
                            }
                        }
                        stringBuilder.Append(string.Concat("component =", num5, ", UploadDate ='", row["UploadDate"], "', SonabendApproved=", num8));
                        if (flag)
                        {
                            stringBuilder.Append(",IsFirstFit =" + num9 + ", IsSecondFit =" + num10 + ", IsThirdFit=" + num11 + ", isFourthFit=" + num12 + ", IsSubsequentFit=" + num13);
                        }
                        if (text14 == "")
                        {
                            stringBuilder.Append(", ServerRecruitID=" + Convert.ToInt32(row["RecruitID"]) + " ");
                            stringBuilder.Append("WHERE RecruitName='" + text8 + "' AND SSN ='" + text9 + "' AND PlatoonNumber ='" + text10 + "'");
                        }
                        else
                        {
                            stringBuilder.Append(" WHERE ServerRecruitID=" + Convert.ToInt32(row["RecruitID"]) + " AND SchoolID =" + num3);
                        }
                        num = DBBase.ExecuteNonQuery(sqlConnection, stringBuilder.ToString());
                    }
                    else
                    {
                        stringBuilder.Append("INSERT INTO SRecruit(SchoolID,FileID,RecruitName,SSN,PlatoonNumber,UploadDate,Note,Component,Rank,");
                        stringBuilder.Append("Gender,ServerRecruitID,LastModifiedDate,Verified,SessionApproved,SonabendApproved,IsMeasured,IsSyncedUp) ");
                        stringBuilder.Append("VALUES(" + num3 + "," + num4 + ",'" + text8 + "','" + text9 + "','" + text10 + "',");
                        stringBuilder.Append(string.Concat("'", row["UploadDate"], "','',", num5, ",'", text11, "','", text12, "',", Convert.ToInt32(row["RecruitID"])));
                        stringBuilder.Append(((text13 == "") ? ",NULL" : (",'" + text13 + "'")) + "," + num6 + "," + num7 + ",");
                        stringBuilder.Append(num8 + "," + ((text13 != "") ? "1" : "0") + "," + ((text13 != "") ? "1" : "0") + ")");
                        num = DBBase.ExecuteNonQuery(sqlConnection, stringBuilder.ToString());
                    }
                    num2++;
                }
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
            finally
            {
                try
                {
                    sqlConnection.Close();
                    sqlConnection = null;
                }
                catch
                {
                }
            }
        }

        public static int InsUpdSyncDownHistory(string ConnectionString, long id, DateTime syncdownDate, int status)
        {
            try
            {
                SqlParameter[] sparams = new SqlParameter[3]
                {
                new SqlParameter("@Id", id),
                new SqlParameter("@Syncdowndate", syncdownDate),
                new SqlParameter("@status", status)
                };
                return DBBase.ExecuteSP_DML(ConnectionString, "InsUpdSyncDownHistory", sparams);
            }
            catch (Exception ex)
            {
                FileLogger.WriteEntry(ex.Message + " " + ex.StackTrace);
                throw ex;
            }
        }
    }
}