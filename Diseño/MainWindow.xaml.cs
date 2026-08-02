using MahApps.Metro.Controls;
using MahApps.Metro.Controls.Dialogs;
using System.Windows;
using System.Windows.Controls;
using Negocio;
using System;
using MahApps.Metro;

namespace Diseño
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public MainWindow()
        {
            InitializeComponent();
            CargarCombos();
            
        }

        private void CargarCombos() {

          
            CMBOXORIGEN.ItemsSource = Enum.GetValues(typeof(Viaje.ComboOrigen));
            CMBOBOXDESTINO.ItemsSource = Enum.GetValues(typeof(Viaje.ComboDestino));

            CMBOBOXPERSONAS.ItemsSource = Enum.GetValues(typeof(Viaje.ComboCantPersonas));



        }
        


        private async void Tile_BuscarAsync(object sender, RoutedEventArgs e)
        {
            await this.ShowMessageAsync("Informacion", "Viaje Encontrado");
        }

        private void Tile_Click(object sender, RoutedEventArgs e)
        {
           

            Pagar pag = new Pagar();
            pag.Owner = this;
            pag.ShowDialog();
        }

        private void Tile_LimpiarAsync(object sender, RoutedEventArgs e)
        {
          
            this.CMBOBOXDESTINO.Text = " ";
            this.CMBOXORIGEN.Text = " ";
            this.DTEFECHAVIAJE.Text = " ";
        }
#region Region no tocar
        private void TXTPASAJEROS_TextChanged(object sender, TextChangedEventArgs e)
        {

        }


        private void Button_Buscar(object sender, RoutedEventArgs e)
        {

        }

        #endregion


        #region Alto_Contraste
        bool Contraste = false;

        private void Tile_Contraste(object sender, RoutedEventArgs e)
        {

            var rd = new ResourceDictionary();


            if (Contraste == false)
            {

                ThemeManager.ChangeAppStyle(Application.Current,
                                          ThemeManager.GetAccent("Light"),
                                          ThemeManager.GetAppTheme("BaseDark"));


                Contraste = true;
            }
            else
            {

                ThemeManager.ChangeAppStyle(Application.Current,
                                          ThemeManager.GetAccent("Dark"),
                                          ThemeManager.GetAppTheme("BaseLight"));

                Contraste = false;
            }
            Application.Current.Resources.MergedDictionaries.Add(rd);
        }



        public void aplicar() {




        }




        #endregion

        private void CMBOXORIGEN_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void CMBOBOXDESTINO_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            switch (CMBOBOXDESTINO.SelectedIndex)
            {  
                case 0: TXTBPRECIO.Text = "$450.000"; break;
                case 1: TXTBPRECIO.Text = "$300.000"; break;
                case 2: TXTBPRECIO.Text = "$700.000"; break;

                default: TXTBPRECIO.Text = "$000.000"; break;


            }


        }
     
        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void RichTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

    
    }




}