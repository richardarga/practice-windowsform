namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private int _count = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            _count++;
            counterLabel.Text = _count.ToString();
        }
    }
}
