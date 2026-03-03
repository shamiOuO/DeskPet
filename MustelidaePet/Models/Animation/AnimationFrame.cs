using System.Windows;

namespace MustelidaePet.Models.Animation
{
    // 實際播放用的幀資料：裁切區 + 持續時間
    public sealed class AnimationFrame
    {
        public AnimationFrame(Rect viewbox, int durationMs)
        {
            Viewbox = viewbox;
            DurationMs = durationMs;
        }

        public Rect Viewbox { get; }
        public int DurationMs { get; }
    }
}
