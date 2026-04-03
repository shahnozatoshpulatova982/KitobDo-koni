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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        string connectionString = (@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=""C:\Users\user\Documents\KitobDo'koni.mdf"";Integrated Security=True;Connect Timeout=30");
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            pictureBox4.Visible = false;
            pictureBox3.Visible = true;
            textBox2.UseSystemPasswordChar = false;
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            pictureBox3.Visible = false;
            pictureBox4.Visible = true;
            textBox2.UseSystemPasswordChar = true;
        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        public static string FoydalanuvchiNomi = "";
        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string selectQuery = "SELECT * FROM Foydalanuvchi WHERE Login = @login AND Parol = @parol";
                using (SqlCommand selectCommand = new SqlCommand(selectQuery, conn))
                {
                    selectCommand.Parameters.AddWithValue("@login", textBox1.Text);
                    selectCommand.Parameters.AddWithValue("@parol", textBox2.Text);

                    using (SqlDataReader reader = selectCommand.ExecuteReader())
                    {
                        if (reader.HasRows) // Agar ma'lumot topilsa
                        {
                            FoydalanuvchiNomi = textBox1.Text;
                            this.Hide();
                            Form7 form7 = new Form7();
                            form7.ShowDialog();
                            this.Show(); // form4 yopilgandan keyin qaytib ko‘rsatish
                        }
                        else
                        {
                            MessageBox.Show("Login yoki parol noto‘g‘ri!", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
        }

        private void label5_MouseLeave(object sender, EventArgs e)
        {
            label5.Font = new Font(label5.Font.FontFamily, 12, FontStyle.Regular);
            label5.ForeColor = Color.Black;
        }

        private void label5_MouseMove(object sender, MouseEventArgs e)
        {
            label5.Font = new Font(label5.Font.FontFamily, 14, FontStyle.Bold);
            label5.ForeColor = Color.Red;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            //button1.BackColor = Color.White;
            button1.ForeColor = Color.Red;
            button1.Font = new Font(button1.Font.FontFamily, 8, FontStyle.Regular);
        }

        private void button1_MouseMove(object sender, MouseEventArgs e)
        {
            //button1.BackColor = Color.Gray;
            button1.ForeColor = Color.Green;
            button1.Font = new Font(button1.Font.FontFamily, 10, FontStyle.Bold);
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Form6 form6 = new Form6();
            form6.Show();
            this.Hide();
        }
    }
}
