using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Esemka_Store
{
    public static class DbHelper
    {
        static string _Server = "LAPTOP-LHQ0C56F\\SQLEXPRESS";
        static string _Database = "SMKScore";
        static string _Conn = "Data source = " + _Server + ";" + (_Database != "" ? "initial catalog = "+_Database+";" : _Database) + "integrated security = true;";
        static SqlConnection _conn;
        private static void InitDatabase ()
        {
            _conn = new SqlConnection(_Conn);
            _conn.Open ();
        }
        public static void ExecuteQuery (string query)
        {
            InitDatabase ();
            SqlCommand sqlCommand = _conn.CreateCommand();
            sqlCommand.CommandText = query;
            sqlCommand.ExecuteNonQuery();
        }
        public static DataTable GetDataByQuery (string query)
        {
            InitDatabase();
            DataTable result = new DataTable ();
            SqlDataAdapter adapter = new SqlDataAdapter (query, _conn);
            adapter.Fill (result);
            return result;
        }

    }

}
