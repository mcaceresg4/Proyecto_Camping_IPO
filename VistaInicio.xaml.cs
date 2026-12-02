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
    public class Alojamiento
    {
        public string Codigo { get; set; }
        public string Estado { get; set; }
        public int Fila { get; set; }
        public int Columna { get; set; }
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
            ActualizarEncabezados();
        }

        internal void ActualizarEncabezados()
        {
            foreach (var tabla in new[] { TablaLlegadas, TablaSalidas })
            {
                tabla.Columns[0].Header = FindResource("TxtTitular");
                tabla.Columns[1].Header = FindResource("TxtAlojamiento");
                tabla.Columns[2].Header = FindResource("TxtHora");
            }
        }

        private void AjustarDistribucion(object sender, SizeChangedEventArgs e)
        {
            if (!e.WidthChanged)
                return;

            double ancho = e.NewSize.Width;
            const double espacioEntreBloques = 24;
            bool mostrarMovimientosAlLado = ancho >= 840;
            bool mostrarTablasEnParalelo = !mostrarMovimientosAlLado && ancho >= 660;

            LeyendaEstados.Columns = ancho >= 540 ? 4 : 2;
            Grid.SetColumnSpan(BloquePlano, mostrarMovimientosAlLado ? 1 : 2);
            Grid.SetRow(BloqueMovimientos, mostrarMovimientosAlLado ? 0 : 1);
            Grid.SetColumn(BloqueMovimientos, mostrarMovimientosAlLado ? 1 : 0);
            Grid.SetColumnSpan(BloqueMovimientos, mostrarMovimientosAlLado ? 1 : 2);
            BloqueMovimientos.Margin = mostrarMovimientosAlLado
                ? new Thickness(espacioEntreBloques, 0, 0, 0)
                : new Thickness(0, espacioEntreBloques, 0, 0);

            int columnasPorTabla = mostrarTablasEnParalelo ? 1 : 2;
            Grid.SetColumnSpan(BloqueLlegadas, columnasPorTabla);
            Grid.SetColumnSpan(BloqueSalidas, columnasPorTabla);
            Grid.SetRow(BloqueSalidas, mostrarTablasEnParalelo ? 0 : 1);
            Grid.SetColumn(BloqueSalidas, mostrarTablasEnParalelo ? 1 : 0);
            BloqueSalidas.Margin = mostrarTablasEnParalelo
                ? new Thickness(espacioEntreBloques, 0, 0, 0)
                : new Thickness(0, 18, 0, 0);
        }

        private void CargarDatosPrueba()
        {
            const string L = "Libre", O = "Ocupado", C = "En limpieza", R = "En reparación";

            // Las filas y columnas mantienen la distribución del boceto.
            var alojamientos = new List<Alojamiento>
            {
                new Alojamiento { Codigo = "P-01", Estado = L, Fila = 0, Columna = 0 },
                new Alojamiento { Codigo = "P-02", Estado = L, Fila = 0, Columna = 1 },
                new Alojamiento { Codigo = "P-03", Estado = O, Fila = 0, Columna = 2 },
                new Alojamiento { Codigo = "P-04", Estado = O, Fila = 0, Columna = 3 },
                new Alojamiento { Codigo = "P-05", Estado = R, Fila = 0, Columna = 4 },
                new Alojamiento { Codigo = "B-01", Estado = O, Fila = 1, Columna = 0 },
                new Alojamiento { Codigo = "B-02", Estado = O, Fila = 1, Columna = 1 },
                new Alojamiento { Codigo = "B-03", Estado = L, Fila = 1, Columna = 2 },
                new Alojamiento { Codigo = "B-04", Estado = L, Fila = 1, Columna = 3 },
                new Alojamiento { Codigo = "P-06", Estado = L, Fila = 1, Columna = 4 },
                new Alojamiento { Codigo = "B-05", Estado = L, Fila = 3, Columna = 0 },
                new Alojamiento { Codigo = "B-06", Estado = O, Fila = 3, Columna = 1 },
                new Alojamiento { Codigo = "B-07", Estado = C, Fila = 3, Columna = 2 },
                new Alojamiento { Codigo = "B-08", Estado = C, Fila = 3, Columna = 3 },
                new Alojamiento { Codigo = "P-07", Estado = O, Fila = 3, Columna = 4 },
                new Alojamiento { Codigo = "B-09", Estado = O, Fila = 4, Columna = 0 },
                new Alojamiento { Codigo = "B-10", Estado = R, Fila = 4, Columna = 1 },
                new Alojamiento { Codigo = "B-11", Estado = C, Fila = 4, Columna = 2 },
                new Alojamiento { Codigo = "B-12", Estado = O, Fila = 4, Columna = 3 },
                new Alojamiento { Codigo = "P-08", Estado = O, Fila = 4, Columna = 4 },
                new Alojamiento { Codigo = "P-09", Estado = R, Fila = 5, Columna = 0 },
                new Alojamiento { Codigo = "B-13", Estado = O, Fila = 5, Columna = 1 },
                new Alojamiento { Codigo = "B-14", Estado = L, Fila = 5, Columna = 2 },
                new Alojamiento { Codigo = "B-15", Estado = O, Fila = 5, Columna = 3 },
            };

            PlanoAlojamientos.ItemsSource = alojamientos;

            // Los contadores se calculan a partir de los datos
            NumLibres.Text = alojamientos.Count(a => a.Estado == L).ToString();
            NumOcupados.Text = alojamientos.Count(a => a.Estado == O).ToString();
            NumReparacion.Text = alojamientos.Count(a => a.Estado == R).ToString();
            NumLimpieza.Text = alojamientos.Count(a => a.Estado == C).ToString();

            TablaLlegadas.ItemsSource = new List<Movimiento>
            {
                new Movimiento { Titular = "M. Pérez", Alojamiento = "B-06", Hora = "08:00" },
                new Movimiento { Titular = "R. Ortega", Alojamiento = "P-02", Hora = "16:00" },
                new Movimiento { Titular = "J. López", Alojamiento = "B-01", Hora = "19:30" },
            };

            TablaSalidas.ItemsSource = new List<Movimiento>
            {
                new Movimiento { Titular = "S. Kong", Alojamiento = "P-04", Hora = "10:20" },
                new Movimiento { Titular = "L. Díaz", Alojamiento = "B-02", Hora = "21:30" },
            };
        }
    }
}
