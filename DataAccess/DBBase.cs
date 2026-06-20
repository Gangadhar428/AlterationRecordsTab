using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlterationRecords.DataAccess
{
    public sealed class DBBase
    {
        public static DataSet ExecuteDataAdapter(string connectionString, string commandText)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, sqlConnection);
                DataSet dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);
                sqlConnection.Close();
                return dataSet;
            }
        }

        public static DataTable ExecuteSP(string connectionString, string spName, SqlParameter[] sparams)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand(spName, sqlConnection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                if (sparams != null)
                {
                    foreach (SqlParameter sqlParameter in sparams)
                    {
                        if (sqlParameter.Direction == ParameterDirection.InputOutput && sqlParameter.Value == null)
                        {
                            sqlParameter.Value = DBNull.Value;
                        }
                        sqlCommand.Parameters.Add(sqlParameter);
                    }
                }
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                DataSet dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);
                sqlConnection.Close();
                if (dataSet != null && dataSet.Tables.Count > 0)
                {
                    return dataSet.Tables[0];
                }
            }
            return null;
        }

        public static DataSet ExecuteSP_DS(string connectionString, string spName, SqlParameter[] sparams)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand(spName, sqlConnection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                if (sparams != null)
                {
                    foreach (SqlParameter sqlParameter in sparams)
                    {
                        if (sqlParameter.Direction == ParameterDirection.InputOutput && sqlParameter.Value == null)
                        {
                            sqlParameter.Value = DBNull.Value;
                        }
                        sqlCommand.Parameters.Add(sqlParameter);
                    }
                }
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand);
                DataSet dataSet = new DataSet();
                sqlDataAdapter.Fill(dataSet);
                sqlConnection.Close();
                return dataSet;
            }
        }

        public static int ExecuteSP_DML(string connectionString, string spName, SqlParameter[] sparams)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand(spName, sqlConnection);
                sqlCommand.CommandType = CommandType.StoredProcedure;
                if (sparams != null)
                {
                    foreach (SqlParameter sqlParameter in sparams)
                    {
                        if (sqlParameter.Direction == ParameterDirection.InputOutput && sqlParameter.Value == null)
                        {
                            sqlParameter.Value = DBNull.Value;
                        }
                        sqlCommand.Parameters.Add(sqlParameter);
                    }
                }
                return sqlCommand.ExecuteNonQuery();
            }
        }

        public static DataTable ExecuteDTDataAdapter(string connectionString, string commandText)
        {
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, sqlConnection);
                DataTable dataTable = new DataTable();
                sqlDataAdapter.Fill(dataTable);
                sqlConnection.Close();
                return dataTable;
            }
        }

        public static SqlDataReader ExecuteReader(string connectionString, string commandText)
        {
            SqlDataReader result;
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand(commandText, sqlConnection);
                result = sqlCommand.ExecuteReader();
                sqlConnection.Close();
            }
            return result;
        }

        public static int ExecuteNonQuery(string connectionString, string commandText)
        {
            int result;
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand(commandText, sqlConnection);
                result = sqlCommand.ExecuteNonQuery();
                sqlConnection.Close();
            }
            return result;
        }

        public static object ExecuteScalar(string connectionString, string commandText)
        {
            object result;
            using (SqlConnection sqlConnection = new SqlConnection(connectionString))
            {
                sqlConnection.Open();
                SqlCommand sqlCommand = new SqlCommand(commandText, sqlConnection);
                result = sqlCommand.ExecuteScalar();
                sqlConnection.Close();
            }
            return result;
        }

        public static int ExecuteNonQuery(SqlConnection Connection, string commandText)
        {
            SqlCommand sqlCommand = new SqlCommand(commandText, Connection);
            return sqlCommand.ExecuteNonQuery();
        }

        public static object ExecuteScalar(SqlConnection conn, string commandText)
        {
            SqlCommand sqlCommand = new SqlCommand(commandText, conn);
            return sqlCommand.ExecuteScalar();
        }

        public static DataTable ExecuteDTDataAdapter(SqlConnection conn, string commandText)
        {
            SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(commandText, conn);
            DataTable dataTable = new DataTable();
            sqlDataAdapter.Fill(dataTable);
            return dataTable;
        }
    }
}