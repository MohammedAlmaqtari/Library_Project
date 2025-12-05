using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace Library_Project.DAL
{
    class cls_DAL
    {
        SqlConnection con = new SqlConnection();

        public cls_DAL()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\v11.0;AttachDbFilename=C:\Users\hicom\Documents\Visual Studio 2013\Projects\course14\Library_Project\Library_Project\DBLIBM.mdf;Integrated Security=True");
        }

        // Method to open sql connection
        public void open()
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }


        // Method to close sql connection
        public void close()
        {
            if (con.State == ConnectionState.Open)
            {
                con.Close();
            }
        }


        //Fun to read data
        public DataTable read(string store, SqlParameter[] pr)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = store;

            if (pr != null)
            {
                cmd.Parameters.AddRange(pr);
            }

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        // method excute to insert , edit, delete
        public void Excute(string store, SqlParameter[] pr)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = con;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = store;

            if (pr != null)
            {
                cmd.Parameters.AddRange(pr);
            }

            cmd.ExecuteNonQuery();
        }

    }
}
