using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp36
{
    public partial class LOG_IN_Ownarcs : Form
    {
        
        public LOG_IN_Ownarcs()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username=textBox1.Text;
            string pass=textBox2.Text;
            if (username == ("Ahmed") && pass == ("12345"))
            {
                Form1 form1 = new Form1();
                form1.Show();
                this.Hide();
            }
            else
            {
                label4.Text = "The password or the name is wrong,\n try again";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();  
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Select s=new Select();
            s.Show();   
            this.Hide ();

        }

        private void LOG_IN_Ownarcs_Load(object sender, EventArgs e)
        {
            label4.Text = "";
        }
    }
}
