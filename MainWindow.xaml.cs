using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Proyecto_Camping_IPO
{
    /// <summary>
    /// Lógica de interacción para MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ZonaContenido.Content = new VistaInicio();



        }

        private void BotonMenu_Click(object sender, RoutedEventArgs e)
        {
            MenuLateral.Width = MenuLateral.Width == 60 ? 180 : 60;
        }

        private void MenuInferior_Click(object sender, MouseButtonEventArgs e)
        {
            var item = ItemsControl.ContainerFromElement(MenuInferior, e.OriginalSource as DependencyObject) as ListBoxItem;
            if (item == null) return;

            switch (item.Content.ToString())
            {
                case "Ajustes":
                    // new VentanaAjustes().ShowDialog();
                    MessageBox.Show("Ventana de ajustes (pendiente)", "Ajustes");
                    break;
                case "Ayuda":
                    // new VentanaAyuda().ShowDialog();
                    MessageBox.Show("Ventana de ayuda (pendiente)", "Ayuda");
                    break;
                case "Acerca de":
                    // new VentanaAcercaDe().ShowDialog();
                    MessageBox.Show("Prototipo Camping v1.0", "Acerca de");
                    break;
            }

            MenuInferior.SelectedIndex = -1;   // no se queda marcado
        }

    }
}
