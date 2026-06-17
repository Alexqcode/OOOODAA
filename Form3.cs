using OOOODAA.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOOODAA
{
    public partial class Form3 : Form
    {
        private Repoz _repoz = new();
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = _repoz.readSQL<Tovar>($"SELECT * FROM Tovar");
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox12_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                var chel = _repoz.ExecuteSql($"INSERT INTO products (id,art,name,ed,price,post,proiz,category,discount,kol_vo,opisanie,photo) VALUES ({textBox1.Text},'{textBox2.Text}','{textBox3.Text}','{textBox4.Text}',{textBox5.Text},'{textBox6.Text}','{textBox7.Text}','{textBox8.Text}',{textBox9.Text},{textBox10.Text},'{textBox11.Text}','{textBox12.Text}')");

                MessageBox.Show("Данный добавлены!");
            }

            catch
            {
                MessageBox.Show("Данные не добавлены");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                var chel = _repoz.ExecuteSql($"UPDATE Tovar SET art= '{textBox2.Text}',name = '{textBox3.Text}', ed = '{textBox4.Text}', price = {textBox5.Text}, post = '{textBox6.Text}', proiz = '{textBox7.Text}', category = '{textBox8.Text}', discount = {textBox9.Text}, kol_vo = {textBox10.Text}, opisanie = '{textBox11.Text}', photo = '{textBox12.Text}' Where id = {textBox1.Text}");
                dataGridView1.DataSource = _repoz.read<Tovar>();
                MessageBox.Show("Таблица обновлена");
            }
            catch
            {
                MessageBox.Show("Ошибка");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                var chel = _repoz.ExecuteSql($"DELETE FROM Tovar WHERE id = {textBox1.Text}");
                dataGridView1.DataSource = _repoz.readSQL<Tovar>($"SELECT * FROM Tovar");
                MessageBox.Show("Данные удалены");
            }
            catch
            {
                MessageBox.Show("Ошибка");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
