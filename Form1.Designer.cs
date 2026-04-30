namespace SimplePaint
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pnlCanvasHolder = new Panel();
            picCanvas = new PictureBox();
            lblAppName = new Label();
            groupBox1 = new GroupBox();
            btnRectangle = new Button();
            btnLine = new Button();
            btnCircle = new Button();
            groupBox2 = new GroupBox();
            cmbColor = new ComboBox();
            groupBox3 = new GroupBox();
            trbLineWidth = new TrackBar();
            btnOpenFile = new Button();
            btnSaveFile = new Button();
            btnCloseUp = new Button();
            btnCloseDown = new Button();
            trbCloseUpDown = new TrackBar();
            pnlCanvasHolder.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picCanvas).BeginInit();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trbLineWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trbCloseUpDown).BeginInit();
            SuspendLayout();
            // 
            // pnlCanvasHolder
            // 
            pnlCanvasHolder.AutoScroll = true;
            pnlCanvasHolder.BackColor = Color.DarkGray;
            pnlCanvasHolder.BorderStyle = BorderStyle.Fixed3D;
            pnlCanvasHolder.Controls.Add(picCanvas);
            pnlCanvasHolder.Location = new Point(12, 192);
            pnlCanvasHolder.Name = "pnlCanvasHolder";
            pnlCanvasHolder.Size = new Size(960, 550);
            pnlCanvasHolder.TabIndex = 10;
            // 
            // picCanvas
            // 
            picCanvas.BackColor = Color.White;
            picCanvas.Location = new Point(0, 0);
            picCanvas.Name = "picCanvas";
            picCanvas.Size = new Size(960, 557);
            picCanvas.SizeMode = PictureBoxSizeMode.StretchImage;
            picCanvas.TabIndex = 0;
            picCanvas.TabStop = false;
            // 
            // lblAppName
            // 
            lblAppName.AutoSize = true;
            lblAppName.Font = new Font("맑은 고딕", 28F, FontStyle.Bold);
            lblAppName.ForeColor = Color.FromArgb(10, 10, 192);
            lblAppName.Location = new Point(30, 20);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(249, 51);
            lblAppName.TabIndex = 1;
            lblAppName.Text = "Simple Paint";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRectangle);
            groupBox1.Controls.Add(btnLine);
            groupBox1.Controls.Add(btnCircle);
            groupBox1.Location = new Point(32, 74);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(286, 112);
            groupBox1.TabIndex = 2;
            groupBox1.TabStop = false;
            groupBox1.Text = "도형 선택";
            // 
            // btnRectangle
            // 
            btnRectangle.BackColor = Color.White;
            btnRectangle.Image = (Image)resources.GetObject("btnRectangle.Image");
            btnRectangle.Location = new Point(99, 27);
            btnRectangle.Name = "btnRectangle";
            btnRectangle.Size = new Size(85, 68);
            btnRectangle.TabIndex = 4;
            btnRectangle.Text = "사각형";
            btnRectangle.TextAlign = ContentAlignment.BottomCenter;
            btnRectangle.UseVisualStyleBackColor = false;
            // 
            // btnLine
            // 
            btnLine.BackColor = Color.White;
            btnLine.Image = (Image)resources.GetObject("btnLine.Image");
            btnLine.Location = new Point(8, 27);
            btnLine.Name = "btnLine";
            btnLine.Size = new Size(85, 68);
            btnLine.TabIndex = 3;
            btnLine.Text = "직선";
            btnLine.TextAlign = ContentAlignment.BottomCenter;
            btnLine.UseVisualStyleBackColor = false;
            // 
            // btnCircle
            // 
            btnCircle.BackColor = Color.White;
            btnCircle.Image = (Image)resources.GetObject("btnCircle.Image");
            btnCircle.Location = new Point(189, 27);
            btnCircle.Name = "btnCircle";
            btnCircle.Size = new Size(85, 68);
            btnCircle.TabIndex = 2;
            btnCircle.Text = "원";
            btnCircle.TextAlign = ContentAlignment.BottomCenter;
            btnCircle.UseVisualStyleBackColor = false;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbColor);
            groupBox2.Location = new Point(324, 74);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(223, 43);
            groupBox2.TabIndex = 3;
            groupBox2.TabStop = false;
            groupBox2.Text = "색 선택";
            // 
            // cmbColor
            // 
            cmbColor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbColor.Items.AddRange(new object[] { "Black 검정", "Red 빨강", "Blue 파랑", "Green 녹색" });
            cmbColor.Location = new Point(6, 15);
            cmbColor.Name = "cmbColor";
            cmbColor.Size = new Size(210, 23);
            cmbColor.TabIndex = 0;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(trbLineWidth);
            groupBox3.Location = new Point(324, 118);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(223, 68);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "선 두께";
            // 
            // trbLineWidth
            // 
            trbLineWidth.Location = new Point(7, 18);
            trbLineWidth.Name = "trbLineWidth";
            trbLineWidth.Size = new Size(209, 45);
            trbLineWidth.TabIndex = 0;
            // 
            // btnOpenFile
            // 
            btnOpenFile.BackColor = Color.FromArgb(255, 255, 192);
            btnOpenFile.Font = new Font("맑은 고딕", 24F, FontStyle.Bold);
            btnOpenFile.Location = new Point(553, 81);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(110, 100);
            btnOpenFile.TabIndex = 5;
            btnOpenFile.Text = "열기";
            btnOpenFile.UseVisualStyleBackColor = false;
            // 
            // btnSaveFile
            // 
            btnSaveFile.BackColor = Color.FromArgb(0, 192, 0);
            btnSaveFile.Font = new Font("맑은 고딕", 24F, FontStyle.Bold);
            btnSaveFile.Location = new Point(666, 81);
            btnSaveFile.Name = "btnSaveFile";
            btnSaveFile.Size = new Size(110, 100);
            btnSaveFile.TabIndex = 6;
            btnSaveFile.Text = "저장";
            btnSaveFile.UseVisualStyleBackColor = false;
            // 
            // btnCloseUp
            // 
            btnCloseUp.BackColor = Color.White;
            btnCloseUp.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold);
            btnCloseUp.Location = new Point(751, 750);
            btnCloseUp.Name = "btnCloseUp";
            btnCloseUp.Size = new Size(43, 40);
            btnCloseUp.TabIndex = 7;
            btnCloseUp.Text = "+";
            btnCloseUp.UseVisualStyleBackColor = false;
            // 
            // btnCloseDown
            // 
            btnCloseDown.BackColor = Color.White;
            btnCloseDown.Font = new Font("맑은 고딕", 15.75F, FontStyle.Bold);
            btnCloseDown.Location = new Point(929, 749);
            btnCloseDown.Name = "btnCloseDown";
            btnCloseDown.Size = new Size(43, 40);
            btnCloseDown.TabIndex = 8;
            btnCloseDown.Text = "-";
            btnCloseDown.UseVisualStyleBackColor = false;
            // 
            // trbCloseUpDown
            // 
            trbCloseUpDown.Location = new Point(800, 758);
            trbCloseUpDown.Name = "trbCloseUpDown";
            trbCloseUpDown.Size = new Size(123, 45);
            trbCloseUpDown.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(984, 805);
            Controls.Add(pnlCanvasHolder);
            Controls.Add(trbCloseUpDown);
            Controls.Add(btnCloseDown);
            Controls.Add(btnCloseUp);
            Controls.Add(btnSaveFile);
            Controls.Add(btnOpenFile);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(lblAppName);
            Name = "Form1";
            Text = "Simple Paint";
            pnlCanvasHolder.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picCanvas).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trbLineWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)trbCloseUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlCanvasHolder;
        private PictureBox picCanvas;
        private Label lblAppName;
        private GroupBox groupBox1;
        private Button btnRectangle;
        private Button btnLine;
        private Button btnCircle;
        private GroupBox groupBox2;
        private ComboBox cmbColor;
        private GroupBox groupBox3;
        private TrackBar trbLineWidth;
        private Button btnOpenFile;
        private Button btnSaveFile;
        private Button btnCloseUp;
        private Button btnCloseDown;
        private TrackBar trbCloseUpDown;
    }
}