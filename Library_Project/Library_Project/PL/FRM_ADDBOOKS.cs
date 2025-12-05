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
    public partial class FRM_ADDBOOKS : Form
    {
        public int ID;
        public FRM_ADDBOOKS()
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

        private void FRM_ADDBOOKS_Load(object sender, EventArgs e)
        {
            try
                {
                BL.CLS_BOOKS BLBooks = new BL.CLS_BOOKS();
                DataTable dt = new DataTable();
                dt = BLBooks.LoadDataToCombo();

                object[] obj = new object[dt.Rows.Count];

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    obj[i] = dt.Rows[i]["CAT_NAME"];

                }
                CB_BooksCAT.Items.AddRange(obj);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                
            }

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            PL.FRM_ADDCAT FCAT = new FRM_ADDCAT();
            FCAT.btnAddCAT.ButtonText = "اضافة";
            FCAT.ID = 0;
            FCAT.Show();
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            if (txtBookName.Text == "" || txtAuthorName.Text == "" || txtBookPrice.Text == "" || txtBookLanguage.Text == "")
            {
                PL.FRM_ErrorInsrt FERROR = new FRM_ErrorInsrt();
                FERROR.Show();
            }
            else
            {
                if (ID == 0)
                {
                    // Add
                    BL.CLS_BOOKS BLBOOKS = new BL.CLS_BOOKS();
                    BLBOOKS.Insert(txtBookName.Text,txtAuthorName.Text,CB_BooksCAT.Text,txtBookPrice.Text, txtBookLanguage.Text);
                    PL.FRM_DADD Fadd = new FRM_DADD();
                    Fadd.Show();
                    this.Close();
                }
                else
                {
                    //Edit

                    BL.CLS_BOOKS Books = new BL.CLS_BOOKS();
                    Books.update( ID, txtBookName.Text, txtAuthorName.Text, CB_BooksCAT.Text, txtBookPrice.Text, txtBookLanguage.Text);
                    PL.FRM_DEDIT Fedit = new FRM_DEDIT();
                    Fedit.Show();
                    this.Close();
                     

                }


            }
        }
    }
}
