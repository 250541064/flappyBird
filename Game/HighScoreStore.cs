using System;
using System.IO;

namespace FlappyBird.Game
{
    /// <summary>
    /// En yüksek skoru yerel bir metin dosyasında saklar.
    /// Dosya: %AppData%\YMH219-FlappyBird\highscore.txt
    /// </summary>
    public class HighScoreStore
    {
        private readonly string _filePath;

        public HighScoreStore()
        {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "YMH219-FlappyBird");
            _filePath = Path.Combine(folder, "highscore.txt");
        }

        public int Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                    return 0;

                string text = File.ReadAllText(_filePath).Trim();
                int value;
                return int.TryParse(text, out value) ? value : 0;
            }
            catch (Exception)
            {
                // Dosya okunamazsa oyun yine çalışsın; skor 0 kabul edilir.
                return 0;
            }
        }

        public bool Save(int score)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_filePath));
                File.WriteAllText(_filePath, score.ToString());
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
