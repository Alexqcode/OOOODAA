using OOOODAA.Models;

namespace OOOODAA
{
    public partial class Form1 : Form
    {
        Repoz _rep = new Repoz();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                var _user = _rep.readSQL<User>($"select * from Users Where user_login='{textBox1.Text}'  and user_password='{textBox2.Text}'")[0];
                MessageBox.Show($"{_user.FullName}");
                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
            }
            catch
            {
                MessageBox.Show($"Неверный логин или парль!");
            }
        }
    }
}
