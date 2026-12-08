using System.Data.SqlClient;

namespace ППМ
{
    public static class Db
    {
        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(AppConstants.ConnectionString);
        }
    }
}
