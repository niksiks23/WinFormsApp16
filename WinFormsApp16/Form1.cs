using System.Runtime.Serialization;

namespace WinFormsApp16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e, Person person)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            Person person = new Person { Name = textBox1.Text };
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Person person = new Person { SurName = textBox2.Text };
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            Person person = new Person { Date = dateTimePicker1.Value};
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Person person = new Person();
            string Name = textBox1.Text;
            string Surname= textBox2.Text;
            string Date = dateTimePicker1.Value.ToShortDateString();
            MessageBox.Show($"Ваше имя: {Name}, ваша фамилия: {Surname}, ваша дата: {Date}");

        }
    }
}
