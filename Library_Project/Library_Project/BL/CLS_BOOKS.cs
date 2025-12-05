using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Library_Project.BL
{
    class CLS_BOOKS
    {
        DAL.cls_DAL DAL = new Library_Project.DAL.cls_DAL();
        //Function to load Books data.
        public DataTable Load()
        {
            SqlParameter[] pr = null;
            DataTable dt = new DataTable();
            dt = DAL.read("PR_LOADBOOKS", pr);
            return dt;
        }

        public DataTable LoadDataToCombo()
        {
            SqlParameter[] pr = null;
            DataTable dt = new DataTable();
            dt = DAL.read("PR_LOADCAT_TOComboBox", pr);
            return dt;
        }


        //Function to Insert Books data.
        public void Insert(string TITLE, string AUTHOR, string CAT, string PRICE, string BLANGUAGE)
        {
            SqlParameter[] pr = new SqlParameter[5];

            // parameter 1 for parameter define in store procedure
            // parameter 2 for CAT name
            pr[0] = new SqlParameter("TITLE", TITLE);
            pr[1] = new SqlParameter("AUTHOR", AUTHOR);
            pr[2] = new SqlParameter("CAT", CAT);
            pr[3] = new SqlParameter("PRICE", PRICE);
            pr[4] = new SqlParameter("BLANGUAGE", BLANGUAGE);

            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_INSERTBOOKS", pr);
            DAL.close();
        }

        
        // UPDATE Book DATA
        public void update(int ID, string TITLE, string AUTHOR, string CAT, string PRICE, string BLANGUAGE)
        {
            SqlParameter[] pr = new SqlParameter[6];

            // parameter 1 for parameter define in store procedure
            // parameter 2 for CAT name
            pr[0] = new SqlParameter("TITLE", TITLE);
            pr[1] = new SqlParameter("AUTHOR", AUTHOR);
            pr[2] = new SqlParameter("CAT", CAT);
            pr[3] = new SqlParameter("PRICE", PRICE);
            pr[4] = new SqlParameter("BLANGUAGE", BLANGUAGE);
            pr[5] = new SqlParameter("ID", ID);

            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_EDITBOOK", pr);
            DAL.close();
        }

        //Delete Books data
        public void Delete(int ID)
        {
            SqlParameter[] pr = new SqlParameter[1];

            // parameter 1 for parameter define in store procedure
            // parameter 2 for CAT name
            pr[0] = new SqlParameter("ID", ID);

            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_DELETEBOOKS", pr);
            DAL.close();
        }
        
    }
}
