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

namespace Login__
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
         // for login
        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection();
            con.ConnectionString = "Data Source=LAPTOP-N1D09Q07;Initial Catalog=logq;Integrated Security=True;TrustServerCertificate=True";
            con.Open();
            string id = textBox1.Text; string password = textBox2.Text;
            SqlCommand cmd = new SqlCommand(
                "SELECT id, password FROM Table_1 WHERE id=@id AND password=@password", con);
            cmd.Parameters.AddWithValue("@id", id); 
            cmd.Parameters.AddWithValue("@password", password);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Login Success! Welcome");
            }
            else
            {
                MessageBox.Show("Invalid Login. Please check userid and password");
            }
            con.Close();
        }
        // for logout
        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            regi r= new regi();
            r.ShowDialog();
            this.Hide();
        }
    }
}
