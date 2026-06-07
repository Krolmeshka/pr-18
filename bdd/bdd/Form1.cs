using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bdd
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            string dbPath = @"C:\Users\krolm\Desktop\test.accdb";
            contactsTableAdapter.Connection.ConnectionString =
                "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=" + dbPath;
            this.contactsTableAdapter.Fill(this.testDataSet.contacts);
            dataGridView1.UserDeletingRow += dataGridView1_UserDeletingRow;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void SaveButton_Click(object sender, EventArgs e)
        {
    try
    {
        contactsTableAdapter.Connection.ConnectionString = 
            "Provider=Microsoft.ACE.OLEDB.16.0;Data Source=" + @"C:\Users\krolm\Desktop\test.accdb";
        contactsTableAdapter.Update(testDataSet.contacts);
        testDataSet.contacts.AcceptChanges();
        MessageBox.Show("Сохранено!");
    }
    catch (Exception ex)
    {
        MessageBox.Show("Ошибка: " + ex.Message);
    }
}

        private void dataGridView1_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            DialogResult dr = MessageBox.Show("Удалить запись?", "Удаление", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (dr == DialogResult.Cancel)
            {
                e.Cancel = true;
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddForm af = new AddForm();
            af.Owner = this;
            af.Show();

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
