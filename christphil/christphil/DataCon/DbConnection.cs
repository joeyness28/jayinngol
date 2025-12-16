using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace christphil.DataCon
{
    public class DbConnection
    {
        private string connectionString =
            "server=localhost;database=barangay_db;username=root;password=2005;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}