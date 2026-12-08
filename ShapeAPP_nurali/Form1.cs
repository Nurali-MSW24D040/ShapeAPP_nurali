using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ShapeAPP_nurali
{
    public partial class Form1 : Form
    {
        private Bitmap drawingBitmap;
        private Graphics bmpGraphics;
        private Pen drawingPen;

        private bool isDrawing = false;
        private Point startPoint;
        private Point currentPoint;

        private string selectedTool = "Чөлөөт зураг";

        public Form1()
        {
            InitializeComponent();

            drawingPen = new Pen(Color.Black, 3);
            drawingPen.StartCap = LineCap.Round;
            drawingPen.EndCap = LineCap.Round;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Зурах хэрэгслүүд
            comboBox1.Items.Clear();
            comboBox1.Items.Add("Чөлөөт зураг");
            comboBox1.Items.Add("Шулуун");
            comboBox1.Items.Add("Дөрвөлжин");
            comboBox1.Items.Add("Дугуй");
            comboBox1.Items.Add("Зууван");
            comboBox1.Items.Add("Баллуур");

            comboBox1.SelectedIndex = 0;

            // Үзгийн хэмжээ
            numericUpDown1.Minimum = 1;
            numericUpDown1.Maximum = 30;
            numericUpDown1.Value = 3;

            // Зургийн талбар
            CreateBitmap();

            // Event холбох
            panelCanvas.Paint += panelCanvas_Paint;
            panelCanvas.MouseDown += panelCanvas_MouseDown;
            panelCanvas.MouseMove += panelCanvas_MouseMove;
            panelCanvas.MouseUp += panelCanvas_MouseUp;
            panelCanvas.Resize += panelCanvas_Resize;

            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            numericUpDown1.ValueChanged += numericUpDown1_ValueChanged;

            button1.Text = "Цэвэрлэх";
            button1.Click += button1_Click;

            buttonColor.Text = "Өнгө сонгох";
            buttonColor.Click += buttonColor_Click;
        }

        // Bitmap үүсгэх
        private void CreateBitmap()
        {
            if (panelCanvas.Width <= 0 || panelCanvas.Height <= 0)
                return;

            drawingBitmap = new Bitmap(
                panelCanvas.Width,
                panelCanvas.Height);

            bmpGraphics = Graphics.FromImage(drawingBitmap);
            bmpGraphics.SmoothingMode = SmoothingMode.AntiAlias;
            bmpGraphics.Clear(Color.White);

            panelCanvas.Invalidate();
        }

        // Зургийн талбарын хэмжээ өөрчлөгдөх
        private void panelCanvas_Resize(object sender, EventArgs e)
        {
            if (panelCanvas.Width <= 0 || panelCanvas.Height <= 0)
                return;

            Bitmap newBitmap = new Bitmap(
                panelCanvas.Width,
                panelCanvas.Height);

            using (Graphics g = Graphics.FromImage(newBitmap))
            {
                g.Clear(Color.White);

                if (drawingBitmap != null)
                {
                    g.DrawImage(drawingBitmap, 0, 0);
                }
            }

            bmpGraphics?.Dispose();
            drawingBitmap?.Dispose();

            drawingBitmap = newBitmap;
            bmpGraphics = Graphics.FromImage(drawingBitmap);
            bmpGraphics.SmoothingMode = SmoothingMode.AntiAlias;

            panelCanvas.Invalidate();
        }

        // Зургийг дэлгэцэнд харуулах
        private void panelCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (drawingBitmap != null)
            {
                e.Graphics.DrawImage(drawingBitmap, 0, 0);
            }

            // Дүрсийг урьдчилан харуулах
            if (isDrawing &&
                selectedTool != "Чөлөөт зураг" &&
                selectedTool != "Баллуур")
            {
                using (Pen previewPen = new Pen(
                    drawingPen.Color,
                    drawingPen.Width))
                {
                    previewPen.DashStyle = DashStyle.Dash;
                    DrawShape(
                        e.Graphics,
                        previewPen,
                        startPoint,
                        currentPoint);
                }
            }
        }

        // Хулганын товч дарах
        private void panelCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                startPoint = e.Location;
                currentPoint = e.Location;
            }
        }

        // Хулгана хөдөлгөх
        private void panelCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing)
                return;

            if (selectedTool == "Чөлөөт зураг" ||
                selectedTool == "Баллуур")
            {
                using (Pen tempPen = GetCurrentPen())
                {
                    bmpGraphics.DrawLine(
                        tempPen,
                        startPoint,
                        e.Location);
                }

                startPoint = e.Location;
            }

            currentPoint = e.Location;
            panelCanvas.Invalidate();
        }

        // Хулганын товч суллах
        private void panelCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing)
                return;

            currentPoint = e.Location;

            if (selectedTool != "Чөлөөт зураг" &&
                selectedTool != "Баллуур")
            {
                DrawShape(
                    bmpGraphics,
                    drawingPen,
                    startPoint,
                    currentPoint);
            }

            isDrawing = false;
            panelCanvas.Invalidate();
        }

        // Сонгосон дүрсийг зурах
        private void DrawShape(
            Graphics g,
            Pen pen,
            Point start,
            Point end)
        {
            int x = Math.Min(start.X, end.X);
            int y = Math.Min(start.Y, end.Y);

            int width = Math.Abs(end.X - start.X);
            int height = Math.Abs(end.Y - start.Y);

            Rectangle rect = new Rectangle(
                x, y, width, height);

            switch (selectedTool)
            {
                case "Шулуун":
                    g.DrawLine(pen, start, end);
                    break;

                case "Дөрвөлжин":
                    g.DrawRectangle(pen, rect);
                    break;

                case "Дугуй":
                    int diameter = Math.Min(width, height);

                    Rectangle circle = new Rectangle(
                        x, y, diameter, diameter);

                    g.DrawEllipse(pen, circle);
                    break;

                case "Зууван":
                    g.DrawEllipse(pen, rect);
                    break;
            }
        }

        // Баллуурын үзэг
        private Pen GetCurrentPen()
        {
            if (selectedTool == "Баллуур")
            {
                return new Pen(
                    Color.White,
                    Math.Max(10, drawingPen.Width * 4));
            }

            return new Pen(
                drawingPen.Color,
                drawingPen.Width);
        }

        // Хэрэгсэл сонгох
        private void comboBox1_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                selectedTool = comboBox1.SelectedItem.ToString();
            }
        }

        // Үзгийн өргөн тохируулах
        private void numericUpDown1_ValueChanged(
            object sender, EventArgs e)
        {
            drawingPen.Width = (float)numericUpDown1.Value;
        }

        // Өнгө сонгох
        private void buttonColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                drawingPen.Color = colorDialog1.Color;

                // Өнгө сонгосны дараа баллуур биш бол
                // чөлөөт зураг сонгоно
                comboBox1.SelectedIndex = 0;
            }
        }

        // Зургийг цэвэрлэх
        private void button1_Click(object sender, EventArgs e)
        {
            if (bmpGraphics != null)
            {
                bmpGraphics.Clear(Color.White);
                panelCanvas.Invalidate();
            }
        }

        // Санах ой чөлөөлөх
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            bmpGraphics?.Dispose();
            drawingBitmap?.Dispose();
            drawingPen?.Dispose();

            base.OnFormClosing(e);
        }
    }
}
