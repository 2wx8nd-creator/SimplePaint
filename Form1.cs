using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace SimplePaint
{
    public partial class Form1 : Form
    {
        enum ToolType { Line, Rectangle, Circle }

        private Bitmap canvasBitmap;
        private Graphics canvasGraphics;

        private bool isDrawing = false;
        private Point startPoint;
        private Point endPoint;

        private ToolType currentTool = ToolType.Line;
        private Color currentColor = Color.Black;
        private int currentLineWidth = 2;

        private float zoomScale = 1.0f;

        public Form1()
        {
            InitializeComponent();

            ResetCanvas(960, 557);

            // 마우스 및 그리기 관련 이벤트
            picCanvas.MouseDown += PicCanvas_MouseDown;
            picCanvas.MouseMove += PicCanvas_MouseMove;
            picCanvas.MouseUp += PicCanvas_MouseUp;
            picCanvas.Paint += PicCanvas_Paint;

            // Ctrl + 마우스 휠 이벤트 추가
            picCanvas.MouseWheel += PicCanvas_MouseWheel;

            // 도구 선택 버튼
            btnLine.Click += (s, e) => currentTool = ToolType.Line;
            btnRectangle.Click += (s, e) => currentTool = ToolType.Rectangle;
            btnCircle.Click += (s, e) => currentTool = ToolType.Circle;

            // 파일 제어
            btnOpenFile.Click += btnOpenFile_Click;
            btnSaveFile.Click += btnSaveFile_Click;

            // 확대 축소 제어
            btnCloseUp.Click += btnCloseUp_Click;
            btnCloseDown.Click += btnCloseDown_Click;
            trbCloseUpDown.Scroll += trbCloseUpDown_Scroll;

            trbCloseUpDown.Minimum = 1;
            trbCloseUpDown.Maximum = 50;
            trbCloseUpDown.Value = 10;

            // 색상 및 두께 설정
            cmbColor.SelectedIndexChanged += cmbColor_SelectedIndexChanged;
            cmbColor.SelectedIndex = 0;

            trbLineWidth.Scroll += (s, e) => currentLineWidth = trbLineWidth.Value;
            trbLineWidth.Minimum = 1;
            trbLineWidth.Maximum = 20;
            trbLineWidth.Value = 2;
        }

        private void ResetCanvas(int width, int height)
        {
            if (canvasBitmap != null) canvasBitmap.Dispose();

            canvasBitmap = new Bitmap(width, height);
            canvasGraphics = Graphics.FromImage(canvasBitmap);
            canvasGraphics.SmoothingMode = SmoothingMode.AntiAlias;
            canvasGraphics.Clear(Color.White);

            picCanvas.Image = canvasBitmap;
            ApplyZoom();
        }

        private Point GetScaledPoint(Point p)
        {
            return new Point((int)(p.X / zoomScale), (int)(p.Y / zoomScale));
        }

        // Ctrl + 마우스 휠 핸들러
        private void PicCanvas_MouseWheel(object sender, MouseEventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
            {
                // 휠 방향 확인 (e.Delta > 0 이면 위로 돌림/확대)
                int delta = e.Delta > 0 ? 1 : -1;
                int newValue = trbCloseUpDown.Value + delta;

                // 트랙바 범위 내에서만 변경
                if (newValue >= trbCloseUpDown.Minimum && newValue <= trbCloseUpDown.Maximum)
                {
                    trbCloseUpDown.Value = newValue;
                    ApplyZoom();
                }

                // 휠 동작 시 패널 스크롤바가 움직이지 않도록 처리
                if (e is HandledMouseEventArgs he)
                {
                    he.Handled = true;
                }
            }
        }

        private void PicCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            // 그림을 그릴 때 PictureBox에 포커스를 주어야 휠 이벤트가 즉시 작동함
            picCanvas.Focus();

            isDrawing = true;
            startPoint = GetScaledPoint(e.Location);
            endPoint = startPoint;
        }

        private void PicCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            endPoint = GetScaledPoint(e.Location);
            picCanvas.Invalidate();
        }

        private void PicCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            if (!isDrawing) return;
            isDrawing = false;
            endPoint = GetScaledPoint(e.Location);

            using (Pen pen = new Pen(currentColor, currentLineWidth))
            {
                DrawShape(canvasGraphics, pen, startPoint, endPoint);
            }
            picCanvas.Invalidate();
        }

        private void PicCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (!isDrawing) return;

            e.Graphics.ScaleTransform(zoomScale, zoomScale);
            using (Pen previewPen = new Pen(currentColor, currentLineWidth))
            {
                previewPen.DashStyle = DashStyle.Dash;
                DrawShape(e.Graphics, previewPen, startPoint, endPoint);
            }
        }

        private void DrawShape(Graphics g, Pen pen, Point p1, Point p2)
        {
            Rectangle rect = GetRectangle(p1, p2);
            switch (currentTool)
            {
                case ToolType.Line: g.DrawLine(pen, p1, p2); break;
                case ToolType.Rectangle: g.DrawRectangle(pen, rect); break;
                case ToolType.Circle: g.DrawEllipse(pen, rect); break;
            }
        }

        private Rectangle GetRectangle(Point p1, Point p2)
        {
            return new Rectangle(Math.Min(p1.X, p2.X), Math.Min(p1.Y, p2.Y),
                                 Math.Abs(p1.X - p2.X), Math.Abs(p1.Y - p2.Y));
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "이미지 파일|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    using (Image tempImg = Image.FromFile(ofd.FileName))
                    {
                        int newW = Math.Max(tempImg.Width, 960);
                        int newH = Math.Max(tempImg.Height, 557);
                        ResetCanvas(newW, newH);
                        canvasGraphics.DrawImage(tempImg, 0, 0);
                    }
                    picCanvas.Invalidate();
                }
            }
        }

        private void ApplyZoom()
        {
            zoomScale = trbCloseUpDown.Value / 10.0f;

            picCanvas.Width = (int)(canvasBitmap.Width * zoomScale);
            picCanvas.Height = (int)(canvasBitmap.Height * zoomScale);

            picCanvas.Invalidate();
        }

        private void btnCloseUp_Click(object sender, EventArgs e)
        {
            if (trbCloseUpDown.Value < trbCloseUpDown.Maximum)
            {
                trbCloseUpDown.Value++;
                ApplyZoom();
            }
        }

        private void btnCloseDown_Click(object sender, EventArgs e)
        {
            if (trbCloseUpDown.Value > trbCloseUpDown.Minimum)
            {
                trbCloseUpDown.Value--;
                ApplyZoom();
            }
        }

        private void trbCloseUpDown_Scroll(object sender, EventArgs e) => ApplyZoom();

        private void cmbColor_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cmbColor.SelectedIndex)
            {
                case 0: currentColor = Color.Black; break;
                case 1: currentColor = Color.Red; break;
                case 2: currentColor = Color.Blue; break;
                case 3: currentColor = Color.Green; break;
            }
        }

        private void btnSaveFile_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG 파일|*.png|JPEG 파일|*.jpg|모든 파일|*.*";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    canvasBitmap.Save(sfd.FileName);
                    MessageBox.Show("저장되었습니다.");
                }
            }
        }
    }
}