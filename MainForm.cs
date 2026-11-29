using System;
using System.Drawing;
using System.Media;
using System.Windows.Forms;
using FlappyBird.Game;

namespace FlappyBird
{
    /// <summary>
    /// Ana oyun penceresi. Klavye olaylarını alır, Timer ile oyun döngüsünü çalıştırır
    /// ve GameEngine'in durumunu ekrana yansıtır.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly GameEngine _game = new GameEngine();

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            cmbDifficulty.DataSource = Enum.GetValues(typeof(Difficulty));
            cmbDifficulty.SelectedItem = Difficulty.Normal;

            _game.ScoreChanged += Game_ScoreChanged;
            _game.GameEnded += Game_GameEnded;

            UpdateInfoLabels();
            gameTimer.Start();
        }

        // ---------------- Oyun döngüsü ----------------

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            _game.Tick();
            UpdateInfoLabels();
            canvas.Invalidate(); // Paint olayını tetikler
        }

        private void canvas_Paint(object sender, PaintEventArgs e)
        {
            GameRenderer.Draw(e.Graphics, _game);
        }

        // ---------------- Klavye ve fare ----------------

        private void MainForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Space:
                case Keys.W:
                    _game.Flap();
                    break;

                case Keys.P:
                    _game.TogglePause();
                    break;

                case Keys.Enter:
                case Keys.R:
                    if (_game.State == GameState.GameOver)
                        _game.NewGame();
                    break;

                default:
                    return; // Diğer tuşları işlemeden bırak
            }

            // Tuşun butonlara vs. ulaşmasını engelle (Space'in butona tıklamaması için)
            e.Handled = true;
            e.SuppressKeyPress = true;
        }

        private void canvas_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                _game.Flap();
        }

        // ---------------- Butonlar ----------------

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            _game.NewGame();
            ReturnFocusToGame();
        }

        private void btnPause_Click(object sender, EventArgs e)
        {
            _game.TogglePause();
            ReturnFocusToGame();
        }

        private void cmbDifficulty_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDifficulty.SelectedItem is Difficulty)
            {
                _game.SetDifficulty((Difficulty)cmbDifficulty.SelectedItem);
                ReturnFocusToGame();
            }
        }

        /// <summary>Buton/ComboBox odağı almasın ki Space tuşu oyuna gitsin.</summary>
        private void ReturnFocusToGame()
        {
            ActiveControl = null;
            Focus();
        }

        // ---------------- Oyun olayları ----------------

        private void Game_ScoreChanged(object sender, EventArgs e)
        {
            if (_game.Score > 0)
                SystemSounds.Asterisk.Play(); // Basit ses efekti
        }

        private void Game_GameEnded(object sender, EventArgs e)
        {
            SystemSounds.Hand.Play();
        }

        private void UpdateInfoLabels()
        {
            lblScore.Text = "Skor: " + _game.Score;
            lblHighScore.Text = "En Yüksek: " + _game.HighScore;
            lblLevel.Text = "Seviye: " + _game.Level;
            lblSpeed.Text = "Hız: " + _game.Speed.ToString("0.0");

            string status;
            Color color;
            switch (_game.State)
            {
                case GameState.Running: status = "Oynanıyor"; color = Color.LightGreen; break;
                case GameState.Paused: status = "Duraklatıldı"; color = Color.Khaki; break;
                case GameState.GameOver: status = "Game Over"; color = Color.Salmon; break;
                default: status = "Hazır"; color = Color.LightSkyBlue; break;
            }
            lblStatus.Text = "Durum: " + status;
            lblStatus.ForeColor = color;
            btnPause.Text = _game.State == GameState.Paused ? "Devam (P)" : "Duraklat (P)";
        }
    }
}
