using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace DasturlashKursishi
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
            data();
        }
        SqlConnection con=new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\user\Documents\KitobDo'koni.mdf"";Integrated Security=True;Connect Timeout=30");
        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void data()
        {
            con.Open();
            string query = "select *from Kitob";
            SqlDataAdapter sda=new SqlDataAdapter(query,con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds=new DataSet();
            sda.Fill(ds);
            dataGridView1.DataSource=ds.Tables[0];
            con.Close();
        }
        private void Filtr()
        {
            con.Open();
            string query = "select *from Kitob where Turi='"+comboBox3.SelectedItem.ToString()+"'";
            SqlDataAdapter sda = new SqlDataAdapter(query, con);
            SqlCommandBuilder builder = new SqlCommandBuilder(sda);
            var ds = new DataSet();
            sda.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            con.Close();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if(textBox1.Text==""|| textBox2.Text == ""|| textBox3.Text == ""|| textBox4.Text == ""||comboBox1.SelectedIndex==-1)
            {
                MessageBox.Show("Tushurib qoldirilgan ma'lumot");
            }
            else
            {
                try
                {
                    con.Open();
                    string query = "insert into Kitob values('" + textBox1.Text + "','" + textBox2.Text + "','" + comboBox1.SelectedItem.ToString() + "','" + textBox3.Text + "','" + textBox4.Text + "')";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kitob muvaffaqiyatli saqlandi ✅");
                    con.Close();
                    data();
                    Qaytaishlash();
                }
                catch(Exception Ex) 
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            data();
            comboBox3.SelectedIndex = -1;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void comboBox3_SelectionChangeCommitted(object sender, EventArgs e)
        {
            Filtr();
        }
        public void Qaytaishlash()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            comboBox1.SelectedIndex = -1;
            textBox3.Text = "";
            textBox4.Text = "";
        }
        private void button8_Click(object sender, EventArgs e)
        {
            Qaytaishlash();
        }
        int key = 0;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            textBox2.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            comboBox1.SelectedItem= dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
            textBox3.Text= dataGridView1.SelectedRows[0].Cells[4].Value.ToString();
            textBox4.Text= dataGridView1.SelectedRows[0].Cells[5].Value.ToString();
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

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Top -= 2;
            if (label1.Top <= 10)
            {
                timer1.Stop();
                timer2.Start();
            }
            label2.Top -= 2;
            if (label2.Top <= 10)
            {
                timer1.Stop();
                timer2.Start();
            }
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            label1.Top += 2;
            if (label1.Top >= 15)
            {
                timer1.Start();
                timer2.Stop();
            }
            label2.Top += 2;
            if (label2.Top >= 15)
            {
                timer1.Start();
                timer2.Stop();
            }

        }

        private void Form3_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer2.Start();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
           // this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form5 form5 = new Form5();
            form5.Show();
            //this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Tushurib qoldirilgan ma'lumot");
            }
            else
            {
                try
                {
                    con.Open();
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["KitobId"].Value);
                    string query = "UPDATE Kitob SET Nomi=@nomi,Mualifi=@mualifi,Turi=@turi,Soni=@soni,Narxi=@narxi WHERE KitobId=@Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@nomi", textBox1.Text);
                    cmd.Parameters.AddWithValue("@mualifi", textBox2.Text);
                    cmd.Parameters.AddWithValue("@turi", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@soni", int.Parse(textBox3.Text));
                    cmd.Parameters.AddWithValue("@narxi", int.Parse(textBox4.Text));
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Kitob muvaffaqiyatli yangilandi ✅");
                    con.Close();
                    data();
                    Qaytaishlash();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || textBox4.Text == "" || comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Tushurib qoldirilgan ma'lumot");
            }
            else
            {
                try
                {
                    con.Open();
                    int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["KitobId"].Value);
                    string query = "DELETE FROM Kitob WHERE KitobId=@Id";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("O'chirildi ✅");
                    con.Close();
                    data();
                    Qaytaishlash();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }
    }
}
