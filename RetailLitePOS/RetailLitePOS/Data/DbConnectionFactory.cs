using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace RetailLitePOS.Data
{
    public static class DbConnectionFactory
    {
        public static SqlConnection Create()
        {
            return new SqlConnection(
                "Server=(localdb)\\MSSQLLocalDB;" +
                "Database=RetailLitePOS;" +
                "Trusted_Connection=True;");
        }
    }
}
