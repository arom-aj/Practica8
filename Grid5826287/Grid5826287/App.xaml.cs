using Microsoft.Extensions.DependencyInjection;

namespace Grid5826287
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Grid());
        }
    }
}