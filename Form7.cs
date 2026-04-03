using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DasturlashKursishi
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
            data();
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\user\Documents\KitobDo'koni.mdf"";Integrated Security=True;Connect Timeout=30");
        private void data()
        {
            con.Open();
            string query = "select *from Kitob";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            con.Close();
        }
        private void kitobyangilash()
        {
            int newsoni=s-Convert.ToInt32(textBox2.Text);
            try
            {
                con.Open();
                
                string query = "UPDATE Kitob SET Soni="+ newsoni + " WHERE KitobId="+key+";";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
               // MessageBox.Show("Kitob muvaffaqiyatli yangilandi ✅");
                con.Close();
                data();
               // qaytaboshlash();
            }
            catch (Exception Ex)
            {
                MessageBox.Show(Ex.Message);
            }
        }
        int n = 0,sum=0;
        private void button2_Click(object sender, EventArgs e)
        {
            
            if (textBox2.Text == "" || Convert.ToInt32(textBox2.Text) > s)
            {
                MessageBox.Show("Yetarli zaxira yo'q");
            }
            else
            {
                int umumiy=Convert.ToInt32(textBox2.Text)*Convert.ToInt32(textBox4.Text);
                DataGridViewRow newRow = new DataGridViewRow();
                newRow.CreateCells(dataGridView2);
                newRow.Cells[0].Value = n+1;
                newRow.Cells[1].Value = textBox1.Text;
                newRow.Cells[2].Value = textBox2.Text;
                newRow.Cells[3].Value = textBox4.Text;
                newRow.Cells[4].Value = umumiy;
                dataGridView2.Rows.Add(newRow);
                n++;
                kitobyangilash();
                sum=sum+umumiy;
                label10.Text = "Umumiy"+sum;
            }
        }

        private void label11_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        int key = 0,s=0;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            //textBox2.Text = dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
            textBox4.Text = dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
            if (textBox1.Text == "")
            {
                key = 0;
                s = 0;
            }
            else
            {
                key=Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value.ToString());
                s= Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[4].Value.ToString());
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            

            if (textBox3.Text == ""|| textBox1.Text == "")
            {
                MessageBox.Show("Select cilent name");
            }
            else
            {
                try
                {
                    con.Open();
                    string query = "insert into Tulov values('" + label12.Text + "','" + textBox3.Text + "'," + sum + ")";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("To'lov muvaffaqiyatli saqlandi ✅");
                    con.Close();
                    //data();
                    //Qaytaishlash();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }

                printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 285, 600);
                if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
                {
                    printDocument1.Print();
                }
                
            }
        }
        int id, narxi, soni, umumiy, pos = 60;

        private void Form7_Load(object sender, EventArgs e)
        {
            label12.Text = Form2.FoydalanuvchiNomi;
        }

        string nomi;
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString("Kitob do'koni", new Font("Century Gothic", 12, FontStyle.Bold),Brushes.Red,new Point(80));
            e.Graphics.DrawString("ID   Mahsulot   Narxi   Soni  Umumiy",new Font("Century Gothic",10,FontStyle.Bold), Brushes.Red, new Point(26,40));
            foreach (DataGridViewRow row in dataGridView2.Rows)
            {
                id=Convert.ToInt32(row.Cells["Column1"].Value);
                nomi = "" + row.Cells["Column2"].Value;
                narxi= Convert.ToInt32(row.Cells["Column3"].Value);
                soni= Convert.ToInt32(row.Cells["Column4"].Value);
                umumiy= Convert.ToInt32(row.Cells["Column5"].Value);
                e.Graphics.DrawString("" + id, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(26, pos));
                e.Graphics.DrawString("" + nomi, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(45, pos));
                e.Graphics.DrawString("" + narxi, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(120, pos));
                e.Graphics.DrawString("" + soni, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(170, pos));
                e.Graphics.DrawString("" + umumiy, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(235, pos));
                pos = pos + 20;
            }
            e.Graphics.DrawString("Umumiy summa:"+sum, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(60,pos+50));
            e.Graphics.DrawString("******** Kitob do'koni ********", new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Red, new Point(40,pos+85));
            dataGridView2.Rows.Clear();
            dataGridView2.Refresh();
            pos = 100;
            sum = 0;
        }

        private void qaytaboshlash()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
        }
        private void button3_Click(object sender, EventArgs e)
        {
            qaytaboshlash();
        }
    }
}
