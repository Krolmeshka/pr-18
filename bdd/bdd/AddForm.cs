using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace bdd
{
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AddBtn_Click(object sender, EventArgs e)
        {
            Form1 main = this.Owner as Form1;
            if (main != null)
            {
                string phoneStr = new string(tbPhone.Text.Where(char.IsDigit).ToArray());
                if (phoneStr.Length == 0)
                {
                    MessageBox.Show("Введите номер телефона!");
                    return;
                }

                string dbPath = @"C:\Users\krolm\Desktop\test.accdb";
                string connStr = "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=" + dbPath;

                try
                {
                    using (var conn = new System.Data.OleDb.OleDbConnection(connStr))
                    {
                        conn.Open();
                        string sql = "INSERT INTO contacts (name, phone, [e-mail], img) VALUES (@name, @phone, @email, @img)";
                        var cmd = new System.Data.OleDb.OleDbCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@name", tbName.Text);
                        cmd.Parameters.AddWithValue("@phone", int.Parse(phoneStr));
                        cmd.Parameters.AddWithValue("@email", tbMail.Text);
                        cmd.Parameters.AddWithValue("@img", tbPhoto.Text);
                        cmd.ExecuteNonQuery();
                    }

                    main.contactsTableAdapter.Fill(main.testDataSet.contacts);
                    main.dataGridView1.Refresh();

                    tbName.Text = "";
                    tbPhone.Text = "";
                    tbMail.Text = "";
                    tbPhoto.Text = "";

                    MessageBox.Show("Добавлено!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }

            }
        
        }


        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void tbPhone_Click(object sender, EventArgs e)
        {

        }

        private void AddForm_Load(object sender, EventArgs e)
        {

        }
    }
}
