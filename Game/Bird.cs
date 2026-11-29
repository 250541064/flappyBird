using System;
using System.Drawing;

namespace FlappyBird.Game
{
    /// <summary>
    /// Oyuncunun kontrol ettiği kuş. Konum, hız ve yer çekimi bilgisini kendi içinde tutar.
    /// </summary>
    public class Bird
    {
        public const int Width = 34;
        public const int Height = 24;

        private const float Gravity = 0.5f;      // Her karede hıza eklenen yer çekimi
        private const float FlapPower = -8f;     // Kanat çırpınca verilen yukarı hız
        private const float MaxFallSpeed = 10f;  // Düşüş hızının üst sınırı

        public float X { get; private set; }
        public float Y { get; private set; }
        public float Velocity { get; private set; }

        public Bird(float startX, float startY)
        {
            Reset(startX, startY);
        }

        /// <summary>Kuşu başlangıç konumuna alır.</summary>
        public void Reset(float startX, float startY)
        {
            X = startX;
            Y = startY;
            Velocity = 0;
        }

        /// <summary>Klavye ile çağrılır: kuşa yukarı yönde hız verir.</summary>
        public void Flap()
        {
            Velocity = FlapPower;
        }

        /// <summary>Her oyun karesinde yer çekimini uygular ve konumu günceller.</summary>
        public void Update()
        {
            Velocity = Math.Min(Velocity + Gravity, MaxFallSpeed);
            Y += Velocity;
        }

        /// <summary>Çarpışma kontrolü için kuşun dikdörtgeni (biraz küçültülmüş).</summary>
        public RectangleF Bounds
        {
            get { return new RectangleF(X + 3, Y + 3, Width - 6, Height - 6); }
        }

        /// <summary>Çizimde kullanılan dönme açısı: düşerken burun aşağı bakar.</summary>
        public float RotationAngle
        {
            get { return Math.Max(-25f, Math.Min(Velocity * 4f, 70f)); }
        }
    }
}
