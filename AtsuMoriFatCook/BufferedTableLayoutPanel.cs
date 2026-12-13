using System.Windows.Forms;

namespace AtsuMoriFatCook
{
    /// <summary>
    /// スクロール時のちらつきを抑える TableLayoutPanel。
    /// </summary>
    internal class BufferedTableLayoutPanel : TableLayoutPanel
    {
        private const int WS_EX_COMPOSITED = 0x02000000;

        public BufferedTableLayoutPanel()
        {
            DoubleBuffered = true;
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_COMPOSITED;
                return cp;
            }
        }
    }
}
