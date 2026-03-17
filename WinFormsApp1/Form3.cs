using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace WinFormsApp1
{
    public partial class Form3 : Form
    {
        public NpgsqlConnection conn;
        public Form3(NpgsqlConnection conn)
        {
            InitializeComponent();
            this.conn = conn;
        }


        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                NpgsqlCommand command = new NpgsqlCommand("INSERT INTO Product (name, ed) VALUES (:name, ed)", conn);
                command.Parameters.AddWithValue("name", textBox1.Text);
                command.Parameters.AddWithValue("ed", textBox2.Text);
                command.ExecuteNonQuery();
                Close();
            }
            catch
            {

            }
        }
    }
}
