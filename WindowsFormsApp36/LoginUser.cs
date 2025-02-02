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

namespace WindowsFormsApp36
{
    
    public partial class LoginUser : Form
    {
        SqlCommand sqlcmd;
        SqlConnection sqlcn;
        public LoginUser()
        {
            InitializeComponent();
        }
        public int ID(ref int id)
        {
            return id;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            sqlcn = new SqlConnection("server=Localhost;Database=Pharmacy;Integrated Security=true");
            string username = textBox1.Text;
            string passwd = textBox2.Text;

            if (sqlcn.State == ConnectionState.Closed)
            {
                sqlcn.Open();
            }
          
            string test = "select id from Employee where name='" + username + "' and " + "password='" + passwd + "'";
            sqlcmd = new SqlCommand(test, sqlcn);
            object id = (sqlcmd.ExecuteScalar());
            Program.emp_id=(int)id;

            if (id != null && (int)id > 0)
            {
                UserForm userForm = new UserForm();
                userForm.Show();
                this.Hide();


            }
            else
            {

                label4.Text = "The password or the name is wrong,\ntry again";
            }


        }



        private void button3_Click(object sender, EventArgs e)
        {
            Select s = new Select();
            s.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void LoginUser_Load(object sender, EventArgs e)
        {
            label4.Text = "";
        }
    }
}
