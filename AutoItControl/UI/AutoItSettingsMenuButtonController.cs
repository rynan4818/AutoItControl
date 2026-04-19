using BeatSaberMarkupLanguage;
using BeatSaberMarkupLanguage.MenuButtons;
using System;
using Zenject;

namespace AutoItControl.UI
{
    internal class AutoItSettingsMenuButtonController : IInitializable, IDisposable
    {
        private readonly AutoItSettingsFlowCoordinator _flowCoordinator;
        private MenuButton _menuButton;

        [Inject]
        public AutoItSettingsMenuButtonController(AutoItSettingsFlowCoordinator flowCoordinator)
        {
            _flowCoordinator = flowCoordinator;
        }

        public void Initialize()
        {
            _menuButton = new MenuButton("AutoIt Control", "Configure AutoItControl settings.", ShowFlowCoordinator);
            MenuButtons.Instance?.RegisterButton(_menuButton);
        }

        public void Dispose()
        {
            if (_menuButton != null)
            {
                MenuButtons.Instance?.UnregisterButton(_menuButton);
                _menuButton = null;
            }
        }

        private void ShowFlowCoordinator()
        {
            BeatSaberUI.MainFlowCoordinator.PresentFlowCoordinator(_flowCoordinator);
        }
    }
}
