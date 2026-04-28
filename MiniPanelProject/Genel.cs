using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CimtasMiniPanelProjesi
{
    public static class Genel
    {
        private static string connStr = ConfigurationManager.ConnectionStrings["cnStr"].ConnectionString;

        // SP çalıştırma (INSERT, UPDATE vs.)
        public static string SP_Calistir(string spName, Dictionary<string, object> parametreler)
        {
            string spHata = "";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                foreach (var kvp in parametreler)
                    cmd.Parameters.AddWithValue(kvp.Key, kvp.Value ?? DBNull.Value);

                SqlParameter output = new SqlParameter("@PrintError", SqlDbType.NVarChar, 100)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(output);

                conn.Open();
                cmd.ExecuteNonQuery();

                spHata = output.Value?.ToString();
            }

            return spHata;
        }

        // SP çalıştırma (SELECT işlemleri için)
        public static DataTable SP_DataTable(string spName, Dictionary<string, object> parameters, out string spError)
        {
            spError = "";
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(spName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Parametreleri ekle
                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                    }

                    // Hata parametresi kontrol
                    if (!cmd.Parameters.Contains("@PrintError"))
                    {
                        SqlParameter errorParam = new SqlParameter("@PrintError", SqlDbType.NVarChar, 100)
                        {
                            Direction = ParameterDirection.Output
                        };
                        cmd.Parameters.Add(errorParam);
                    }

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    if (cmd.Parameters["@PrintError"].Value != DBNull.Value)
                        spError = cmd.Parameters["@PrintError"].Value.ToString();
                }
            }
            catch (Exception ex)
            {
                spError = ex.Message;
            }

            return dt;
        }

    }
}
