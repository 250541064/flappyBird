namespace FlappyBird.Game
{
    /// <summary>Oyunun o anki durumu.</summary>
    public enum GameState
    {
        Ready,     // Başlamayı bekliyor
        Running,   // Oynanıyor
        Paused,    // Duraklatıldı
        GameOver   // Oyun bitti
    }

    /// <summary>Zorluk seviyesi: başlangıç hızını ve boşluk yüksekliğini etkiler.</summary>
    public enum Difficulty
    {
        Kolay,
        Normal,
        Zor
    }
}
