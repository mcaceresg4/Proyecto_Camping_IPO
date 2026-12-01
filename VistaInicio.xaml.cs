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
    /// Lógica de interacción para VistaInicio.xaml
    /// </summary>
    public class Alojamiento
    {
        public string Codigo { get; set; }
        public string Estado { get; set; }   // Libre, Ocupado, En limpieza, En reparación
    }

    public class Movimiento
    {
        public string Titular { get; set; }
        public string Alojamiento { get; set; }
        public string Hora { get; set; }
    }

    public partial class VistaInicio : UserControl
    {
        public VistaInicio()
        {
            InitializeComponent();
            CargarDatosPrueba();
        }

        private void CargarDatosPrueba()
        {
            const string L = "Libre", O = "Ocupado", C = "En limpieza", R = "En reparación";

            var alojamientos = new List<Alojamiento>
    {
        new Alojamiento { Codigo = "P-01", Estado = L }, new Alojamiento { Codigo = "P-02", Estado = L },
        new Alojamiento { Codigo = "P-03", Estado = O }, new Alojamiento { Codigo = "P-04", Estado = O },
        new Alojamiento { Codigo = "P-05", Estado = R },
        new Alojamiento { Codigo = "B-01", Estado = O }, new Alojamiento { Codigo = "B-02", Estado = O },
        new Alojamiento { Codigo = "B-03", Estado = L }, new Alojamiento { Codigo = "B-04", Estado = L },
        new Alojamiento { Codigo = "P-06", Estado = L },
        new Alojamiento { Codigo = "B-05", Estado = L }, new Alojamiento { Codigo = "B-06", Estado = O },
        new Alojamiento { Codigo = "B-07", Estado = C }, new Alojamiento { Codigo = "B-08", Estado = C },
        new Alojamiento { Codigo = "P-07", Estado = O },
        new Alojamiento { Codigo = "B-09", Estado = O }, new Alojamiento { Codigo = "B-10", Estado = R },
        new Alojamiento { Codigo = "B-11", Estado = C }, new Alojamiento { Codigo = "B-12", Estado = O },
        new Alojamiento { Codigo = "P-08", Estado = O },
        new Alojamiento { Codigo = "P-09", Estado = R }, new Alojamiento { Codigo = "B-13", Estado = O },
        new Alojamiento { Codigo = "B-14", Estado = L }, new Alojamiento { Codigo = "B-15", Estado = O },
    };

            PlanoAlojamientos.ItemsSource = alojamientos;

            // Los contadores se calculan a partir de los datos
            NumLibres.Text = alojamientos.Count(a => a.Estado == L).ToString();
            NumOcupados.Text = alojamientos.Count(a => a.Estado == O).ToString();
            NumReparacion.Text = alojamientos.Count(a => a.Estado == R).ToString();
            NumLimpieza.Text = alojamientos.Count(a => a.Estado == C).ToString();

            TablaLlegadas.ItemsSource = new List<Movimiento>
    {
        new Movimiento { Titular = "R. Ortega", Alojamiento = "P-02", Hora = "16:00" },
        new Movimiento { Titular = "J. López",  Alojamiento = "B-01", Hora = "19:30" },
        new Movimiento { Titular = "M. Pérez",  Alojamiento = "B-06", Hora = "08:00" },
    };

            TablaSalidas.ItemsSource = new List<Movimiento>
    {
        new Movimiento { Titular = "S. Kong", Alojamiento = "P-04", Hora = "10:20" },
        new Movimiento { Titular = "L. Díaz", Alojamiento = "B-02", Hora = "21:30" },
    };
        }

    }
}