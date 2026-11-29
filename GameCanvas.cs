using System.Windows.Forms;

namespace FlappyBird
{
    /// <summary>
    /// Titremesiz çizim için çift tamponlu (double buffered) panel.
    /// </summary>
    public class GameCanvas : Panel
    {
        public GameCanvas()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }
    }
}
