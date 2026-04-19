using BeatSaberMarkupLanguage.Attributes;
using BeatSaberMarkupLanguage.ViewControllers;
using AutoItControl.Configuration;

namespace AutoItControl.UI
{
    [HotReload]
    internal class AutoItSettingsListViewController : BSMLAutomaticViewController
    {
        [UIValue("enableTimeBasedAutoIt")]
        public bool enableTimeBasedAutoIt
        {
            get => PluginConfig.Instance.enableTimeBasedAutoIt;
            set => PluginConfig.Instance.enableTimeBasedAutoIt = value;
        }

        [UIValue("enableEventBasedAutoIt")]
        public bool enableEventBasedAutoIt
        {
            get => PluginConfig.Instance.enableEventBasedAutoIt;
            set => PluginConfig.Instance.enableEventBasedAutoIt = value;
        }

        [UIValue("songSpecificScript")]
        public bool songSpecificScript
        {
            get => PluginConfig.Instance.songSpecificScript;
            set => PluginConfig.Instance.songSpecificScript = value;
        }

        [UIValue("sendKeyDownDelay")]
        public int sendKeyDownDelay
        {
            get => PluginConfig.Instance.sendKeyDownDelay;
            set => PluginConfig.Instance.sendKeyDownDelay = value;
        }

        [UIValue("winWaitDelay")]
        public int winWaitDelay
        {
            get => PluginConfig.Instance.winWaitDelay;
            set => PluginConfig.Instance.winWaitDelay = value;
        }

        [UIValue("enableWinActivate")]
        public bool enableWinActivate
        {
            get => PluginConfig.Instance.enableWinActivate;
            set => PluginConfig.Instance.enableWinActivate = value;
        }

        [UIValue("winActivateTitle")]
        public string winActivateTitle => string.IsNullOrEmpty(PluginConfig.Instance.winActivateTitle) ? "None" : PluginConfig.Instance.winActivateTitle;

        [UIValue("enableGameStartEvent")]
        public bool enableGameStartEvent
        {
            get => PluginConfig.Instance.enableGameStartEvent;
            set => PluginConfig.Instance.enableGameStartEvent = value;
        }

        [UIValue("gameStartEventKeys")]
        public string gameStartEventKeys => GetActionDisplayText(PluginConfig.Instance.gameStartEventAction);

        [UIValue("enableGameEndEvent")]
        public bool enableGameEndEvent
        {
            get => PluginConfig.Instance.enableGameEndEvent;
            set => PluginConfig.Instance.enableGameEndEvent = value;
        }

        [UIValue("gameEndEventKeys")]
        public string gameEndEventKeys => GetActionDisplayText(PluginConfig.Instance.gameEndEventAction);

        [UIValue("enablePauseEvent")]
        public bool enablePauseEvent
        {
            get => PluginConfig.Instance.enablePauseEvent;
            set => PluginConfig.Instance.enablePauseEvent = value;
        }

        [UIValue("pauseEventKeys")]
        public string pauseEventKeys => GetActionDisplayText(PluginConfig.Instance.pauseEventAction);

        [UIValue("enableResumeEvent")]
        public bool enableResumeEvent
        {
            get => PluginConfig.Instance.enableResumeEvent;
            set => PluginConfig.Instance.enableResumeEvent = value;
        }

        [UIValue("resumeEventKeys")]
        public string resumeEventKeys => GetActionDisplayText(PluginConfig.Instance.resumeEventAction);

        [UIValue("enableComboEvent")]
        public bool enableComboEvent
        {
            get => PluginConfig.Instance.enableComboEvent;
            set => PluginConfig.Instance.enableComboEvent = value;
        }

        [UIValue("comboTriggerCount")]
        public int comboTriggerCount
        {
            get => PluginConfig.Instance.comboTriggerCount;
            set => PluginConfig.Instance.comboTriggerCount = value;
        }

        [UIValue("comboEventKeys")]
        public string comboEventKeys => GetActionDisplayText(PluginConfig.Instance.comboEventAction);

        [UIValue("enableComboDropEvent")]
        public bool enableComboDropEvent
        {
            get => PluginConfig.Instance.enableComboDropEvent;
            set => PluginConfig.Instance.enableComboDropEvent = value;
        }

        [UIValue("comboDropEventKeys")]
        public string comboDropEventKeys => GetActionDisplayText(PluginConfig.Instance.comboDropEventAction);

        [UIValue("enableMissEvent")]
        public bool enableMissEvent
        {
            get => PluginConfig.Instance.enableMissEvent;
            set => PluginConfig.Instance.enableMissEvent = value;
        }

        [UIValue("missEventKeys")]
        public string missEventKeys => GetActionDisplayText(PluginConfig.Instance.missEventAction);

        [UIValue("enableBombEvent")]
        public bool enableBombEvent
        {
            get => PluginConfig.Instance.enableBombEvent;
            set => PluginConfig.Instance.enableBombEvent = value;
        }

        [UIValue("bombEventKeys")]
        public string bombEventKeys => GetActionDisplayText(PluginConfig.Instance.bombEventAction);

        [UIValue("enableClearEvent")]
        public bool enableClearEvent
        {
            get => PluginConfig.Instance.enableClearEvent;
            set => PluginConfig.Instance.enableClearEvent = value;
        }

        [UIValue("clearEventKeys")]
        public string clearEventKeys => GetActionDisplayText(PluginConfig.Instance.clearEventAction);

        [UIValue("enableFailEvent")]
        public bool enableFailEvent
        {
            get => PluginConfig.Instance.enableFailEvent;
            set => PluginConfig.Instance.enableFailEvent = value;
        }

        [UIValue("failEventKeys")]
        public string failEventKeys => GetActionDisplayText(PluginConfig.Instance.failEventAction);

        [UIValue("enableFullComboEvent")]
        public bool enableFullComboEvent
        {
            get => PluginConfig.Instance.enableFullComboEvent;
            set => PluginConfig.Instance.enableFullComboEvent = value;
        }

        [UIValue("fullComboEventKeys")]
        public string fullComboEventKeys => GetActionDisplayText(PluginConfig.Instance.fullComboEventAction);

        private string GetActionDisplayText(AutoItActionConfig action)
        {
            if (action == null) return "None";
            string displays = "";
            if (!string.IsNullOrEmpty(action.SendKeys))
                displays += $"[Send: {action.SendKeys}] ";
            if (!string.IsNullOrEmpty(action.ControlSendStringText))
                displays += $"[Control: {action.ControlSendStringText}]";
            return string.IsNullOrEmpty(displays) ? "None" : displays;
        }
    }
}
