using System;
using System.Collections.Generic;
using System.IO;
using MustelidaePet.Config;
using MustelidaePet.Models.Animation;
using MustelidaePet.Models.Pet;
using MustelidaePet.Services.Sprites;
using System.Windows;
using System.Windows.Threading;

namespace MustelidaePet
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // 載入各狀態幀（讀取失敗由 loader 自動 fallback）
            var loader = new MovementFrameLoader();
            var jsonPath = Path.Combine(AppContext.BaseDirectory, "image", "Ferret Sprite Sheet.json");
            _framesByState = new Dictionary<PetState, List<AnimationFrame>>
            {
                [PetState.Moving] = loader.LoadActionFromJson(jsonPath, "Movement"),
                [PetState.Idle] = loader.LoadActionFromJson(jsonPath, "Idle"),
                [PetState.Jumping] = loader.LoadActionFromJson(jsonPath, "Jump"),
                [PetState.Sleeping] = loader.LoadActionFromJson(jsonPath, "Sleep"),
                [PetState.Digging] = loader.LoadActionFromJson(jsonPath, "Dig"),
                [PetState.Disappearing] = loader.LoadActionFromJson(jsonPath, "Disappear"),
                [PetState.Emerging] = loader.LoadActionFromJson(jsonPath, "Emerge"),
            };

            UpdateMenuLabels();

            ApplyCurrentFrame();

            // 起始位置：先放在螢幕下方靠近地板的位置
            this.Left = 500;
            this.Top = SystemParameters.WorkArea.Bottom - this.Height;

            // 初始化主邏輯計時器：33ms 約等於 30 FPS
            _logicTimer = new DispatcherTimer();
            _logicTimer.Interval = TimeSpan.FromMilliseconds(BehaviorConfig.LogicTickIntervalMs);
            _logicTimer.Tick += OnLogicTick;
            _logicTimer.Start();
        }

        private void ApplyCurrentFrame()
        {
            var currentFrames = GetCurrentFrames();
            if (currentFrames.Count == 0)
            {
                return;
            }

            // 將目前幀的裁切區套用到 ImageBrush
            // 微量內縮 Viewbox，避免邊界取樣到鄰近幀（黑線/滲色）
            var frame = currentFrames[_currentFrame].Viewbox;
            var croppedHeight = Math.Max(1, frame.Height - BehaviorConfig.TopBleedCrop - (BehaviorConfig.ViewboxInset * 2));
            MustelidaeBrush.Viewbox = new Rect(
                frame.X + BehaviorConfig.ViewboxInset,
                frame.Y + BehaviorConfig.TopBleedCrop + BehaviorConfig.ViewboxInset,
                frame.Width - (BehaviorConfig.ViewboxInset * 2),
                croppedHeight);
        }

    }
}