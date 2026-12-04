using Microsoft.Extensions.DependencyInjection;
using MisGastos10.View;

namespace MisGastos10
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new SplashPage());
        }
    }
}