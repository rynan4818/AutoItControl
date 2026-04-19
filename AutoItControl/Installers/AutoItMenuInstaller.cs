using Zenject;
using AutoItControl.UI;

namespace AutoItControl.Installers
{
    internal class AutoItMenuInstaller : Installer
    {
        public override void InstallBindings()
        {
            Container.BindInterfacesAndSelfTo<AutoItSettingsListViewController>().FromNewComponentAsViewController().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<AutoItSettingsFlowCoordinator>().FromNewComponentOnNewGameObject().AsSingle().NonLazy();
            Container.BindInterfacesAndSelfTo<AutoItSettingsMenuButtonController>().AsSingle().NonLazy();
        }
    }
}
