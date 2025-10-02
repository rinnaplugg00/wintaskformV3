using System;
using System.Drawing;
using System.Windows.Forms;

namespace LevelsProject
{
    public class FormB : Form
    {
        private Button btn;
        private Random rnd = new Random();
        private DateTime lastClickTime;

        public FormB()
        {
            this.Text = "Уровень B";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            btn = new Button()
            {
                Text = "Двойной клик по кнопке",
                Location = new Point(100, 100),
                Size = new Size(200, 50),
                UseVisualStyleBackColor = false,   // убираем автоперекрашивание
                BackColor = SystemColors.Control   // делаем как у формы
            };
            this.Controls.Add(btn);

            // Отслеживаем клики вручную
            btn.MouseDown += Btn_MouseDown;
        }

        private void Btn_MouseDown(object sender, MouseEventArgs e)
        {
            if ((DateTime.Now - lastClickTime).TotalMilliseconds <= SystemInformation.DoubleClickTime)
            {
                // Меняем только фон формы
                this.BackColor = Color.FromArgb(
                    rnd.Next(256), rnd.Next(256), rnd.Next(256));
            }

            lastClickTime = DateTime.Now;
        }
    }
}
