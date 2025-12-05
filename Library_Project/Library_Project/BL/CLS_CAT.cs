using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace Library_Project.BL
{
    class CLS_CAT
    {
        DAL.cls_DAL DAL = new Library_Project.DAL.cls_DAL();

        //Function to load CAT data.
        public DataTable Load()
        {
            SqlParameter[] pr = null;
            DataTable dt = new DataTable();
            dt = DAL.read("PR_LOADCAT", pr);
            return dt;
        }

        public void Insert(string CAT_NAME)
        {
            SqlParameter[] pr = new SqlParameter[1];

            // parameter 1 for parameter define in store procedure
             // parameter 1 for CAT name
            pr[0] = new SqlParameter("CAT_NAME", CAT_NAME);

            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_ADDCAT", pr);
            DAL.close();
        }


        // UPDATE CAT DATA
        public void update(string CAT_NAME, int ID)
        {
            SqlParameter[] pr = new SqlParameter[2];

            // parameter 1 for parameter define in store procedure
            // parameter 2 for CAT name
            pr[0] = new SqlParameter("CAT_NAME", CAT_NAME);
            pr[1] = new SqlParameter("ID",ID);

            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_EDITCAT", pr);
            DAL.close();
        }

        //Delete CAT data
        public void Delete(int ID)
        {
            SqlParameter[] pr = new SqlParameter[1];

            // parameter 1 for parameter define in store procedure
            // parameter 2 for CAT name
            pr[0] = new SqlParameter("ID", ID);

            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_DELETECAT", pr);
            DAL.close();
        }
    }
}
