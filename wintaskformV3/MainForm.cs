using System;
using System.Drawing;
using System.Windows.Forms;

namespace LevelsProject
{
    public class FormMain : Form
    {
        private Button btnA, btnB, btnC;

        public FormMain()
        {
            this.Text = "Выбор уровня";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Size = new Size(300, 200);

            btnA = new Button() { Text = "Уровень A", Location = new Point(50, 30), Size = new Size(200, 30) };
            btnB = new Button() { Text = "Уровень B", Location = new Point(50, 70), Size = new Size(200, 30) };
            btnC = new Button() { Text = "Уровень C", Location = new Point(50, 110), Size = new Size(200, 30) };

            btnA.Click += (s, e) => { new FormA().Show(); };
            btnB.Click += (s, e) => { new FormB().Show(); };
            btnC.Click += (s, e) => { new FormC().Show(); };

            this.Controls.AddRange(new Control[] { btnA, btnB, btnC });
        }
    }
}
