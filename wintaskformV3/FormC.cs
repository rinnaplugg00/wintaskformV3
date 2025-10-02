using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LevelsProject
{
    public class FormC : Form
    {
        private bool isHover = false;
        private Color normalColor = Color.PaleVioletRed;
        private Color hoverColor = Color.Coral;
        private GraphicsPath heartPath;
        private Button closeBtn;

        public FormC()
        {
            this.Text = "Уровень C";
            this.Size = new Size(400, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.DoubleBuffered = true;

            // кнопка "закрыть"
            closeBtn = new Button()
            {
                Text = "X",
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.DarkRed,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(30, 30),
                Location = new Point(this.ClientSize.Width - 35, 5),
                TabStop = false
            };
            closeBtn.FlatAppearance.BorderSize = 0;
            closeBtn.Click += (s, e) => this.Close();
            this.Controls.Add(closeBtn);

            // чтобы кнопка не съезжала при ресайзе
            closeBtn.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            this.MouseEnter += (s, e) => { isHover = true; Invalidate(); };
            this.MouseLeave += (s, e) => { isHover = false; Invalidate(); };
            this.Resize += (s, e) => MakeHeart();
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.Escape) this.Close(); };

            MakeHeart();
        }

        private void MakeHeart()
        {
            int w = this.ClientSize.Width;
            int h = this.ClientSize.Height;

            heartPath = new GraphicsPath();

            PointF[] points = new PointF[200];
            int idx = 0;

            for (int i = 0; i < 200; i++)
            {
                double t = Math.PI * 2 * i / 200;

                double x = 16 * Math.Pow(Math.Sin(t), 3);
                double y = 13 * Math.Cos(t) - 5 * Math.Cos(2 * t) - 2 * Math.Cos(3 * t) - Math.Cos(4 * t);

                float px = (float)(w / 2 + x * (w / 32));
                float py = (float)(h / 2 - y * (h / 32));

                points[idx++] = new PointF(px, py);
            }

            heartPath.AddPolygon(points);
            this.Region = new Region(heartPath);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (heartPath == null) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Brush br = new SolidBrush(isHover ? hoverColor : normalColor))
            {
                e.Graphics.FillPath(br, heartPath);
            }
            using (Pen pen = new Pen(Color.White, 2))
            {
                e.Graphics.DrawPath(pen, heartPath);
            }
        }
    }
}
