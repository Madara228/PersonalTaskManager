using System;
using System.Windows;

namespace PersonalTaskManager
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            // Никаких тем - используем статические цвета из App.xaml
        }
    }
}