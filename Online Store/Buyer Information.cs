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
    public partial class Buyer_Information : Form
    {
        DataRow RowBuyer;
        public Buyer_Information(Form4 form)
        {
            InitializeComponent();
            RowBuyer = form.drBuyer;
            label1.Text = (string)RowBuyer["Email"];
            label2.Text = (string)RowBuyer["FullName"];
            label3.Text = (string)RowBuyer["Address"];
            label4.Text = (string)RowBuyer["Phone"];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
