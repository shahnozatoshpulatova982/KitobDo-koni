using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DasturlashKursishi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int s = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            s += 1;
            progressBar1.Value = s;
            label3.Text = s + "%";
            if (progressBar1.Value == 100)
            {
                progressBar1.Value = 0;
                timer1.Stop();
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Start();
            timer2.Start();
         
            timer3.Start();
            
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            label1.Top -= 2;
            if (label1.Top <=10) 
            { 
                timer2.Stop(); 
                timer3.Start();
            }
        }

        private void timer3_Tick(object sender, EventArgs e)
        {
            label1.Top += 2;
            if (label1.Top >= 15)
            {
                timer2.Start();
                timer3.Stop();
            }
        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
