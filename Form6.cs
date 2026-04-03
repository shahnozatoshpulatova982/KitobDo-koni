using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DasturlashKursishi
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (textBox1.Text == "55555") // Agar ma'lumot topilsa
            {
                //this.Hide();
                Form3 form3 = new Form3();
                form3.ShowDialog();
                this.Hide();
                this.Show(); // form4 yopilgandan keyin qaytib ko‘rsatish
            }
            else
            {
                MessageBox.Show("Parol noto‘g‘ri!", "Xatolik", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void label3_MouseLeave(object sender, EventArgs e)
        {
            label3.Font = new Font(label3.Font.FontFamily, 8, FontStyle.Regular);
            label3.ForeColor = Color.Black;
        }

        private void label3_MouseMove(object sender, MouseEventArgs e)
        {
            label3.Font = new Font(label3.Font.FontFamily, 10, FontStyle.Bold);
            label3.ForeColor = Color.Red;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.White;      
        }

        private void button1_MouseMove(object sender, MouseEventArgs e)
        {
            button1.BackColor = Color.Green;
        }
    }
}
