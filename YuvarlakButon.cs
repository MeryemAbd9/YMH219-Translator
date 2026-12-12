using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace YMH219_Translator
{
    // Kenarları yumuşak (anti-aliased) çizilen yuvarlak buton
    public class YuvarlakButon : Button
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int KoseYaricapi { get; set; } = 12;

        private bool fareUstunde = false;

        public YuvarlakButon()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            fareUstunde = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            fareUstunde = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Parent?.BackColor ?? Color.White);

            Color renk = BackColor;
            if (!Enabled)
                renk = ControlPaint.Light(BackColor, 0.5f);
            else if (fareUstunde)
                renk = ControlPaint.Light(BackColor, 0.15f);

            int d = Math.Min(KoseYaricapi * 2, Math.Min(Width, Height));
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);

            using GraphicsPath yol = new GraphicsPath();
            yol.AddArc(r.X, r.Y, d, d, 180, 90);
            yol.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            yol.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            yol.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            yol.CloseFigure();

            using SolidBrush firca = new SolidBrush(renk);
            g.FillPath(firca, yol);

            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}