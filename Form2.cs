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
    public partial class Form2 : Form
    {
        Repoz _rep = new Repoz();
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = _rep.readSQL<Tovar>("select * from tovar;");
            }
            catch
            {

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = _rep.readSQL<Tovar>($"Select * from Tovar WHERE lower (name) Like '%{textBox1.Text.ToLower()}%'");
            }
            catch
            {

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.DataSource = _rep.readSQL<Tovar>($"Select * from Tovar WHERE lower (category) Like '%{comboBox1.Text.ToLower()}%'");
            }
            catch
            {

            }
        }
    }
}
