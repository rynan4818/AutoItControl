using AutoIt;
using AutoItControl.Configuration;
using IPA.Utilities.Async;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;
using UnityEngine;
using Zenject;

namespace AutoItControl.Models
{
    public class AutoItEventManager : IInitializable, IDisposable
    {
        private bool _disposedValue;
        private readonly PauseController _pauseController;
        private readonly ComboController _comboController;
        private readonly BeatmapObjectManager _beatmapObjectManager;
        private readonly ILevelEndActions _levelEndActions;
        private readonly AudioTimeSyncController _audioTimeSyncController;
        private readonly GameEnergyCounter _gameEnergyCounter;
        private readonly CancellationTokenSource _cancellationTokenSource = new CancellationTokenSource();
        private bool _isFullCombo = true;
        private bool _gameStartedTriggered = false;
        private int _lastCombo = 0;
        private float _lastEnergy = 0.5f;
        private readonly MultiplayerLocalActivePlayerFacade _multiplayerLocalActivePlayerFacade;

        private readonly BlockingCollection<AutoItActionConfig> _actionQueue = new BlockingCollection<AutoItActionConfig>();

        [Inject]
        public AutoItEventManager(
            DiContainer container)
        {
            _pauseController = container.TryResolve<PauseController>();
            _comboController = container.TryResolve<ComboController>();
            _beatmapObjectManager = container.TryResolve<BeatmapObjectManager>();
            _levelEndActions = container.TryResolve<ILevelEndActions>();
            _audioTimeSyncController = container.TryResolve<AudioTimeSyncController>();
            _gameEnergyCounter = container.TryResolve<GameEnergyCounter>();
            _multiplayerLocalActivePlayerFacade = container.TryResolve<MultiplayerLocalActivePlayerFacade>();
        }

        public void Initialize()
        {
            if (_pauseController != null)
            {
                _pauseController.didPauseEvent += OnGamePause;
                _pauseController.didResumeEvent += OnGameResume;
            }
            if (_comboController != null)
            {
                _comboController.comboDidChangeEvent += OnComboDidChange;
            }
            if (_beatmapObjectManager != null)
            {
                _beatmapObjectManager.noteWasCutEvent += OnNoteWasCut;
                _beatmapObjectManager.noteWasMissedEvent += OnNoteWasMissed;
            }
            if (_levelEndActions != null)
            {
                _levelEndActions.levelFinishedEvent += OnLevelFinished;
                _levelEndActions.levelFailedEvent += OnLevelFailed;
            }
            if (_gameEnergyCounter != null)
            {
                _gameEnergyCounter.gameEnergyDidChangeEvent += OnEnergyDidChange;
            }
            if (_multiplayerLocalActivePlayerFacade != null)
            {
                _multiplayerLocalActivePlayerFacade.playerDidFinishEvent += OnMultiplayerLevelFinished;
            }

            _ = UnityMainThreadTaskScheduler.Factory.StartNew(SongStartWait, _cancellationTokenSource.Token);
            _ = Task.Run(() => QueueWorker(_cancellationTokenSource.Token));

            _isFullCombo = true;
            _gameStartedTriggered = false;
            _lastCombo = 0;
            if (_gameEnergyCounter != null) _lastEnergy = _gameEnergyCounter.energy;
            else _lastEnergy = 0.5f;
        }

        private void QueueWorker(CancellationToken token)
        {
            try
            {
                foreach (var action in _actionQueue.GetConsumingEnumerable(token))
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(action.SendKeys))
                        {
                            AutoItX.Send(action.SendKeys, action.SendFlag);
#if DEBUG
                            Plugin.Log.Info($"Event Key Sent [{_actionQueue.Count} remaining]: {action.SendKeys}");
#endif
                        }

                        if (!string.IsNullOrEmpty(action.ControlSendTitle) && !string.IsNullOrEmpty(action.ControlSendStringText))
                        {
                            if (AutoItX.ControlSend(action.ControlSendTitle, action.ControlSendText, action.ControlSendControlID, action.ControlSendStringText, action.ControlSendFlag) == 0)
                            {
                                Plugin.Log.Warn($"ControlSend Error : {action.ControlSendTitle}:{action.ControlSendControlID}:{action.ControlSendStringText}");
                            }
                            else
                            {
#if DEBUG
                                Plugin.Log.Info($"ControlSend Sent: {action.ControlSendTitle}:{action.ControlSendControlID}:{action.ControlSendStringText}");
#endif
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Plugin.Log.Error($"Error sending action: {ex.Message}");
                    }
                }
            }
            catch (OperationCanceledException)
            {
                // Task canceled on dispose, safe to ignore
            }
        }

        private void SendActionAsync(AutoItActionConfig action)
        {
            if (action == null) return;
            _actionQueue.Add(action);
        }

        private async Task SongStartWait()
        {
            if (_audioTimeSyncController == null) return;

            while (_audioTimeSyncController.songTime < 0f && !_cancellationTokenSource.IsCancellationRequested)
            {
                await Task.Delay(100);
            }
            
            if (_cancellationTokenSource.IsCancellationRequested) return;

            if (!_gameStartedTriggered)
            {
                _gameStartedTriggered = true;

                var targetWin = PluginConfig.Instance.winActivateTitle;
                if (PluginConfig.Instance.enableWinActivate && !string.IsNullOrEmpty(targetWin))
                {
                    // Activate window in background to prevent blocking
                    Task.Run(() =>
                    {
                        if (AutoItX.WinWait(targetWin, "", 1) == 0)
                            Plugin.Log.Warn($"WinWait Timeout:{targetWin}");
                        else
                        {
                            AutoItX.WinActivate(targetWin);
                            AutoItX.WinWaitActive(targetWin, "", 3);
#if DEBUG
                            Plugin.Log.Info($"WinActive triggered by EventManager:{targetWin}");
#endif
                        }
                    });
                }

                if (PluginConfig.Instance.enableGameStartEvent)
                {
                    SendActionAsync(PluginConfig.Instance.gameStartEventAction);
                }
            }
        }

        private void OnGamePause()
        {
            if (PluginConfig.Instance.enablePauseEvent)
            {
                SendActionAsync(PluginConfig.Instance.pauseEventAction);
            }
        }

        private void OnGameResume()
        {
            if (PluginConfig.Instance.enableResumeEvent)
            {
                SendActionAsync(PluginConfig.Instance.resumeEventAction);
            }
        }

        private void OnComboDidChange(int combo)
        {
            if (combo < _lastCombo)
            {
#if DEBUG
                Plugin.Log.Info($"OnComboDidChange");
#endif
                _isFullCombo = false;
                if (PluginConfig.Instance.enableComboDropEvent)
                {
                    SendActionAsync(PluginConfig.Instance.comboDropEventAction);
                }
            }
            _lastCombo = combo;

            if (PluginConfig.Instance.enableComboEvent && combo > 0 && PluginConfig.Instance.comboTriggerCount > 0)
            {
                if (combo % PluginConfig.Instance.comboTriggerCount == 0)
                {
                    SendActionAsync(PluginConfig.Instance.comboEventAction);
                }
            }
        }

        private void OnEnergyDidChange(float energy)
        {
            if (energy < _lastEnergy && _gameStartedTriggered)
            {
#if DEBUG
                Plugin.Log.Info($"OnEnergyDidChange");
#endif
                _isFullCombo = false;
            }
            _lastEnergy = energy;
        }

        private void OnNoteWasCut(NoteController noteController, in NoteCutInfo noteCutInfo)
        {
            if (noteController.noteData.gameplayType == NoteData.GameplayType.Bomb)
            {
                if (PluginConfig.Instance.enableBombEvent)
                {
                    SendActionAsync(PluginConfig.Instance.bombEventAction);
                }
            }
            else
            {
                if (!noteCutInfo.allIsOK)
                {
#if DEBUG
                    Plugin.Log.Info($"OnNoteWasCut");
#endif
                    _isFullCombo = false;
                    SendActionAsync(PluginConfig.Instance.missEventAction);
                }
            }
        }

        private void OnNoteWasMissed(NoteController noteController)
        {
            if (noteController.noteData.gameplayType != NoteData.GameplayType.Bomb)
            {
#if DEBUG
                Plugin.Log.Info($"OnNoteWasMissed");
#endif
                _isFullCombo = false;
                if (PluginConfig.Instance.enableMissEvent)
                {
                    SendActionAsync(PluginConfig.Instance.missEventAction);
                }
            }
        }

        private void OnMultiplayerLevelFinished(MultiplayerLevelCompletionResults obj)
        {
            if (PluginConfig.Instance.enableGameEndEvent)
                SendActionAsync(PluginConfig.Instance.gameEndEventAction);
                
            switch (obj.playerLevelEndReason)
            {
                case MultiplayerLevelCompletionResults.MultiplayerPlayerLevelEndReason.Cleared:
                    if (PluginConfig.Instance.enableClearEvent) SendActionAsync(PluginConfig.Instance.clearEventAction);
                    if (_isFullCombo && PluginConfig.Instance.enableFullComboEvent) SendActionAsync(PluginConfig.Instance.fullComboEventAction);
                    break;
                default:
                    if (PluginConfig.Instance.enableFailEvent) SendActionAsync(PluginConfig.Instance.failEventAction);
                    break;
            }
        }

        private void OnLevelFinished()
        {
            if (PluginConfig.Instance.enableGameEndEvent) SendActionAsync(PluginConfig.Instance.gameEndEventAction);
            if (PluginConfig.Instance.enableClearEvent) SendActionAsync(PluginConfig.Instance.clearEventAction);
            if (_isFullCombo && PluginConfig.Instance.enableFullComboEvent) SendActionAsync(PluginConfig.Instance.fullComboEventAction);
        }

        private void OnLevelFailed()
        {
            if (PluginConfig.Instance.enableGameEndEvent) SendActionAsync(PluginConfig.Instance.gameEndEventAction);
            if (PluginConfig.Instance.enableFailEvent) SendActionAsync(PluginConfig.Instance.failEventAction);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    _actionQueue.CompleteAdding();
                    _actionQueue.Dispose();
                    _cancellationTokenSource.Cancel();

                    if (_pauseController != null)
                    {
                        _pauseController.didPauseEvent -= OnGamePause;
                        _pauseController.didResumeEvent -= OnGameResume;
                    }
                    if (_comboController != null)
                    {
                        _comboController.comboDidChangeEvent -= OnComboDidChange;
                    }
                    if (_beatmapObjectManager != null)
                    {
                        _beatmapObjectManager.noteWasCutEvent -= OnNoteWasCut;
                        _beatmapObjectManager.noteWasMissedEvent -= OnNoteWasMissed;
                    }
                    if (_levelEndActions != null)
                    {
                        _levelEndActions.levelFinishedEvent -= OnLevelFinished;
                        _levelEndActions.levelFailedEvent -= OnLevelFailed;
                    }
                    if (_gameEnergyCounter != null)
                    {
                        _gameEnergyCounter.gameEnergyDidChangeEvent -= OnEnergyDidChange;
                    }
                    if (_multiplayerLocalActivePlayerFacade != null)
                    {
                        _multiplayerLocalActivePlayerFacade.playerDidFinishEvent -= OnMultiplayerLevelFinished;
                    }
                }
                _disposedValue = true;
            }
        }
    }
}
