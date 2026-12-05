using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
