using Online_StoreBus;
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
    public partial class BeforeOrder : Form
    {
        DataRow Row;
        int BuyerID;
        public BeforeOrder(Form4 form)
        {
            InitializeComponent();
            Row = form.drBuyer;
            BuyerID = Convert.ToInt32(Row["BuyerID"]);
        }

        public DataTable dtOrders = new DataTable();

        private void BeforeOrder_Load(object sender, EventArgs e)
        {
            dtOrders = clsBusiness_Order.GetAllOrdersByBuyerID(BuyerID);
            flowLayoutPanel1.Controls.Clear();
            if (dtOrders != null)
            {
                foreach (DataRow row in dtOrders.Rows)
                {
                    Panel line = new Panel();
                    line.Width = flowLayoutPanel1.Width - 25;
                    line.Height = 100;
                    line.BorderStyle = BorderStyle.FixedSingle;

                    PictureBox pic = new PictureBox();
                    pic.Width = 80;
                    pic.Height = 80;
                    pic.Left = 10;
                    pic.Top = 10;
                    pic.SizeMode = PictureBoxSizeMode.StretchImage;
                    pic.Image = Image.FromFile(row["ImagePath"].ToString());

                    Label lblName = new Label();
                    lblName.Text = row["ProductName"].ToString();
                    lblName.Left = 210;
                    lblName.Top = 30;
                    lblName.Width = 220;
                    lblName.ForeColor = Color.White;
                    lblName.Font = new Font("Arial", 16, FontStyle.Bold);

                    Label lblPrice = new Label();
                    lblPrice.Text = row["Price"].ToString();
                    lblPrice.Left = 460;
                    lblPrice.Top = 30;
                    lblPrice.Width = 140;
                    lblPrice.ForeColor = Color.White;
                    lblPrice.Font = new Font("Arial", 16, FontStyle.Bold);

                    Label lblDate = new Label();
                    lblDate.Text = Convert.ToDateTime(row["Date"]).ToString("dd/MM/yyyy");
                    lblDate.Left = 650;
                    lblDate.Top = 30;
                    lblDate.Width = 180;
                    lblDate.ForeColor = Color.White;
                    lblDate.Font = new Font("Arial", 16, FontStyle.Bold);

                    PictureBox pic2 = new PictureBox();
                    pic2.Width = 48;
                    pic2.Height = 48;
                    pic2.Left = 850;
                    pic2.Top = 20;
                    pic2.SizeMode = PictureBoxSizeMode.StretchImage;
                    pic2.Image = Image.FromFile(@"D:\WhatsApp Image 2026-06-24 at 3.22.32 AM.jpeg");

                    Label lblBuyerName = new Label();
                    lblBuyerName.Text = row["BuyerFullName"].ToString();
                    lblBuyerName.Left = 900;
                    lblBuyerName.Top = 30;
                    lblBuyerName.Width = 250;
                    lblBuyerName.ForeColor = Color.White;
                    lblBuyerName.Font = new Font("Arial", 16, FontStyle.Bold);

                    line.Controls.Add(pic);
                    line.Controls.Add(lblName);
                    line.Controls.Add(lblPrice);
                    line.Controls.Add(lblDate);
                    line.Controls.Add(pic2);
                    line.Controls.Add(lblBuyerName);

                    flowLayoutPanel1.Controls.Add(line);
                }
            }
        }  
    }
}
