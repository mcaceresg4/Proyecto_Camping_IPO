using System.Windows;

namespace Proyecto_Camping_IPO
{
    public partial class VentanaAcercaDe : Window
    {
        public VentanaAcercaDe()
        {
            InitializeComponent();
            NumeroVersion.Text = typeof(VentanaAcercaDe).Assembly.GetName().Version.ToString(2);
        }
    }
}
