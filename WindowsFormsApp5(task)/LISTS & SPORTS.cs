using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp5_task_
{
    public partial class SPORTS : Form
    {
        public SPORTS()
        {
            InitializeComponent();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            MessageBox.Show("تم التسجيل بنجاح");

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label5.Text = "200 L.E";
            MessageBox.Show("حسنا لقد تم تسجيلك بالجيم ");
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label6.Text = "150 L.E";
            MessageBox.Show("حسنا لقد تم تسجيلك في رياضه التنس ");
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label7.Text = "100 L.E";
            MessageBox.Show("حسنا لقد تم تسجيلك في كره القدم ");
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label8.Text = "150 L.E";
            MessageBox.Show("حسنا لقد تم تسجيلك بالكاراتيه ");
           
        }
    }
}
