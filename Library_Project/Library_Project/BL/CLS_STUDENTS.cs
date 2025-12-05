using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Library_Project.BL
{
    class CLS_STUDENTS
    {
        DAL.cls_DAL DAL = new Library_Project.DAL.cls_DAL();
        //Function to load Books data.
        public DataTable Load()
        {
            SqlParameter[] pr = null;
            DataTable dt = new DataTable();
            dt = DAL.read("PR_LOADSTUDENTS", pr);
            return dt;
        }


        //Function to Insert Students data.
        public void Insert(string Name, string SLocation, string Phone, string Schhool)
        {
            SqlParameter[] pr = new SqlParameter[4];

            // parameter 1 for parameter define in store procedure
            // parameter 2 for CAT name
            pr[0] = new SqlParameter("NAME", Name);
            pr[1] = new SqlParameter("SLOCATION", SLocation);
            pr[2] = new SqlParameter("PHONE", Phone);
            pr[3] = new SqlParameter("SCHOOL", Schhool);

            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_INSERTSTUDENT", pr);
            DAL.close();
        }

        // UPDATE Students DATA
        public void update(int ID, string Name, string SLocation, string Phone, string School)
        {
            SqlParameter[] pr = new SqlParameter[5];

            // parameter 1 for parameter define in store procedure
            // parameter 2 for CAT name
            pr[0] = new SqlParameter("NAME", Name);
            pr[1] = new SqlParameter("SLOCATION", SLocation);
            pr[2] = new SqlParameter("PHONE", Phone);
            pr[3] = new SqlParameter("SCHOOL", School);
            pr[4] = new SqlParameter("ID", ID);

            DAL.open();
            //pr_addcat is store procedure name
            DAL.Excute("PR_EDITSTUDENT", pr);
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
            DAL.Excute("PR_DELETESTUDENT", pr);
            DAL.close();
        }
    }
}
