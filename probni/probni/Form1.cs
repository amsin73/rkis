namespace probni
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Если кнопка в исходном состоянии — меняем на "НАЖАЛИ!!!"
            if (button1.Text == "Кнопочка" && button1.BackColor == Color.LawnGreen)
            {
                button1.Text = "НАЖАЛИ!!!";
                button1.BackColor = Color.Red;
            }
            // Если уже в состоянии "НАЖАЛИ!!!" — открываем форму
            else if (button1.Text == "НАЖАЛИ!!!" && button1.BackColor == Color.Red)
            {
                var form2 = new Form2();
                form2.Show();
                this.Hide();
                // this.Hide(); // опционально: скрыть первую форму
            }
        }


    }
}
