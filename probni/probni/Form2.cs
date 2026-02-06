using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace probni
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private int clickCount = 0;
        private void button1_Click(object sender, EventArgs e)
        {
            clickCount++;

            

            // После 15-го тыка — бац, третья форма
            if (clickCount >= 15)
            {
                var form3 = new Form3(); // ← имя твоей третьей формы
                form3.Show();
                this.Hide();
                // this.Hide(); // раскомментируй, если хочешь скрыть текущую форму
            }
        }
    }
}
