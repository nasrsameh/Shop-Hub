using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Online_Store
{
    public partial class Form5 : Form
    {
        public DataTable dtSeller = new DataTable();
        public Form5(Form_Seller form)
        {
            InitializeComponent();
            dtSeller = form .dtSeller;
            DataRow[] resultrow;
            resultrow = dtSeller.Select("1=1");
            foreach (DataRow row in resultrow)
            {
                label1.Text = (string)row["Email"];
                label2.Text = (string)row["FullName"];
                label3.Text = (string)row["Address"];
                label4.Text = (string)row["Phone"];
            }
        
    }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
