using ContactApp.Views;
using ContactApp.Views.Login;

namespace ContactApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {

        #if ANDROID
            Android.Runtime.AndroidEnvironment.UnhandledExceptionRaiser += (s, e) =>
                System.Diagnostics.Debug.WriteLine($">>>>>>>>>>>> >>> {e.Exception}");
        #endif

            InitializeComponent();

            Routing.RegisterRoute(nameof(EditContactPage), typeof(EditContactPage));
            Routing.RegisterRoute(nameof(AddContactPage), typeof(AddContactPage));
            Routing.RegisterRoute(nameof(DetailsContactPage), typeof(DetailsContactPage));
        }
    }
}
