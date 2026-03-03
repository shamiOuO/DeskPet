namespace MustelidaePet.Config
{
    // 集中管理桌寵行為參數，方便後續調整手感
    public static class BehaviorConfig
    {
        // 顯示修正：避免 sprite 邊界取樣造成黑線
        public const double ViewboxInset = 0.01;
        public const double TopBleedCrop = 1.0;

        // 移動與事件機率
        public const double MoveSpeed = 6.0;
        public const int DirectionChangeChancePercent = 5;
        public const int DigTriggerChancePercent = 1;

        // 挖洞與睡眠時長（毫秒）
        public const double DefaultDisappearedDurationMs = 450;
        public const double ManualDisappearedDurationMs = 3000;
        public const double AutoSleepDurationMs = 8000;

        // 自動睡眠觸發條件
        public const double AutoSleepIdleThresholdMs = 60000;
        public const double AutoSleepChancePerTick = 0.01;

        // 主邏輯更新頻率（毫秒）
        public const double LogicTickIntervalMs = 33;
    }
}
