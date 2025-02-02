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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp36
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            
            InitializeComponent();
        }
            SqlDataAdapter AD;
            SqlCommand sqlcmd;
        
            SqlConnection sqlcn;
            DataTable DT;
            DataRow DR;
        double sum = 0;
           
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
            
            sqlcn = new SqlConnection("server=Localhost;Database=Pharmacy;Integrated Security=true");
            if(sqlcn.State==ConnectionState.Closed ) 
            {
                sqlcn.Open();
            }
            try
            {
            sqlcmd = new SqlCommand("select * from orders",sqlcn);
            AD=new SqlDataAdapter(sqlcmd);
            DT = new DataTable();
                AD.Fill(DT);
                dataGridView3.DataSource = DT;
           
            }
            catch
            {
                MessageBox.Show("cannnnnnnnnn");
            }

            try
            {

            AD = new SqlDataAdapter("Select id , name , Quentity , price from Element",sqlcn);
            DT = new DataTable();
            DT.Clear();
            AD.Fill(DT);
            comboBox1.Items.Clear();
            DR = DT.NewRow();
            DR[0] = "0";
            DR[1] = " ";
            DR[2] = "0";
            DR[3] = "0";
            
            DT.Rows.InsertAt(DR, 0);
            comboBox2.Items.Clear();
            comboBox2.DataSource = DT;
            comboBox2.DisplayMember = "name";
            comboBox2.ValueMember = "id";
            dataGridView2.Rows.Clear(); 
            dataGridView2.DataSource = DT;

                  dataGridView2.Columns[0].ReadOnly=true;
                    dataGridView2.Columns[1].ReadOnly=true;
                dataGridView2.Rows[0].Cells[2].ReadOnly= true;   
                dataGridView2.Rows[0].Cells[3].ReadOnly= true;   
                
                comboBox1.DataSource = DT;
            comboBox1.DisplayMember = "name";
            comboBox1.ValueMember = "id";
            comboBox1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
            comboBox2.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBox2.AutoCompleteSource = AutoCompleteSource.ListItems;
            textBox1.Text = "1";
            numericUpDown1.Value = 0;
            label17.Text = "";
            label18.Text = "";
            label20.Text = "";
             
            }
            catch { }
           
          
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
            sqlcmd = new SqlCommand(q,sqlcn);
            textBox2.Text = "0";
            }
            catch
            { }
            try
            {
                 object price;
                     price=sqlcmd.ExecuteScalar();
               
                if(comboBox1.SelectedIndex>0&&price!=null)
                {
                    try
                    {
                     
                        double.TryParse(price.ToString(), out double x);
                      textBox2.Text=x.ToString();
                    }
                    catch { }
                }
               

                
                

            }
            catch
            {
               
            }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            sqlcn = new SqlConnection("server=Localhost;Database=Pharmacy;Integrated Security=true");
            
            if (sqlcn.State == ConnectionState.Closed)
            {
                sqlcn.Open();
            }
            try
            {

            string name = "select name from Element where id='" + comboBox1.SelectedValue + "'";
            sqlcmd=new SqlCommand(name,sqlcn);
            string n="";
            try
            {
                n = sqlcmd.ExecuteScalar()+"";
               

            }
            catch
            {
                
            }
            if(comboBox1.SelectedValue!=null)
                {
            sum += int.Parse(textBox1.Text) * int.Parse(textBox2.Text);

            string quentity = "select Quentity from Element where id='" + comboBox1.SelectedValue + "'";
            sqlcmd = new SqlCommand(quentity, sqlcn);
            int q=0,new_q=0;

            try
            {
                q = (int)sqlcmd.ExecuteScalar();
               new_q = ((int)q - (int.Parse(textBox1.Text)));
             }
            catch
            {
                MessageBox.Show("Test");
            }
            if(new_q>=0)
            {
                    dataGridView1.Rows.Add(comboBox1.SelectedValue+"",n.ToString(), textBox2.Text, textBox1.Text, (int.Parse(textBox2.Text)) * (int.Parse(textBox1.Text)));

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
        
        private void button3_Click(object sender, EventArgs e)
        {
            if(sqlcn.State==ConnectionState.Closed)sqlcn.Open();    
               Form fm = new Form();
            int num = dataGridView1.Rows.Count - 1;
            ListBox t = new ListBox();
            DataGridViewRow currentRow = dataGridView1.CurrentRow;

            for (int i=0;i<dataGridView1.Rows.Count-1;i++)
                {
               
                string quentity = "select Quentity from Element where id='" + dataGridView1.Rows[i].Cells[0].Value + "'";
                
                int q = 0, new_q = 0;

                sqlcmd = new SqlCommand(quentity, sqlcn);
                    q = (int)sqlcmd.ExecuteScalar();
                    new_q = ((int)q - (int.Parse(textBox1.Text)));

                    string up = "update element set quentity='" + new_q + "' where id= '" + dataGridView1.Rows[i].Cells[0].Value + "'";
                    sqlcmd = new SqlCommand(up, sqlcn);
                string order = "insert into orders(Element_id,Quentity,fk_emp) values('" + dataGridView1.Rows[i].Cells[0].Value + "', " + (textBox1.Text) + ",'" +1+ "')";
                sqlcmd = new SqlCommand(order, sqlcn);
                sqlcmd.ExecuteNonQuery();
               
                
            }
            t.Items.Add ( $"\nTotal OF Element : {sum} $");
            t.Font = new Font("Showcard Gothic", 12, FontStyle.Bold);
            t.Dock = DockStyle.Fill;
            t.ForeColor = Color.Lime;

            fm.Controls.Add(t);
            fm.StartPosition = FormStartPosition.CenterScreen;
            fm.BackColor = Color.Black;
            dataGridView1.Rows.Clear();
            fm.ShowDialog();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                object u = dataGridView1.CurrentRow.Index;
                object t = dataGridView1.Rows[int.Parse(u.ToString())].Cells[3].Value;
                if (t != null)
                {

                    
                    string str = dataGridView1.Rows[int.Parse(u.ToString())].Cells[4].Value.ToString();

                    sum -= (double.Parse(str));
                    dataGridView1.Rows.RemoveAt(int.Parse(u.ToString()));
                }
            }

        }
       
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {

            sqlcn = new SqlConnection("server=Localhost;Database=Pharmacy;Integrated Security=true");

            if (sqlcn.State == ConnectionState.Closed)
            {
                sqlcn.Open();
            }
            try
            {
                    if(int.Parse(textBox3.Text)>0)
                    {

                        int new_q = int.Parse(textBox3.Text) + int.Parse(numericUpDown1.Text);
                        string up = "update element set quentity='" + new_q + "' where id= '" + comboBox2.SelectedValue + "'";
                        sqlcmd = new SqlCommand(up, sqlcn);
                        label18.Text = "The Quentity Is ADD ";
                    }
                    else
                    {
                        label18.Text = "Incorrect Quantity";

                    }
            }
            catch
            {

            }
            }
            catch { }
            
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            sqlcn = new SqlConnection("server=Localhost;Database=Pharmacy;Integrated Security=true");

            if (sqlcn.State == ConnectionState.Closed)
            {
                sqlcn.Open();
            }
         
            
            try
            {
                numericUpDown1.DataBindings.Add("Value", DT, "Quentity");

            }
            catch
            {
                
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }
       
        private void dataGridView1_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button7_Click(object sender, EventArgs e)
        {
           if(sqlcn.State==ConnectionState.Closed) { sqlcn.Open(); }
            for (int i=0;i<dataGridView2.Rows.Count-1;i++) {
                 int.TryParse(dataGridView2.Rows[i].Cells[0].Value.ToString(),out int s);
                 int.TryParse(dataGridView2.Rows[i].Cells[2].Value.ToString(),out int q);
                string d = dataGridView2.Rows[i].Cells[1].Value.ToString();
                 double.TryParse(dataGridView2.Rows[i].Cells[3].Value.ToString(),out double  ps);
                string str= ("update element set name='" +d + "', Quentity='" + q + "', price='" + ps +"'where id='"+ s+"'");
                sqlcmd = new SqlCommand(str, sqlcn);
                object s0 = sqlcmd.ExecuteNonQuery()+"";
                // MessageBox.Show("Num of Aff "+sqlcmd.ExecuteNonQuery()+"");

            }
            MessageBox.Show("Done");
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (sqlcn.State == ConnectionState.Closed) { sqlcn.Open(); }

            string q = "delete from Element where id='"+dataGridView2.CurrentRow.Cells[0].Value+"'";
            MessageBox.Show(q);
           sqlcmd = new SqlCommand(q, sqlcn);
            MessageBox.Show(sqlcmd.ExecuteNonQuery()+""); ;

        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (sqlcn.State == ConnectionState.Closed) { sqlcn.Open(); }
            try
            {

            object name = textBox4.Text;
            object Price = textBox5.Text;
            object quentity = textBox6.Text;
            if (int.Parse(textBox5.Text)>0&& int.Parse(textBox6.Text) > 0)
            {
            string str = "insert into Element( name,Quentity,price) values('"+ textBox4.Text +"',"+ textBox5.Text + "," + textBox6.Text + ")";
            sqlcmd = new SqlCommand(str, sqlcn);
                label20.Text = $"{textBox4.Text} ADD";
                textBox4.Text = "";
                textBox5.Text = "";
                textBox6.Text = "";
            }
            else
            {
                label20.Text = $"Incorrect Try again ...";
            }
            }
            catch 
            {
                label20.Text = $"Incorrect Try again ...";
            
            }

         
        }

        private void tabPage4_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (sqlcn.State == ConnectionState.Closed) { sqlcn.Open(); }
            try
            {

            string add_emp = "insert into employee(Name,password) values('" + textBox7.Text + "'," + textBox8.Text + ")";
            
            sqlcmd = new SqlCommand(add_emp, sqlcn);
                sqlcmd.ExecuteNonQuery();
                label17.Text = $"{textBox7.Text} ADDED \nDoneee ";

               
            }
            catch
            {
                label17.Text = $"{textBox7.Text} Did not ADDED Tray Again PLZ\n Password OR Name incorect ";
           
            }
            
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Select s = new Select();
            this.Hide();
            s.Show();

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void tabPage3_Click(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage5_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tabPage6_Click(object sender, EventArgs e)
        {

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void label17_Click(object sender, EventArgs e)
        {

        }

        private void label16_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            label17.Text = "";
            textBox7.Text = "";
            textBox8.Text = "";

        }

        private void button13_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button14_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
