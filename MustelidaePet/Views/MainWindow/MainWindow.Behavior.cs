using System;
using System.Collections.Generic;
using MustelidaePet.Config;
using MustelidaePet.Models.Animation;
using MustelidaePet.Models.Pet;
using System.Windows;

namespace MustelidaePet
{
    public partial class MainWindow
    {
        private void OnLogicTick(object? sender, EventArgs e)
        {
            if (_isPaused)
            {
                UpdateAnimation();
                return;
            }

            _timeSinceLastInteractionMs += _logicTimer.Interval.TotalMilliseconds;
            _stateElapsedMs += _logicTimer.Interval.TotalMilliseconds;

            if (_state == PetState.Moving)
            {
                if (TryTriggerAutoSleep())
                {
                    var autoSleepLoopCompleted = UpdateAnimation();
                    HandleStateTransition(autoSleepLoopCompleted);
                    return;
                }

                UpdateMovement();
            }

            var loopCompleted = UpdateAnimation();
            HandleStateTransition(loopCompleted);
        }

        private void UpdateMovement()
        {
            if (_isPaused)
            {
                return;
            }

            if (_random.Next(0, 100) < BehaviorConfig.DirectionChangeChancePercent)
            {
                _direction *= -1;
                MustelidaeScale.ScaleX = _direction;
            }

            Left += _speed * _direction;

            if (Left < 0)
            {
                Left = 0;
                _direction = 1;
                MustelidaeScale.ScaleX = 1;
            }
            if (Left > SystemParameters.PrimaryScreenWidth - Width)
            {
                Left = SystemParameters.PrimaryScreenWidth - Width;
                _direction = -1;
                MustelidaeScale.ScaleX = -1;
            }

            if (_isDiggingEnabled && _random.Next(0, 100) < BehaviorConfig.DigTriggerChancePercent)
            {
                StartDigSequence(BehaviorConfig.DefaultDisappearedDurationMs);
            }
        }

        private bool UpdateAnimation()
        {
            var currentFrames = GetCurrentFrames();
            if (currentFrames.Count == 0)
            {
                return false;
            }

            _animationElapsedMs += _logicTimer.Interval.TotalMilliseconds;
            var frameDurationMs = currentFrames[_currentFrame].DurationMs;

            if (_animationElapsedMs < frameDurationMs)
            {
                return false;
            }

            var loopCompleted = false;
            while (_animationElapsedMs >= frameDurationMs)
            {
                _animationElapsedMs -= frameDurationMs;
                _currentFrame++;
                if (_currentFrame >= currentFrames.Count)
                {
                    _currentFrame = 0;
                    loopCompleted = true;
                }

                frameDurationMs = currentFrames[_currentFrame].DurationMs;
            }

            ApplyCurrentFrame();
            return loopCompleted;
        }

        private void HandleStateTransition(bool loopCompleted)
        {
            switch (_state)
            {
                case PetState.Jumping when loopCompleted:
                    EnterState(PetState.Moving);
                    break;

                case PetState.Sleeping when _stateElapsedMs >= _currentSleepDurationMs:
                    if (!_isSleepLockedByUser)
                    {
                        EnterState(PetState.Moving);
                    }
                    break;

                case PetState.Digging when loopCompleted:
                    EnterState(PetState.Disappearing);
                    break;

                case PetState.Disappearing when loopCompleted:
                    EnterState(PetState.Disappeared);
                    TeleportToRandomX();
                    break;

                case PetState.Disappeared when _stateElapsedMs >= _currentDisappearedDurationMs:
                    EnterState(PetState.Emerging);
                    break;

                case PetState.Emerging when loopCompleted:
                    EnterState(PetState.Moving);
                    break;
            }
        }

        private void EnterState(PetState newState)
        {
            if (newState != PetState.Sleeping)
            {
                _isSleepLockedByUser = false;
            }

            _state = newState;
            _stateElapsedMs = 0;
            _currentFrame = 0;
            _animationElapsedMs = 0;

            if (newState == PetState.Disappeared)
            {
                FerretDisplay.Opacity = 0;
                return;
            }

            FerretDisplay.Opacity = 1;
            ApplyCurrentFrame();
        }

        private List<AnimationFrame> GetCurrentFrames()
        {
            if (_state == PetState.Moving && _isPaused && _framesByState.TryGetValue(PetState.Idle, out var idleFrames))
            {
                return idleFrames;
            }

            if (_framesByState.TryGetValue(_state, out var frames))
            {
                return frames;
            }

            return _framesByState[PetState.Moving];
        }

        private void TeleportToRandomX()
        {
            var maxLeft = Math.Max(0, SystemParameters.PrimaryScreenWidth - Width);
            Left = _random.NextDouble() * maxLeft;
        }

        private void StartDigSequence(double disappearedDurationMs)
        {
            if (_state != PetState.Moving)
            {
                return;
            }

            _currentDisappearedDurationMs = disappearedDurationMs;
            EnterState(PetState.Digging);
        }

        private void StartSleepSequence(double sleepDurationMs, bool lockUntilWake)
        {
            if (_state != PetState.Moving)
            {
                return;
            }

            _currentSleepDurationMs = sleepDurationMs;
            _isSleepLockedByUser = lockUntilWake;
            EnterState(PetState.Sleeping);
        }

        private bool TryTriggerAutoSleep()
        {
            if (!_isAutoSleepEnabled)
            {
                return false;
            }

            if (_timeSinceLastInteractionMs < BehaviorConfig.AutoSleepIdleThresholdMs)
            {
                return false;
            }

            if (_random.NextDouble() >= BehaviorConfig.AutoSleepChancePerTick)
            {
                return false;
            }

            StartSleepSequence(BehaviorConfig.AutoSleepDurationMs, false);
            return true;
        }

        private void MarkInteraction()
        {
            _timeSinceLastInteractionMs = 0;
        }
    }
}
