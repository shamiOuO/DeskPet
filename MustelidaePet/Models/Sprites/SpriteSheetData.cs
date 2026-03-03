using System.Collections.Generic;

namespace MustelidaePet.Models.Sprites
{
    // 對應 JSON 最外層的 frames 物件
    public sealed class SpriteSheetData
    {
        public Dictionary<string, SpriteFrameData>? Frames { get; set; }
    }

    // 對應每個 frame 節點的 frame 與 duration
    public sealed class SpriteFrameData
    {
        public SpriteRect? Frame { get; set; }
        public int Duration { get; set; }
    }

    // 對應 JSON 中 frame 的矩形座標資訊
    public sealed class SpriteRect
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int W { get; set; }
        public int H { get; set; }
    }
}
