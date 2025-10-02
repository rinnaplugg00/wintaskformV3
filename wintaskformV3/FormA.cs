using System;
using System.Drawing;
using System.Windows.Forms;

namespace LevelsProject
{
    public class FormA : Form
    {
        private Label lblSize;

        public FormA()
        {
            this.Text = "Уровень A";
            this.Size = new Size(400, 300);
            this.StartPosition = FormStartPosition.CenterScreen;

            lblSize = new Label() { Location = new Point(10, 10), AutoSize = true };
            this.Controls.Add(lblSize);

            this.Resize += (s, e) => UpdateLabel();
            this.ResizeEnd += (s, e) => MessageBox.Show($"Новый размер: {this.Width}x{this.Height}");
            UpdateLabel();
        }

        private void UpdateLabel()
        {
            lblSize.Text = $"Текущий размер: {this.Width}x{this.Height}";
        }
    }
}
