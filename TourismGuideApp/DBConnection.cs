
using System;
using MySql.Data.MySqlClient;

namespace TourismGuideApp.Database
{
    public class DBConnection
    {
        private static string connectionString =
            "Server=localhost;" +
            "Port=3306;" +
            "Database=tourism_guide_db;" +
            "Uid=root;" +
            "Pwd=;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                using (MySqlConnection con = GetConnection())
                {
                    con.Open();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
