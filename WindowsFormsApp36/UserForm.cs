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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp36
{
    public partial class UserForm : Form 
    {
        SqlDataAdapter AD;
        SqlCommand sqlcmd;
        SqlConnection sqlcn;
        DataTable DT;
        DataRow DR;
        double sum = 0;
        public UserForm()
        {
            InitializeComponent();
        }

        private void UserForm_Load(object sender, EventArgs e)
        {

            sqlcn = new SqlConnection("server=Localhost;Database=Pharmacy;Integrated Security=true");
            if (sqlcn.State == ConnectionState.Closed)
            {
                sqlcn.Open();
            }
            try
            {

                AD = new SqlDataAdapter("Select id , name , Quentity , price from Element", sqlcn);
                DT = new DataTable();
                DT.Clear(); 
                AD.Fill(DT);
                comboBox1.Items.Clear();
                DR = DT.NewRow();
                DR[0] = "0";
                DR[1] = " ";
                DR[2] = "0";
                DR[3] = "0";
                textBox1.Text = "1";

                DT.Rows.InsertAt(DR, 0);
                comboBox1.DataSource = DT;
                comboBox1.DisplayMember = "name";
                comboBox1.ValueMember = "id";
                comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
                textBox2.Text=comboBox1.SelectedValue.ToString();
               
            }
            catch { }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            sqlcn = new SqlConnection("server=Localhost;Database=Pharmacy;Integrated Security=true");

            if (sqlcn.State == ConnectionState.Closed)
            {
                sqlcn.Open();
            }
            if(comboBox1.SelectedIndex>0)
            {
               
            try
            {

                string name = "select name from Element where id='" + comboBox1.SelectedValue + "'";
                sqlcmd = new SqlCommand(name, sqlcn);
                string n = "";
                try
                {
                    n = sqlcmd.ExecuteScalar() + "";


                }
                catch
                {

                }
                if (comboBox1.SelectedValue != null&& int.Parse(textBox1.Text)>=1)
                {
                    sum += int.Parse(textBox1.Text) * int.Parse(textBox2.Text);

                    string quentity = "select Quentity from Element where id='" + comboBox1.SelectedValue + "'";
                    sqlcmd = new SqlCommand(quentity, sqlcn);
                    int q = 0, new_q = 0;

                    try
                    {
                        q = (int)sqlcmd.ExecuteScalar();
                        new_q = ((int)q - (int.Parse(textBox1.Text)));
                    }
                    catch
                    {
                       
                    }
                    if (new_q >= 0)
                    {
                        dataGridView1.Rows.Add(comboBox1.SelectedValue + "", n.ToString(), textBox2.Text, textBox1.Text, (int.Parse(textBox2.Text)) * (int.Parse(textBox1.Text)));

                    }
                    else
                    {
                        MessageBox.Show($"You Do not Have Quentity & You Have  : {q}");
                    }
                    textBox1.Text = "1";
                    textBox2.Text = "0";
                    comboBox1.Text = "";
                        comboBox1.SelectedIndex = 0;
                    }
            }
            catch { }
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
           
            if (sqlcn.State == ConnectionState.Closed) sqlcn.Open();
            
            if (dataGridView1.Rows.Count > -1)
            {
             
            Form fm = new Form();
               
            for (int i = 0; i < dataGridView1.Rows.Count - 1; i++)
            {

                string quentity = "select Quentity from Element where id='" + dataGridView1.Rows[i].Cells[0].Value + "'";

                int q = 0, new_q = 0;

                sqlcmd = new SqlCommand(quentity, sqlcn);
                q = (int)sqlcmd.ExecuteScalar();
                new_q = ((int)q - (int.Parse(textBox1.Text)));

                string up = "update element set quentity='" + new_q + "' where id= '" + dataGridView1.Rows[i].Cells[0].Value + "'";
                  sqlcmd = new SqlCommand(up, sqlcn);
                    string order = "insert into orders(Element_id,Quentity,fk_emp) values('" + dataGridView1.Rows[i].Cells[0].Value + "', " + (textBox1.Text) + ",'" + Program.emp_id + "')";
                    sqlcmd = new SqlCommand(order, sqlcn);
                    sqlcmd.ExecuteNonQuery();

                    string Emplpyee_Element = "insert into Employee_Element(FK_Employee,FK_Element) values('" + Program.emp_id + "','" + dataGridView1.Rows[i].Cells[0].Value + "')";
                   
                    sqlcmd = new SqlCommand(Emplpyee_Element, sqlcn);
                    sqlcmd.ExecuteNonQuery();


                }
                Label t = new Label();
            t.Text = $"Total OF Element : {sum} $";
            t.Font = new Font("Showcard Gothic", 12, FontStyle.Bold);

            t.Width = 150;
            t.Height = 150;
            t.Location = new Point(100, 100);
            t.ForeColor = Color.Lime;

            fm.Controls.Add(t);
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.BackColor = Color.Black;
            dataGridView1.Rows.Clear();
            fm.ShowDialog();
                sum = 0;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
             object u = dataGridView1.CurrentRow.Index;
             object t = dataGridView1.Rows[int.Parse(u.ToString())].Cells[3].Value;
                if(t!=null)
                {
                string str = dataGridView1.Rows[int.Parse(u.ToString())].Cells[4].Value.ToString();
                sum -= (double.Parse(str));
                dataGridView1.Rows.RemoveAt(int.Parse(u.ToString()));
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Application.Exit(); 
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            sqlcn = new SqlConnection("server=Localhost;Database=Pharmacy;Integrated Security=true");
            if (sqlcn.State == ConnectionState.Closed)
            {
                sqlcn.Open();
            }
            try
            {

                string q = "select price from Element where id='" + comboBox1.SelectedValue + "'";
                sqlcmd = new SqlCommand(q, sqlcn);
                textBox2.Text = "0";
            }
            catch
            { }
            try
            {
                object price;
                price = sqlcmd.ExecuteScalar();

                if (comboBox1.SelectedIndex > 0 && price != null)
                {
                    try
                    {

                        double.TryParse(price.ToString(), out double x);
                        textBox2.Text = x.ToString();
                    }
                    catch { }
                }
            }
            catch { }
        }

        private void button5_Click(object sender, EventArgs e)
        {
           Select s=new Select();
            this.Hide();
            s.Show();
        }
    }
}
