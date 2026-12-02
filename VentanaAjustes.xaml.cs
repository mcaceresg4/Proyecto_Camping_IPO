using System.Windows;

namespace Proyecto_Camping_IPO
{
    public partial class VentanaAjustes : Window
    {
        internal PreferenciasInterfaz Resultado { get; private set; }

        internal VentanaAjustes(PreferenciasInterfaz preferencias)
        {
            InitializeComponent();
            MostrarPreferencias(preferencias);
        }

        private void MostrarPreferencias(PreferenciasInterfaz preferencias)
        {
            OpcionEspanol.IsChecked = !preferencias.EnIngles;
            OpcionIngles.IsChecked = preferencias.EnIngles;
            TemaClaro.IsChecked = !preferencias.TemaOscuro;
            TemaOscuro.IsChecked = preferencias.TemaOscuro;
            TextoPequeno.IsChecked = preferencias.Tamano == TamanoTexto.Pequeno;
            TextoNormal.IsChecked = preferencias.Tamano == TamanoTexto.Normal;
            TextoGrande.IsChecked = preferencias.Tamano == TamanoTexto.Grande;
        }

        private void Restaurar_Click(object sender, RoutedEventArgs e)
        {
            MostrarPreferencias(new PreferenciasInterfaz());
        }

        private void Aceptar_Click(object sender, RoutedEventArgs e)
        {
            Resultado = new PreferenciasInterfaz
            {
                EnIngles = OpcionIngles.IsChecked == true,
                TemaOscuro = TemaOscuro.IsChecked == true,
                Tamano = TextoPequeno.IsChecked == true ? TamanoTexto.Pequeno
                    : TextoGrande.IsChecked == true ? TamanoTexto.Grande : TamanoTexto.Normal,
            };
            DialogResult = true;
        }
    }
}
