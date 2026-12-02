using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Proyecto_Camping_IPO
{
    public partial class MainWindow : Window
    {
        private PreferenciasInterfaz preferencias = new PreferenciasInterfaz();

        public MainWindow()
        {
            InitializeComponent();
            ZonaContenido.Content = new VistaInicio();
        }

        private void BotonMenu_Click(object sender, RoutedEventArgs e)
        {
            MenuLateral.Width = MenuLateral.Width == 60 ? 180 : 60;
        }

        private void Ventana_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.F1)
                return;

            e.Handled = true;
            MostrarAyuda();
        }

        private void MenuInferior_Click(object sender, MouseButtonEventArgs e)
        {
            var item = ItemsControl.ContainerFromElement(MenuInferior, e.OriginalSource as DependencyObject) as ListBoxItem;
            AbrirUtilidad(item);
        }

        private void MenuInferior_Tecla(object sender, KeyEventArgs e)
        {
            if (e.Key != Key.Enter && e.Key != Key.Space)
                return;

            var item = ItemsControl.ContainerFromElement(MenuInferior, e.OriginalSource as DependencyObject) as ListBoxItem;
            if (item == null)
                return;

            e.Handled = true;
            AbrirUtilidad(item);
        }

        private void AbrirUtilidad(ListBoxItem item)
        {
            if (item == null)
                return;

            if (item == MenuAjustes)
            {
                var ventana = new VentanaAjustes(preferencias) { Owner = this };
                if (ventana.ShowDialog() == true)
                {
                    preferencias = ventana.Resultado;
                    preferencias.Aplicar();
                    if (ZonaContenido.Content is VistaInicio inicio)
                        inicio.ActualizarEncabezados();
                }
            }
            else if (item == MenuAyuda)
            {
                MostrarAyuda();
            }
            else if (item == MenuAcerca)
            {
                var ventana = new VentanaAcercaDe { Owner = this };
                ventana.ShowDialog();
            }

            MenuInferior.SelectedIndex = -1;
        }

        private void MostrarAyuda()
        {
            var ventana = new VentanaAyuda(preferencias.EnIngles) { Owner = this };
            ventana.ShowDialog();
        }
    }
}
