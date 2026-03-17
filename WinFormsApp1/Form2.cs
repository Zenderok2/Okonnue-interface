using System;
using System.Data;
using System.Windows.Forms;
using Npgsql;

namespace WinFormsApp1
{
    public partial class Form2 : Form
    {
        public NpgsqlConnection con;

        DataTable dt = new DataTable();
        DataSet ds = new DataSet();

        public Form2(NpgsqlConnection con)
        {
            InitializeComponent();
            this.con = con;
           // UpdateData();
        }

        public void UpdateData()
        {

            string sql = "SELECT * FROM product;";

            NpgsqlDataAdapter da = new NpgsqlDataAdapter(sql, con);

            ds.Reset();
            da.Fill(ds);

            dt = ds.Tables[0];

            dataGridView1.DataSource = dt;

            dataGridView1.Columns[0].HeaderText = "Номер";
            dataGridView1.Columns[1].HeaderText = "Название";
            dataGridView1.Columns[2].HeaderText = "Ед изм";
            // dataGridView1.Columns[3].HeaderText = "Пол";
            //dataGridView1.Columns[4].HeaderText = "Языки";

            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            UpdateData();
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

       
    }
}