using System;
using System.Drawing;
using System.Windows.Forms;

namespace GameUI
{
    public partial class Form1 : Form
    {
        private int highScore = 0;
        private Label lblHighScore;
        private Label lblLastResult;

        public Form1()
        {
            InitializeComponent();
            SetupLauncherUI();
        }

        private void SetupLauncherUI()
        {
            // إخفاء الأزرار القديمة إن وجدت وبناء واجهة احترافية
            this.Controls.Clear();
            this.Text = "Super Mario Inspired - Launcher";
            this.Size = new Size(520, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(25, 32, 48);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Label lblTitle = new Label
            {
                Text = "SUPER MARIO INSPIRED",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.Gold,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 75
            };

            Label lblSubtitle = new Label
            {
                Text = "2D Platformer built with C#, OpenTK & HT-Engine",
                Font = new Font("Segoe UI", 10, FontStyle.Italic),
                ForeColor = Color.LightSkyBlue,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 70),
                Size = new Size(485, 25)
            };

            Label lblControls = new Label
            {
                Text = "Controls:\n• [A / D] or [Left / Right]: Move & Reflect\n• [W / Space / Up]: Jump (Stomp on Purple Enemies!)\n• [S / Down]: Fast Fall",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.WhiteSmoke,
                Location = new Point(65, 110),
                Size = new Size(390, 95)
            };

            lblHighScore = new Label
            {
                Text = "High Score: 0",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Color.LimeGreen,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 215),
                Size = new Size(485, 30)
            };

            lblLastResult = new Label
            {
                Text = "Ready to Play - 2 Levels Available",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Silver,
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(10, 248),
                Size = new Size(485, 25)
            };

            Button btnPlay = new Button
            {
                Text = "▶  START GAME",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                BackColor = Color.Crimson,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(145, 290),
                Size = new Size(215, 50),
                Cursor = Cursors.Hand
            };
            btnPlay.FlatAppearance.BorderSize = 0;
            btnPlay.Click += StartGame_Click;

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(lblControls);
            this.Controls.Add(lblHighScore);
            this.Controls.Add(lblLastResult);
            this.Controls.Add(btnPlay);
        }

        private void StartGame_Click(object sender, EventArgs e)
        {
            MarioGameController game = new MarioGameController();

            this.Hide();
            game.Run();
            this.Show();

            if (game.Score > highScore)
            {
                highScore = game.Score;
                lblHighScore.Text = $"High Score: {highScore}";
            }

            lblLastResult.Text = game.GameStatusMessage;
            MessageBox.Show(game.GameStatusMessage, "Super Mario Inspired", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // للإبقاء على التوافق مع أي ربط قديم في Designer
        private void button2_Click(object sender, EventArgs e) => StartGame_Click(sender, e);
    }
}