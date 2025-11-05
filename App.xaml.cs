using System.Windows;

namespace Presniakova
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            Authorization authorization = new Authorization();
            authorization.Show();
        }
    }
}

