using System.Windows;
using MustelidaePet.Config;
using MustelidaePet.Models.Pet;

namespace MustelidaePet
{
    public partial class MainWindow
    {
        private void ToggleMovementMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(PetCommand.TogglePause);
        }

        private void ToggleDigMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(PetCommand.ToggleDig);
        }

        private void ToggleAutoSleepMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(PetCommand.ToggleAutoSleep);
        }

        private void ManualDigMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(PetCommand.ManualDig);
        }

        private void ManualJumpMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(PetCommand.ManualJump);
        }

        private void ToggleSleepMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(PetCommand.ToggleSleep);
        }

        private void ForceEmergeMenuItem_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommand(PetCommand.ForceEmerge);
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Window_ContextMenuOpening(object sender, System.Windows.Controls.ContextMenuEventArgs e)
        {
            MarkInteraction();
            UpdateMenuLabels();
        }

        private void UpdateMenuLabels()
        {
            if (ToggleMovementMenuItem != null)
            {
                ToggleMovementMenuItem.Header = _isPaused ? MenuText.ResumeFromPause : MenuText.EnterPause;
            }

            if (CompanionMenuItem != null)
            {
                CompanionMenuItem.Header = _isPaused ? MenuText.CompanionPaused : MenuText.CompanionDefault;
            }

            if (ToggleDigMenuItem != null)
            {
                ToggleDigMenuItem.Header = _isDiggingEnabled ? MenuText.DigDisabled : MenuText.DigEnabled;
                ToggleDigMenuItem.IsEnabled = !_isPaused;
            }

            if (ToggleAutoSleepMenuItem != null)
            {
                ToggleAutoSleepMenuItem.Header = _isAutoSleepEnabled ? MenuText.AutoSleepDisabled : MenuText.AutoSleepEnabled;
                ToggleAutoSleepMenuItem.IsEnabled = !_isPaused;
            }

            if (ToggleSleepMenuItem != null)
            {
                ToggleSleepMenuItem.Header = _state == PetState.Sleeping ? MenuText.WakeUp : MenuText.GoSleep;
                ToggleSleepMenuItem.IsEnabled = !_isPaused;
            }

            if (PlayMenuItem != null)
            {
                PlayMenuItem.IsEnabled = !_isPaused;
            }

            if (ExitMenuItem != null)
            {
                ExitMenuItem.Header = MenuText.ExitApp;
            }
        }
    }
}
