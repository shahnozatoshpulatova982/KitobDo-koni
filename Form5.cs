using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DasturlashKursishi
{
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            //this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            //this.Hide();
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label10_MouseLeave(object sender, EventArgs e)
        {
            label10.Font = new Font(label10.Font.FontFamily, 12, FontStyle.Regular);
            label10.ForeColor = Color.Black;
        }

        private void label10_MouseMove(object sender, MouseEventArgs e)
        {
            label10.Font = new Font(label10.Font.FontFamily, 14, FontStyle.Bold);
            label10.ForeColor = Color.Red;
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\user\Documents\KitobDo'koni.mdf"";Integrated Security=True;Connect Timeout=30");
        private void Form5_Load(object sender, EventArgs e)
        {
            con.Open();
            SqlDataAdapter sda= new SqlDataAdapter("select sum(soni) from kitob",con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            label7.Text = dt.Rows[0][0].ToString();

            SqlDataAdapter sda2 = new SqlDataAdapter("select sum(Miqdor) from Tulov", con);
            DataTable dt2 = new DataTable();
            sda2.Fill(dt2);
            label8.Text = dt2.Rows[0][0].ToString();

            SqlDataAdapter sda1 = new SqlDataAdapter("select count (*) from foydalanuvchi", con);
            DataTable dt1 = new DataTable();
            sda1.Fill(dt1);
            label9.Text = dt1.Rows[0][0].ToString();
            con.Close();
        }
    }
}
