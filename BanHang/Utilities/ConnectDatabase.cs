using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanHang.Utilities
{
    public class ConnectDatabase
    {
        private readonly string connect = "Data Source=DESKTOP-FGU7CCM;Initial Catalog=ProjectPOS;Integrated Security=True;";
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connect);
        }
    }
}
