using Microsoft.Office.Interop.Excel;
using Npgsql;
using System.Diagnostics;
using System.Security.Policy;
using WinFormsApp1;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        List<User> usersList = new List<User>();
        string fio;
        string sity;
        string pol;
        string language;
        public NpgsqlConnection conn;
        public Form1()
        {
            InitializeComponent();

        }


        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Введите ФИО");
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Выберите город");
                return;
            }

            fio = textBox1.Text;
            sity = comboBox1.SelectedItem.ToString() ?? "";

            pol = "";
            if (radioButton1.Checked)
                pol = radioButton1.Text;
            if (radioButton2.Checked)
                pol = radioButton2.Text;

            language = "";
            for (int i = 0; i < checkedListBox1.CheckedItems.Count; i++)
            {
                language += checkedListBox1.CheckedItems[i]?.ToString() + "\n";
            }

            User newUser = new User(fio, sity, pol, language);
            usersList.Add(newUser);

            SaveUserToDb(newUser);

            richTextBox1.Clear();
            foreach (var user in usersList)
                richTextBox1.AppendText(user.ToString());

            MessageBox.Show("Успешно!");
        }

        private void soedinenie()
        {
            conn = new NpgsqlConnection("server=localhost; port=5432; userid=postgres; password=1234; database=Csharp");
            try
            {
                conn.Open();
                Debug.WriteLine("Connect");
            }
            catch
            {
                Debug.WriteLine("Error");
            }

        }


        public void MyLoad()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            conn = new NpgsqlConnection("server=localhost; port=5432; userid=postgres; password=1234; database=Csharp");
            conn.Open();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (usersList.Count == 0)
            {
                MessageBox.Show("Список пуст!");
                return;
            }

            string path = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "Анкета.xlsx");

            Microsoft.Office.Interop.Excel.Application excel = null;
            Workbook wb = null;
            Worksheet ws = null;

            try
            {
                excel = new Microsoft.Office.Interop.Excel.Application();
                excel.DisplayAlerts = false;

                bool fileExists = File.Exists(path);

                if (fileExists)
                {
                    wb = excel.Workbooks.Open(path);
                    ws = (Worksheet)wb.Sheets[1];
                }
                else
                {
                    wb = excel.Workbooks.Add();
                    ws = (Worksheet)wb.Sheets[1];

                    ws.Cells[1, 1] = "ФИО";
                    ws.Cells[1, 2] = "Город";
                    ws.Cells[1, 3] = "Пол";
                    ws.Cells[1, 4] = "Языки программирования";

                    ws.Range["A1:D1"].Font.Bold = true;
                    ws.Range["A1:D1"].HorizontalAlignment = XlHAlign.xlHAlignCenter;
                    ws.Range["A1:D1"].Borders.LineStyle = XlLineStyle.xlContinuous;

                    ws.Columns["A"].ColumnWidth = 25;
                    ws.Columns["B"].ColumnWidth = 20;
                    ws.Columns["C"].ColumnWidth = 15;
                    ws.Columns["D"].ColumnWidth = 30;
                }

                int lastRow = ws.Cells[ws.Rows.Count, 1].End[XlDirection.xlUp].Row;

                int startRow;

                if (lastRow == 1 && ws.Cells[1, 1].Value == null)
                    startRow = 1;
                else
                    startRow = lastRow + 1;

                for (int i = 0; i < usersList.Count; i++)
                {
                    ws.Cells[startRow + i, 1] = usersList[i].Fio;
                    ws.Cells[startRow + i, 2] = usersList[i].Sity;
                    ws.Cells[startRow + i, 3] = usersList[i].Pol;
                    ws.Cells[startRow + i, 4] = usersList[i].Language;

                    ws.Range[$"A{startRow + i}:D{startRow + i}"].Borders.LineStyle = XlLineStyle.xlContinuous;

                    ws.Rows[startRow + i].AutoFit();
                }

                if (fileExists)
                    wb.Save();
                else
                    wb.SaveAs(path);

                wb.Close(false);
                excel.Quit();

                usersList.Clear();

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = path,
                    UseShellExecute = true
                });

                MessageBox.Show("Все пользователи успешно экспортированы!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
            finally
            {
                if (ws != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(ws);
                if (wb != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(wb);
                if (excel != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(excel);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //soedinenie();
            MyLoad();
        }

        private void SaveUserToDb(User user)
        {
            try
            {
                string sql = "INSERT INTO users (fio, city, pol, language) VALUES (@fio, @city, @pol, @language)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("fio", user.Fio);
                    cmd.Parameters.AddWithValue("city", user.Sity);
                    cmd.Parameters.AddWithValue("pol", user.Pol);
                    cmd.Parameters.AddWithValue("language", user.Language);

                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка записи в БД: " + ex.Message);
            }
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Form2 form = new Form2(conn);
            form.ShowDialog();
        }
    }

}