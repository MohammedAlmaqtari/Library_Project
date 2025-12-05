using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data;

namespace Library_Project.PL
{
    public partial class FRM_ADDCAT : Form
    {
        public int ID;
        public FRM_ADDCAT()
        {
            InitializeComponent();
        }

        private void btnAddCAT_Click(object sender, EventArgs e)
        {
            if(txtCATName.Text == "")
            {
                PL.FRM_ErrorInsrt FERROR = new FRM_ErrorInsrt();
                FERROR.Show();
            }
            else
	        {
                if (ID == 0)
                {
                    // Add
                    BL.CLS_CAT BLCAT = new BL.CLS_CAT();
                    BLCAT.Insert(txtCATName.Text);
                    PL.FRM_DADD Fadd = new FRM_DADD();
                    Fadd.Show();
                    this.Close();
                }
                else
                {
                    //Edit
                    BL.CLS_CAT BLCAT = new BL.CLS_CAT();
                    BLCAT.update(txtCATName.Text, ID);
                    PL.FRM_DEDIT Fedit = new FRM_DEDIT();
                    Fedit.Show();
                    this.Close();

                }

               
	        }
           
        }
    }
}
