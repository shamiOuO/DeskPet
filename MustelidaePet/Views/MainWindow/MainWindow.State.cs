using System;
using System.Collections.Generic;
using MustelidaePet.Config;
using MustelidaePet.Models.Animation;
using MustelidaePet.Models.Pet;
using System.Windows.Threading;

namespace MustelidaePet
{
    public partial class MainWindow
    {
        // 每隔固定時間執行一次的主邏輯計時器（等同小型遊戲迴圈）
        private DispatcherTimer _logicTimer;

        // 目前動畫幀索引（0~7）
        private int _currentFrame = 0;

        // 各狀態對應的動畫幀
        private readonly Dictionary<PetState, List<AnimationFrame>> _framesByState;

        // 目前寵物狀態（移動/鑽洞/消失/冒出）
        private PetState _state = PetState.Moving;

        // 狀態累計時間（用於消失停留）
        private double _stateElapsedMs = 0;

        // 目前消失停留時長（隨機挖洞短、手動挖洞長）
        private double _currentDisappearedDurationMs = BehaviorConfig.DefaultDisappearedDurationMs;

        // 睡眠停留時長（自動睡眠時使用）
        private double _currentSleepDurationMs = BehaviorConfig.AutoSleepDurationMs;

        // 累計動畫經過時間，用於依照每幀 duration 切換
        private double _animationElapsedMs = 0;

        // 每次 Tick 水平移動的像素量
        private double _speed = BehaviorConfig.MoveSpeed;

        // 水平移動方向：1=向右，-1=向左
        private int _direction = 1;

        // 提供隨機轉向用
        private readonly Random _random = new Random();

        // 右鍵互動控制
        private bool _isPaused = false;
        private bool _isDiggingEnabled = true;
        private bool _isAutoSleepEnabled = true;
        private bool _isSleepLockedByUser = false;

        // 累計無互動時間（用於判斷自動睡眠）
        private double _timeSinceLastInteractionMs = 0;
    }
}
