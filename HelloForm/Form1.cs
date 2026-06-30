namespace HelloForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Test");
        }

        private void saveDate(object sender, EventArgs e)
        {
            MessageBox.Show(dateTimePicker1.Text);
        }

        private void Form1_Click(object sender, EventArgs e)
        {

        }

        private void Working(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            int a = 5;
            int b = 8;
            int c = a * b;
            MessageBox.Show(c.ToString());
        }
    }
}
