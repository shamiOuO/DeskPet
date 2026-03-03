namespace MustelidaePet.Models.Pet
{
    // 可由 UI 或外部來源觸發的寵物指令
    public enum PetCommand
    {
        TogglePause,
        ToggleDig,
        ToggleAutoSleep,
        ToggleSleep,
        ManualDig,
        ManualJump,
        ForceEmerge,
    }
}
