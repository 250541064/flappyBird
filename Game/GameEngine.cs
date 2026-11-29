using System;
using System.Collections.Generic;

namespace FlappyBird.Game
{
    /// <summary>
    /// Oyunun tüm kurallarını yöneten sınıf: kuş, engeller, skor, seviye, hız ve oyun durumu.
    /// Arayüzden bağımsızdır; form sadece Tick() çağırır ve sonucu çizer.
    /// </summary>
    public class GameEngine
    {
        public const int FieldWidth = 400;
        public const int FieldHeight = 600;
        public const int GroundHeight = 70;
        public const int PipeCount = 3;        // Ekranda dönen engel sayısı (en az 2 istendi)
        public const int PipeSpacing = 220;    // İki engel arasındaki yatay mesafe
        public const int PointsPerLevel = 5;   // Kaç skorda bir seviye atlanır

        private const float BirdStartX = 80;
        private const float BirdStartY = 250;

        private readonly Random _random = new Random();
        private readonly List<PipePair> _pipes = new List<PipePair>();
        private readonly HighScoreStore _highScoreStore = new HighScoreStore();

        public Bird Bird { get; private set; }
        public IReadOnlyList<PipePair> Pipes { get { return _pipes; } }

        public GameState State { get; private set; }
        public Difficulty Difficulty { get; private set; }
        public int Score { get; private set; }
        public int HighScore { get; private set; }
        public int Level { get; private set; }

        /// <summary>Engellerin piksel/kare cinsinden hızı. Seviye arttıkça artar.</summary>
        public float Speed
        {
            get { return BaseSpeed + (Level - 1) * 0.5f; }
        }

        public int GroundY
        {
            get { return FieldHeight - GroundHeight; }
        }

        /// <summary>Skor değiştiğinde (ses / arayüz güncellemesi için).</summary>
        public event EventHandler ScoreChanged;

        /// <summary>Oyun bittiğinde tetiklenir.</summary>
        public event EventHandler GameEnded;

        public GameEngine()
        {
            Bird = new Bird(BirdStartX, BirdStartY);
            HighScore = _highScoreStore.Load();
            Difficulty = Difficulty.Normal;
            NewGame();
        }

        private float BaseSpeed
        {
            get
            {
                switch (Difficulty)
                {
                    case Difficulty.Kolay: return 2.5f;
                    case Difficulty.Zor: return 4.5f;
                    default: return 3.5f;
                }
            }
        }

        private int GapHeight
        {
            get
            {
                switch (Difficulty)
                {
                    case Difficulty.Kolay: return 180;
                    case Difficulty.Zor: return 130;
                    default: return 155;
                }
            }
        }

        public void SetDifficulty(Difficulty difficulty)
        {
            Difficulty = difficulty;
            NewGame();
        }

        /// <summary>Oyunu sıfırlar ve "Hazır" durumuna getirir.</summary>
        public void NewGame()
        {
            Score = 0;
            Level = 1;
            Bird.Reset(BirdStartX, BirdStartY);

            _pipes.Clear();
            for (int i = 0; i < PipeCount; i++)
            {
                float x = FieldWidth + 100 + i * PipeSpacing;
                _pipes.Add(new PipePair(x, RandomGapTop(), GapHeight));
            }

            State = GameState.Ready;
            OnScoreChanged();
        }

        /// <summary>Kullanıcı kanat çırpma tuşuna bastığında çağrılır.</summary>
        public void Flap()
        {
            if (State == GameState.Ready)
                State = GameState.Running;

            if (State == GameState.Running)
                Bird.Flap();
        }

        public void TogglePause()
        {
            if (State == GameState.Running)
                State = GameState.Paused;
            else if (State == GameState.Paused)
                State = GameState.Running;
        }

        /// <summary>Oyun döngüsünün bir adımı. Timer her tetiklendiğinde çağrılır.</summary>
        public void Tick()
        {
            if (State != GameState.Running)
                return;

            Bird.Update();
            MovePipes();
            CheckCollisions();
        }

        private void MovePipes()
        {
            float speed = Speed;

            foreach (PipePair pipe in _pipes)
            {
                pipe.Move(speed);

                // Engel kuşu geçtiyse skor artar (her engel için bir kez)
                if (!pipe.Passed && pipe.X + PipePair.Width < Bird.X)
                {
                    pipe.Passed = true;
                    AddPoint();
                }
            }

            // Ekran dışına çıkan engeli en sağdaki engelin arkasına taşı
            foreach (PipePair pipe in _pipes)
            {
                if (pipe.IsOffScreen)
                {
                    float rightMost = GetRightMostPipeX();
                    pipe.Reposition(rightMost + PipeSpacing, RandomGapTop(), GapHeight);
                }
            }
        }

        private float GetRightMostPipeX()
        {
            float max = float.MinValue;
            foreach (PipePair p in _pipes)
                max = Math.Max(max, p.X);
            return max;
        }

        private void AddPoint()
        {
            Score++;
            Level = 1 + Score / PointsPerLevel;
            OnScoreChanged();
        }

        private void CheckCollisions()
        {
            var birdBounds = Bird.Bounds;

            // Zemine çarpma veya ekranın üstünden çıkma
            if (birdBounds.Bottom >= GroundY || birdBounds.Top <= 0)
            {
                EndGame();
                return;
            }

            foreach (PipePair pipe in _pipes)
            {
                if (pipe.Collides(birdBounds, GroundY))
                {
                    EndGame();
                    return;
                }
            }
        }

        private void EndGame()
        {
            State = GameState.GameOver;

            if (Score > HighScore)
            {
                HighScore = Score;
                _highScoreStore.Save(HighScore);
            }

            if (GameEnded != null)
                GameEnded(this, EventArgs.Empty);
        }

        private int RandomGapTop()
        {
            int min = 60;
            int max = GroundY - GapHeight - 60;
            return _random.Next(min, max);
        }

        private void OnScoreChanged()
        {
            if (ScoreChanged != null)
                ScoreChanged(this, EventArgs.Empty);
        }
    }
}
