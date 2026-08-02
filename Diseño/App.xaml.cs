using MahApps.Metro;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace Diseño
{
    /// <summary>
    /// Lógica de interacción para App.xaml
    /// </summary>
    public partial class App : Application
    {

        protected override void OnStartup(StartupEventArgs e)
        {








            ThemeManager.AddAccent("Light", new Uri("pack://application:,,,/Diseño;component/Recursos/LightBlue.xaml"));
            ThemeManager.AddAccent("Dark", new Uri("pack://application:,,,/Diseño;component/Recursos/DarkBlue.xaml"));
           
            base.OnStartup(e);




            base.OnStartup(e);
        }
    }
}