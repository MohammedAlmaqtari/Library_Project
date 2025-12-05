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
    public partial class FRM_ADDSTUDENTS : Form
    {
        public int ID;
        public FRM_ADDSTUDENTS()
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
            if (txtٍStudentName.Text == "" || txtStudentLocation.Text == "" || txtSchoolName.Text == "" || txtStudentPhone.Text == "")
            {
                PL.FRM_ErrorInsrt FERROR = new FRM_ErrorInsrt();
                FERROR.Show();
            }
            else
            {
                if (ID == 0)
                {
                    // Add
                    BL.CLS_STUDENTS BLSTUDENTS = new BL.CLS_STUDENTS();
                    BLSTUDENTS.Insert(txtٍStudentName.Text, txtStudentLocation.Text, txtStudentPhone.Text, txtSchoolName.Text);
                    PL.FRM_DADD Fadd = new FRM_DADD();
                    Fadd.Show();
                    this.Close();
                }
                else
                {
                    //Edit
                    
                    BL.CLS_STUDENTS Students = new BL.CLS_STUDENTS();
                    Students.update(ID, txtٍStudentName.Text, txtStudentLocation.Text, txtStudentPhone.Text, txtSchoolName.Text);
                    PL.FRM_DEDIT Fedit = new FRM_DEDIT();
                    Fedit.Show();
                    this.Close();
                     
                   

                }


            }
        }
    }
}
