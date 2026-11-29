namespace FlappyBird
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.gameTimer = new System.Windows.Forms.Timer(this.components);
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.lblLevel = new System.Windows.Forms.Label();
            this.lblHighScore = new System.Windows.Forms.Label();
            this.lblScore = new System.Windows.Forms.Label();
            this.cmbDifficulty = new System.Windows.Forms.ComboBox();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.canvas = new FlappyBird.GameCanvas();
            this.panelTop.SuspendLayout();
            this.SuspendLayout();
            //
            // gameTimer
            //
            this.gameTimer.Interval = 20;
            this.gameTimer.Tick += new System.EventHandler(this.gameTimer_Tick);
            //
            // panelTop
            //
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.panelTop.Controls.Add(this.lblStatus);
            this.panelTop.Controls.Add(this.lblSpeed);
            this.panelTop.Controls.Add(this.lblLevel);
            this.panelTop.Controls.Add(this.lblHighScore);
            this.panelTop.Controls.Add(this.lblScore);
            this.panelTop.Controls.Add(this.cmbDifficulty);
            this.panelTop.Controls.Add(this.btnPause);
            this.panelTop.Controls.Add(this.btnNewGame);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(400, 78);
            this.panelTop.TabIndex = 0;
            //
            // btnNewGame
            //
            this.btnNewGame.Location = new System.Drawing.Point(8, 8);
            this.btnNewGame.Name = "btnNewGame";
            this.btnNewGame.Size = new System.Drawing.Size(100, 28);
            this.btnNewGame.TabIndex = 0;
            this.btnNewGame.TabStop = false;
            this.btnNewGame.Text = "Yeni Oyun";
            this.btnNewGame.UseVisualStyleBackColor = true;
            this.btnNewGame.Click += new System.EventHandler(this.btnNewGame_Click);
            //
            // btnPause
            //
            this.btnPause.Location = new System.Drawing.Point(114, 8);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(100, 28);
            this.btnPause.TabIndex = 1;
            this.btnPause.TabStop = false;
            this.btnPause.Text = "Duraklat (P)";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            //
            // cmbDifficulty
            //
            this.cmbDifficulty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDifficulty.Location = new System.Drawing.Point(222, 10);
            this.cmbDifficulty.Name = "cmbDifficulty";
            this.cmbDifficulty.Size = new System.Drawing.Size(170, 23);
            this.cmbDifficulty.TabIndex = 2;
            this.cmbDifficulty.TabStop = false;
            this.cmbDifficulty.SelectedIndexChanged += new System.EventHandler(this.cmbDifficulty_SelectedIndexChanged);
            //
            // lblScore
            //
            this.lblScore.AutoSize = true;
            this.lblScore.ForeColor = System.Drawing.Color.White;
            this.lblScore.Location = new System.Drawing.Point(8, 46);
            this.lblScore.Name = "lblScore";
            this.lblScore.Text = "Skor: 0";
            //
            // lblHighScore
            //
            this.lblHighScore.AutoSize = true;
            this.lblHighScore.ForeColor = System.Drawing.Color.Gold;
            this.lblHighScore.Location = new System.Drawing.Point(70, 46);
            this.lblHighScore.Name = "lblHighScore";
            this.lblHighScore.Text = "En Yüksek: 0";
            //
            // lblLevel
            //
            this.lblLevel.AutoSize = true;
            this.lblLevel.ForeColor = System.Drawing.Color.White;
            this.lblLevel.Location = new System.Drawing.Point(160, 46);
            this.lblLevel.Name = "lblLevel";
            this.lblLevel.Text = "Seviye: 1";
            //
            // lblSpeed
            //
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.ForeColor = System.Drawing.Color.White;
            this.lblSpeed.Location = new System.Drawing.Point(226, 46);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Text = "Hız: 0";
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.LightGreen;
            this.lblStatus.Location = new System.Drawing.Point(290, 46);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Text = "Durum: Hazır";
            //
            // canvas
            //
            this.canvas.Location = new System.Drawing.Point(0, 78);
            this.canvas.Name = "canvas";
            this.canvas.Size = new System.Drawing.Size(400, 600);
            this.canvas.TabIndex = 1;
            this.canvas.Paint += new System.Windows.Forms.PaintEventHandler(this.canvas_Paint);
            this.canvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.canvas_MouseDown);
            //
            // MainForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(400, 678);
            this.Controls.Add(this.canvas);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "YMH219 - Flappy Bird";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MainForm_KeyDown);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Timer gameTimer;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnNewGame;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.ComboBox cmbDifficulty;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblHighScore;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Label lblStatus;
        private GameCanvas canvas;
    }
}
