using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Üst ve alt borudan oluşan engel çifti. Aradaki boşluktan kuş geçer.
    /// </summary>
    public class PipePair
    {
        public const int Width = 60;

        public float X { get; private set; }
        public int GapTop { get; private set; }     // Boşluğun üst kenarının Y değeri
        public int GapHeight { get; private set; }  // Boşluk yüksekliği
        public bool Passed { get; set; }            // Skor bir kez sayılsın diye

        public PipePair(float x, int gapTop, int gapHeight)
        {
            Reposition(x, gapTop, gapHeight);
        }

        /// <summary>Ekrandan çıkan engeli sağ tarafa yeni boşlukla yeniden yerleştirir.</summary>
        public void Reposition(float x, int gapTop, int gapHeight)
        {
            X = x;
            GapTop = gapTop;
            GapHeight = gapHeight;
            Passed = false;
        }

        /// <summary>Engeli sola doğru hareket ettirir.</summary>
        public void Move(float speed)
        {
            X -= speed;
        }

        public bool IsOffScreen
        {
            get { return X + Width < 0; }
        }

        public RectangleF TopRect
        {
            get { return new RectangleF(X, 0, Width, GapTop); }
        }

        public RectangleF BottomRect(int groundY)
        {
            float top = GapTop + GapHeight;
            return new RectangleF(X, top, Width, groundY - top);
        }

        /// <summary>Kuş bu engelden biriyle çarpışıyor mu?</summary>
        public bool Collides(RectangleF birdBounds, int groundY)
        {
            return birdBounds.IntersectsWith(TopRect) || birdBounds.IntersectsWith(BottomRect(groundY));
        }
    }
}
