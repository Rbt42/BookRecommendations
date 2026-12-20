using System.Configuration;
using System.Data.SqlClient;

namespace BookRecommendations
{
    public static class Db
    {
        public static SqlConnection GetConnection()
        {
            string connStr = ConfigurationManager
                .ConnectionStrings["DefaultConnection"].ConnectionString;
            return new SqlConnection(connStr);
        }
    }
}