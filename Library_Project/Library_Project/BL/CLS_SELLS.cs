using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
namespace Library_Project.BL
{
    class CLS_SELLS
    {

        DAL.cls_DAL DAL = new Library_Project.DAL.cls_DAL();
        //Function to load Books data.
        public DataTable Load()
        {
            SqlParameter[] pr = null;
            DataTable dt = new DataTable();
            dt = DAL.read("PR_LOADSELLS", pr);
            return dt;
        }


        public DataTable LoadBooks()
        {
            SqlParameter[] pr = null;
            DataTable dt = new DataTable();
            dt = DAL.read("PR_LOADBOOKSFORSELL", pr);
            return dt;
        }


        public DataTable LoadStudents()
        {
            SqlParameter[] pr = null;
            DataTable dt = new DataTable();
            dt = DAL.read("PR_LOADSTUDENTSFORSELL", pr);
            return dt;
        }

        //Function to Insert Books data.
        public void Insert(string SNAME, string BNAME, string PRICE)
        {
            SqlParameter[] pr = new SqlParameter[3];

            // parameter 1 for parameter define in store procedure
            // parameter 2 for CAT name
            pr[0] = new SqlParameter("SNAME", SNAME);
            pr[1] = new SqlParameter("BNAME", BNAME);
            pr[2] = new SqlParameter("PRICE", PRICE);
           

            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_INSERTSELLS", pr);
            DAL.close();
        }


        public void Update(string SNAME, string BNAME, string PRICE , int ID)
        {
            SqlParameter[] pr = new SqlParameter[4];

            // parameter 1 for parameter define in store procedure
            // parameter 2 for CAT name
            pr[0] = new SqlParameter("SNAME", SNAME);
            pr[1] = new SqlParameter("BNAME", BNAME);
            pr[2] = new SqlParameter("PRICE", PRICE);
            pr[3] = new SqlParameter("ID", ID);


            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_UPDATESELLS", pr);
            DAL.close();
        }


    }
}
