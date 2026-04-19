using Zenject;
using AutoItControl.Models;
using AutoItControl.Configuration;

namespace AutoItControl.Installers
{
    public class AutoItGameInstaller : Installer
    {
        public override void InstallBindings()
        {
            if (PluginConfig.Instance.enableTimeBasedAutoIt)
            {
                this.Container.BindInterfacesAndSelfTo<AutoItController>().AsCached().NonLazy();
            }
            if (PluginConfig.Instance.enableEventBasedAutoIt)
            {
                this.Container.BindInterfacesAndSelfTo<AutoItEventManager>().AsCached().NonLazy();
            }
        }
    }
}
