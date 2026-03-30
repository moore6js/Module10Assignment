using Microsoft.Extensions.DependencyInjection;
using Module10Assignment.Views;

namespace Module10Assignment
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new NavigationPage(new ContactPage()));
        }
    }
}