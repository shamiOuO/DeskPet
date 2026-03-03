using MustelidaePet.Config;
using MustelidaePet.Models.Pet;

namespace MustelidaePet
{
    public partial class MainWindow
    {
        private void ExecuteCommand(PetCommand command)
        {
            if (_isPaused && command != PetCommand.TogglePause)
            {
                return;
            }

            MarkInteraction();

            switch (command)
            {
                case PetCommand.TogglePause:
                    _isPaused = !_isPaused;
                    if (_isPaused)
                    {
                        EnterState(PetState.Moving);
                        _currentFrame = 0;
                        _animationElapsedMs = 0;
                        ApplyCurrentFrame();
                    }
                    else
                    {
                        EnterState(PetState.Moving);
                    }
                    break;

                case PetCommand.ToggleDig:
                    _isDiggingEnabled = !_isDiggingEnabled;
                    break;

                case PetCommand.ToggleAutoSleep:
                    _isAutoSleepEnabled = !_isAutoSleepEnabled;
                    break;

                case PetCommand.ToggleSleep:
                    if (_state == PetState.Sleeping)
                    {
                        EnterState(PetState.Moving);
                    }
                    else
                    {
                        StartSleepSequence(double.PositiveInfinity, true);
                    }
                    break;

                case PetCommand.ManualDig:
                    StartDigSequence(BehaviorConfig.ManualDisappearedDurationMs);
                    break;

                case PetCommand.ManualJump:
                    if (_state == PetState.Moving)
                    {
                        EnterState(PetState.Jumping);
                    }
                    break;

                case PetCommand.ForceEmerge:
                    if (_state == PetState.Disappeared)
                    {
                        EnterState(PetState.Emerging);
                    }
                    break;
            }

            UpdateMenuLabels();
        }
    }
}
