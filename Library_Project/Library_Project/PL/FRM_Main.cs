using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library_Project.DAL;
using System.Data;
using System.Data.SqlClient;

namespace Library_Project.PL
{
    public partial class FRM_Main : Form
    {
        string State;
        int ID;

        //var for CAT
        BL.CLS_CAT BLCAT = new BL.CLS_CAT();

        //Object fro class CLS_BOOKS
        BL.CLS_BOOKS BLBOOKS = new BL.CLS_BOOKS();

        //Object fro class CLS_STUDENTS
        BL.CLS_STUDENTS BLSTUDENTS = new BL.CLS_STUDENTS();


        //Object fro class CLS_SELLS
        BL.CLS_SELLS BLSELLS = new BL.CLS_SELLS();
        public FRM_Main()
        {
            InitializeComponent();
        }

        private void P_Main_Paint(object sender, PaintEventArgs e)
        {

        }

        
        private void bunifuBtnExit_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void bunifuBtnMin_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void bunifuBtnMax_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
            {
                this.WindowState = FormWindowState.Maximized;
            }
            else
            {
                this.WindowState = FormWindowState.Normal;
            }
        }

        private void bunifuBtnColapse_Click(object sender, EventArgs e)
        {
            if(P_MB.Size.Width == 175)
            {
                P_MB.Width = 50;
                btnMainList.RightToLeft = RightToLeft.Yes;
                btnBooksList.RightToLeft = RightToLeft.Yes;
                btnStudentsList.RightToLeft = RightToLeft.Yes;
                btnSellsList.RightToLeft = RightToLeft.Yes;
                
                btnCategories.RightToLeft = RightToLeft.Yes;
            }
            else
            {
                P_MB.Width = 175;
                btnMainList.RightToLeft = RightToLeft.No;
                btnBooksList.RightToLeft = RightToLeft.No;
                btnStudentsList.RightToLeft = RightToLeft.No;
                btnSellsList.RightToLeft = RightToLeft.No;
               
                btnCategories.RightToLeft = RightToLeft.No;                                                       
            }
        }


        private void btnCategories_Click(object sender, EventArgs e)
        {
            P_Home.Visible = false;
            P_Main.Visible = true;
            btnDelete_In_P_Main.Visible = true;
            State = "CAT";
            lb_Title.Text = "الاصناف";

            // Load Data
            try
            {
                DataTable dt = new DataTable();
                dt = BLCAT.Load();
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم الصنف";
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }



        }

        private void FRM_Main_Load(object sender, EventArgs e)
        {
            P_Home.Visible = true;
            P_Main.Visible = false;
            lb_Title.Text = "الرئيسية";
        }

        private void btnAdd_In_P_Main_Click(object sender, EventArgs e)
        {
            //ADD CAT
            if(State == "CAT")
            {
               PL.FRM_ADDCAT FCAT = new FRM_ADDCAT();
               FCAT.btnAddCAT.ButtonText = "اضافة";
               FCAT.ID = 0;
               bunifuTransition1.ShowSync(FCAT);
               
            }

            //ADD Book
            if (State == "BOOKS")
            {
                PL.FRM_ADDBOOKS FBooks = new FRM_ADDBOOKS();
                FBooks.btnAddBook.ButtonText = "اضافة";
                FBooks.ID = 0;
                bunifuTransition1.ShowSync(FBooks);
                
            }

            //ADD Student
            if (State == "STUDENTS")
            {
                PL.FRM_ADDSTUDENTS FStudents = new FRM_ADDSTUDENTS();
                FStudents.btnAddStudent.ButtonText = "اضافة";
                FStudents.ID = 0;
                bunifuTransition1.ShowSync(FStudents);

            }


            //ADD SELL
            if (State == "SELLS")
            {
                PL.FRM_ADDSELLS FStudents = new FRM_ADDSELLS();
                FStudents.btnAddSells.ButtonText = "اضافة";
                FStudents.ID = 0;
                bunifuTransition1.ShowSync(FStudents);

            }
        }


        // Event for refresh data if changed in database when insert, update, delete
        private void FRM_Main_Activated(object sender, EventArgs e)
        {

            //// COUNTS of BOOKS
            DataTable dtBooks = new DataTable();
            dtBooks = BLBOOKS.Load();
            lbBooks.Text = dtBooks.Rows.Count.ToString();


            //// COUNTS of CAT
            DataTable dtCAT = new DataTable();
            dtCAT = BLCAT.Load();
            lbCAT.Text = dtCAT.Rows.Count.ToString();


            //// COUNTS of Students
            DataTable dtSTU = new DataTable();
            dtSTU = BLSTUDENTS.Load();
            lbSudents.Text = dtSTU.Rows.Count.ToString();


            //// COUNTS of SELLS
            DataTable dtSells = new DataTable();
            dtSells = BLSELLS.Load();
            lbSells.Text = dtSells.Rows.Count.ToString();



            //refresh data if changed in database when insert, update, delete in CAT
            if(State == "CAT")
            {
                // Load Data
                try
                {
                    DataTable dt = new DataTable();
                    dt = BLCAT.Load();
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "اسم الصنف";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }

            //refresh data if changed in database when insert, update, delete in BOOKS
            else if (State == "BOOKS")
                {
                
                P_Home.Visible = false;
                P_Main.Visible = true;
                State = "BOOKS";
                lb_Title.Text = "الكتب";

                // Load Data
                try
                {
                    DataTable dt = new DataTable();
                    dt = BLBOOKS.Load();
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "اسم الكتاب";
                    dataGridView1.Columns[2].HeaderText = "المؤلف";
                    dataGridView1.Columns[3].HeaderText = "التصنيف";
                    dataGridView1.Columns[4].HeaderText = "السعر";
                
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }


                  //refresh data if changed in database when insert, update, delete in STUDENTS

            else if(State == "STUDENTS")
            {
                P_Home.Visible = false;
                P_Main.Visible = true;
                State = "STUDENTS";
                lb_Title.Text = "الطلاب";

                // Load Data
                try
                {
                    DataTable dt = new DataTable();
                    dt = BLSTUDENTS.Load();
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "اسم الطالب";
                    dataGridView1.Columns[2].HeaderText = "موقع الطالب";
                    dataGridView1.Columns[3].HeaderText = "الهاتف";
                    dataGridView1.Columns[4].HeaderText = "المدرسة";


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
                


                //refresh data if changed in database when insert, update, delete in STUDENTS
            else if(State == "SELLS")
            {

                P_Home.Visible = false;
                P_Main.Visible = true;
                State = "SELLS";
                lb_Title.Text = "البيع";

                // Load Data
                try
                {
                    DataTable dt = new DataTable();
                    dt = BLSELLS.Load();
                    dataGridView1.DataSource = dt;
                    dataGridView1.Columns[0].HeaderText = "التسلسل";
                    dataGridView1.Columns[1].HeaderText = "اسم المشتري";
                    dataGridView1.Columns[2].HeaderText = "اسم الكتاب";
                    dataGridView1.Columns[3].HeaderText = "السعر";


                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnUpdate_In_P_Main_Click(object sender, EventArgs e)
        {
            //EDIT CAT
            if (State == "CAT")
            {
                PL.FRM_ADDCAT FCAT = new FRM_ADDCAT();
                FCAT.btnAddCAT.ButtonText = "تعديل";
                FCAT.txtCATName.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[1].Value);
                FCAT.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                bunifuTransition1.ShowSync(FCAT);
                FCAT.Show();
            }

            //EDIT CAT
            else if (State == "BOOKS")
            {
                PL.FRM_ADDBOOKS FBooks = new FRM_ADDBOOKS();
                FBooks.btnAddBook.ButtonText = "تعديل";
                FBooks.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                FBooks.txtBookName.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[1].Value);
                FBooks.txtAuthorName.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[2].Value);
                FBooks.CB_BooksCAT.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[3].Value);
                FBooks.txtBookPrice.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[4].Value);
                FBooks.txtBookLanguage.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[5].Value);

                bunifuTransition1.ShowSync(FBooks);
                
            }


            //EDIT CAT
            else if (State == "STUDENTS")
            {
                PL.FRM_ADDSTUDENTS FStudents = new FRM_ADDSTUDENTS();
                FStudents.btnAddStudent.ButtonText = "تعديل";
                FStudents.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);
                FStudents.txtٍStudentName.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[1].Value);
                FStudents.txtStudentLocation.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[2].Value);
                FStudents.txtStudentPhone.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[3].Value);
                FStudents.txtSchoolName.Text = Convert.ToString(dataGridView1.CurrentRow.Cells[4].Value);


                bunifuTransition1.ShowSync(FStudents);

            }


              //EDIT SELLS
            else if (State == "SELLS")
            {
                PL.FRM_ADDSELLS FSELLS = new FRM_ADDSELLS();
                FSELLS.btnAddSells.ButtonText = "تعديل";
                FSELLS.ID = Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value);

                bunifuTransition1.ShowSync(FSELLS);

            }


        }

        private void btnDelete_In_P_Main_Click(object sender, EventArgs e)
        {
            //DELETE CAT
            if (State == "CAT")
            {
                //dataGridView1.CurrentRow.Cells[0].Value represent an ID
                BLCAT.Delete(Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value));

                MessageBox.Show("تم الحذف بنجاح");
            }

            //DELETE Book
            else if (State == "BOOKS")
            {
                //dataGridView1.CurrentRow.Cells[0].Value represent an ID
                BLBOOKS.Delete(Convert.ToInt16(dataGridView1.CurrentRow.Cells[0].Value));

                MessageBox.Show("تم الحذف بنجاح");
            }

        }

        private void btnBooksList_Click(object sender, EventArgs e)
        {
            P_Home.Visible = false;
            P_Main.Visible = true;
            btnDelete_In_P_Main.Visible = true;
            State = "BOOKS";
            lb_Title.Text = "الكتب";

            // Load Data
            try
            {
                DataTable dt = new DataTable();
                dt = BLBOOKS.Load();
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم الكتاب";
                dataGridView1.Columns[2].HeaderText = "المؤلف";
                dataGridView1.Columns[3].HeaderText = "التصنيف";
                dataGridView1.Columns[4].HeaderText = "السعر";
                dataGridView1.Columns[5].HeaderText = "اللغة";

                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnStudentsList_Click(object sender, EventArgs e)
        {
            P_Home.Visible = false;
            P_Main.Visible = true;
            btnDelete_In_P_Main.Visible = true;
            State = "STUDENTS";
            lb_Title.Text = "الطلاب";

            // Load Data
            try
            {
                DataTable dt = new DataTable();
                dt = BLSTUDENTS.Load();
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم الطالب";
                dataGridView1.Columns[2].HeaderText = "موقع الطالب";
                dataGridView1.Columns[3].HeaderText = "الهاتف";
                dataGridView1.Columns[4].HeaderText = "المدرسة";


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnSellsList_Click(object sender, EventArgs e)
        {
            P_Home.Visible = false;
            P_Main.Visible = true;
            btnDelete_In_P_Main.Visible = false;
            State = "SELLS";
            lb_Title.Text = "البيع";

            // Load Data
            try
            {
                DataTable dt = new DataTable();
                dt = BLSELLS.Load();
                dataGridView1.DataSource = dt;
                dataGridView1.Columns[0].HeaderText = "التسلسل";
                dataGridView1.Columns[1].HeaderText = "اسم المشتري";
                dataGridView1.Columns[2].HeaderText = "اسم الكتاب";
                dataGridView1.Columns[3].HeaderText = "السعر";


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMainList_Click(object sender, EventArgs e)
        {
            P_Home.Visible = true;
            P_Main.Visible = false;
            lb_Title.Text = "الرئيسية";
        }

       

        

       
    }
}
