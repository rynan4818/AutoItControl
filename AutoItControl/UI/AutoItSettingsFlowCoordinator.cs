using BeatSaberMarkupLanguage;
using HMUI;
using Zenject;

namespace AutoItControl.UI
{
    internal class AutoItSettingsFlowCoordinator : FlowCoordinator
    {
        private AutoItSettingsListViewController _listViewController;

        [Inject]
        public void Construct(AutoItSettingsListViewController listViewController)
        {
            _listViewController = listViewController;
        }

        protected override void DidActivate(bool firstActivation, bool addedToHierarchy, bool screenSystemEnabling)
        {
            if (firstActivation)
            {
                SetTitle("AutoIt Control Settings");
                showBackButton = true;
                ProvideInitialViewControllers(_listViewController);
            }
        }

        protected override void BackButtonWasPressed(ViewController topViewController)
        {
            BeatSaberUI.MainFlowCoordinator.DismissFlowCoordinator(this);
            base.BackButtonWasPressed(topViewController);
        }
    }
}
