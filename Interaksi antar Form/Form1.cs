using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Interaksi_antar_Form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBox1.Text == "admin" && textBox2.Text == "admin")
            { 
            Form_main2 form_Main2 = new Form_main2();
            form_Main2.Show();
            }
            else
            {
                MessageBox.Show("anda salah menginput username atau password");
            }
           
        }
    }
}
