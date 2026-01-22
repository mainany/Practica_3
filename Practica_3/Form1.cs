using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practica_3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double x, y, z;
            bool rez1 = double.TryParse(textBox1.Text, out x);
            bool rez2 = double.TryParse(textBox2.Text, out y);

            if (rez1 == false || rez2 == false)
            {
                MessageBox.Show($"Введите число в поле x или y!");
                return;
            }               

            z = Math.Round((3*x + 2*y) / 7, 3);           
            label5.Text = z.ToString();
        }
    }
}
