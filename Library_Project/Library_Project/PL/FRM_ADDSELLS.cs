using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Project.PL
{
    public partial class FRM_ADDSELLS : Form
    {
        public int ID;
        public FRM_ADDSELLS()
        {
            InitializeComponent();
        }

        private void bunifuBtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        

       

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (txtPrice.Text == "")
            {
                PL.FRM_ErrorInsrt FERROR = new FRM_ErrorInsrt();
                FERROR.Show();
            }
            else
            {
                if (ID == 0)
                {
                    // Add
                    BL.CLS_SELLS BLSELL = new BL.CLS_SELLS();
                    BLSELL.Insert(DGV2.CurrentRow.Cells[1].Value.ToString(), DGV1.CurrentRow.Cells[1].Value.ToString(),txtPrice.Text);
                    PL.FRM_DADD Fadd = new FRM_DADD();
                    Fadd.Show();
                    this.Close();
                }
                else
                {
                    //Edit

                    BL.CLS_SELLS BLSELL = new BL.CLS_SELLS();
                    BLSELL.Update(DGV2.CurrentRow.Cells[1].Value.ToString(), DGV1.CurrentRow.Cells[1].Value.ToString(), txtPrice.Text, ID);
                    PL.FRM_DEDIT Fedit = new FRM_DEDIT();
                    Fedit.Show();
                    this.Close();

                }
            }
        }

        private void FRM_ADDSELLS_Load(object sender, EventArgs e)
        {
            BL.CLS_SELLS BLSELL = new BL.CLS_SELLS();

            // Load Books
            DataTable dt1 = new DataTable();
            dt1 = BLSELL.LoadBooks();
            DGV1.DataSource = dt1;
            DGV1.Columns[0].HeaderText = "التسلسل";
            DGV1.Columns[1].HeaderText = "اسم الكتاب";

            //Load Students
            DataTable dt2 = new DataTable();
            dt2 = BLSELL.LoadStudents();
            DGV2.DataSource = dt2;
            DGV2.Columns[0].HeaderText = "التسلسل";
            DGV2.Columns[1].HeaderText = "اسم المشتري";

        }
    }
}
