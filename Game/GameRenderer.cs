using System.Drawing;
using System.Drawing.Drawing2D;

namespace FlappyBird.Game
{
    /// <summary>
    /// Oyun nesnelerini Graphics üzerine çizer. Çizim ile oyun mantığı ayrı tutulur.
    /// </summary>
    public static class GameRenderer
    {
        private static readonly Brush PipeBrush = new SolidBrush(Color.FromArgb(83, 168, 51));
        private static readonly Pen PipeBorder = new Pen(Color.FromArgb(45, 95, 25), 3);
        private static readonly Brush GroundBrush = new SolidBrush(Color.FromArgb(222, 216, 149));
        private static readonly Brush GrassBrush = new SolidBrush(Color.FromArgb(115, 191, 46));
        private static readonly Brush BirdBrush = new SolidBrush(Color.FromArgb(250, 200, 40));
        private static readonly Brush BeakBrush = new SolidBrush(Color.FromArgb(240, 110, 30));
        private static readonly Font BigFont = new Font("Segoe UI", 28, FontStyle.Bold);
        private static readonly Font SmallFont = new Font("Segoe UI", 12, FontStyle.Bold);
        private static readonly Font ScoreFont = new Font("Segoe UI", 36, FontStyle.Bold);

        public static void Draw(Graphics g, GameEngine game)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;

            DrawSky(g);
            foreach (PipePair pipe in game.Pipes)
                DrawPipe(g, pipe, game.GroundY);
            DrawGround(g, game.GroundY);
            DrawBird(g, game.Bird);
            DrawOverlay(g, game);
        }

        private static void DrawSky(Graphics g)
        {
            var rect = new Rectangle(0, 0, GameEngine.FieldWidth, GameEngine.FieldHeight);
            using (var sky = new LinearGradientBrush(rect, Color.FromArgb(78, 192, 202), Color.FromArgb(190, 235, 240), 90f))
            {
                g.FillRectangle(sky, rect);
            }
        }

        private static void DrawPipe(Graphics g, PipePair pipe, int groundY)
        {
            RectangleF top = pipe.TopRect;
            RectangleF bottom = pipe.BottomRect(groundY);

            g.FillRectangle(PipeBrush, top);
            g.DrawRectangle(PipeBorder, top.X, top.Y, top.Width, top.Height);
            g.FillRectangle(PipeBrush, bottom);
            g.DrawRectangle(PipeBorder, bottom.X, bottom.Y, bottom.Width, bottom.Height);

            // Boru ağızları (biraz daha geniş kapaklar)
            var topCap = new RectangleF(top.X - 4, top.Bottom - 20, top.Width + 8, 20);
            var bottomCap = new RectangleF(bottom.X - 4, bottom.Y, bottom.Width + 8, 20);
            g.FillRectangle(PipeBrush, topCap);
            g.DrawRectangle(PipeBorder, topCap.X, topCap.Y, topCap.Width, topCap.Height);
            g.FillRectangle(PipeBrush, bottomCap);
            g.DrawRectangle(PipeBorder, bottomCap.X, bottomCap.Y, bottomCap.Width, bottomCap.Height);
        }

        private static void DrawGround(Graphics g, int groundY)
        {
            g.FillRectangle(GroundBrush, 0, groundY, GameEngine.FieldWidth, GameEngine.GroundHeight);
            g.FillRectangle(GrassBrush, 0, groundY, GameEngine.FieldWidth, 12);
        }

        private static void DrawBird(Graphics g, Bird bird)
        {
            GraphicsState saved = g.Save();

            // Kuşu merkezinden hızına göre döndür
            float cx = bird.X + Bird.Width / 2f;
            float cy = bird.Y + Bird.Height / 2f;
            g.TranslateTransform(cx, cy);
            g.RotateTransform(bird.RotationAngle);

            float left = -Bird.Width / 2f;
            float top = -Bird.Height / 2f;

            g.FillEllipse(BirdBrush, left, top, Bird.Width, Bird.Height);
            g.DrawEllipse(Pens.Black, left, top, Bird.Width, Bird.Height);
            // Göz
            g.FillEllipse(Brushes.White, left + 20, top + 3, 10, 10);
            g.FillEllipse(Brushes.Black, left + 25, top + 6, 4, 4);
            // Gaga
            PointF[] beak =
            {
                new PointF(left + Bird.Width - 4, top + 11),
                new PointF(left + Bird.Width + 8, top + 15),
                new PointF(left + Bird.Width - 4, top + 19)
            };
            g.FillPolygon(BeakBrush, beak);
            // Kanat
            g.FillEllipse(Brushes.White, left + 3, top + 10, 14, 9);

            g.Restore(saved);
        }

        private static void DrawOverlay(Graphics g, GameEngine game)
        {
            var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            var field = new RectangleF(0, 0, GameEngine.FieldWidth, GameEngine.FieldHeight - GameEngine.GroundHeight);

            if (game.State == GameState.Running || game.State == GameState.Paused)
            {
                DrawOutlinedText(g, game.Score.ToString(), ScoreFont, new RectangleF(0, 20, GameEngine.FieldWidth, 60), center);
            }

            switch (game.State)
            {
                case GameState.Ready:
                    DrawOutlinedText(g, "HAZIR", BigFont, new RectangleF(0, 120, GameEngine.FieldWidth, 60), center);
                    DrawOutlinedText(g, "Başlamak için SPACE / W\nveya fare tıklaması", SmallFont,
                        new RectangleF(0, 330, GameEngine.FieldWidth, 60), center);
                    break;

                case GameState.Paused:
                    DrawOutlinedText(g, "DURAKLATILDI", BigFont, field, center);
                    DrawOutlinedText(g, "Devam için P", SmallFont, new RectangleF(0, 330, GameEngine.FieldWidth, 40), center);
                    break;

                case GameState.GameOver:
                    using (var shade = new SolidBrush(Color.FromArgb(110, 0, 0, 0)))
                        g.FillRectangle(shade, field);
                    DrawOutlinedText(g, "GAME OVER", BigFont, new RectangleF(0, 150, GameEngine.FieldWidth, 60), center);
                    DrawOutlinedText(g, "Skor: " + game.Score + "   En Yüksek: " + game.HighScore, SmallFont,
                        new RectangleF(0, 220, GameEngine.FieldWidth, 30), center);
                    DrawOutlinedText(g, "Yeniden başlamak için ENTER / R", SmallFont,
                        new RectangleF(0, 260, GameEngine.FieldWidth, 30), center);
                    break;
            }
        }

        /// <summary>Okunabilirlik için siyah kenarlı beyaz yazı çizer.</summary>
        private static void DrawOutlinedText(Graphics g, string text, Font font, RectangleF rect, StringFormat format)
        {
            for (int dx = -2; dx <= 2; dx += 2)
                for (int dy = -2; dy <= 2; dy += 2)
                    g.DrawString(text, font, Brushes.Black, new RectangleF(rect.X + dx, rect.Y + dy, rect.Width, rect.Height), format);
            g.DrawString(text, font, Brushes.White, rect, format);
        }
    }
}
