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
    public partial class regi : Form
    {
        public regi()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        // registar
        private void button2_Click(object sender, EventArgs e)
        {
            string constring = "Data Source=LAPTOP-N1D09Q07;Initial Catalog=logq;Integrated Security=True;TrustServerCertificate=True";
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            if (textBox2.Text != textBox3.Text)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }
            SqlConnection con = new SqlConnection(constring);
            string query = "INSERT INTO Table_1(id, password) VALUES (@id, @password)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@id", textBox1.Text); cmd.Parameters.AddWithValue("@password", textBox2.Text);
            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Registration successful");
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 fm= new Form1();
            fm.ShowDialog();
            this.Hide();
        }
    }
}
