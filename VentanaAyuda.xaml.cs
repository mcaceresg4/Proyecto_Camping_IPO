using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Proyecto_Camping_IPO
{
    public partial class VentanaAyuda : Window
    {
        private readonly IReadOnlyList<TemaAyuda> temas;

        internal VentanaAyuda(bool enIngles)
        {
            temas = enIngles ? TemasIngles : TemasEspanol;
            InitializeComponent();
            FiltrarTemas();
        }

        private sealed class TemaAyuda
        {
            public string Titulo { get; }
            public string Contenido { get; }

            public TemaAyuda(string titulo, string contenido)
            {
                Titulo = titulo;
                Contenido = contenido;
            }
        }

        private static readonly TemaAyuda[] TemasEspanol =
        {
            new TemaAyuda("Primeros pasos",
                "En Inicio puedes consultar el estado de cada alojamiento y las llegadas y salidas previstas para hoy.\n\n" +
                "Pulsa Menú para desplegar o plegar la barra lateral. Si está plegada, deja el puntero sobre un icono para leer su nombre.\n\n" +
                "Pulsa F1 desde la ventana principal para abrir esta ayuda."),
            new TemaAyuda("Gestión de reservas",
                "Consulta Llegadas hoy y Salidas hoy para ver el titular, el código del alojamiento y la hora prevista. El código te permite ubicar la parcela o el bungalow en el plano.\n\n" +
                "En esta versión del prototipo puedes consultar los movimientos de ejemplo. La creación y edición de reservas están pendientes."),
            new TemaAyuda("Alojamientos",
                "Localiza un alojamiento por su código. Los que empiezan por P son parcelas y los que empiezan por B son bungalows.\n\n" +
                "Cada ficha indica si está libre, ocupada, en limpieza o en reparación. Los contadores superiores resumen los cuatro estados."),
            new TemaAyuda("Preguntas frecuentes",
                "¿Cómo cambio el tamaño del texto, el tema o el idioma?\nAbre Ajustes, elige tus preferencias y pulsa Aceptar.\n\n" +
                "¿Cómo vuelvo a la configuración inicial?\nEn Ajustes, pulsa Restaurar valores por defecto y después Aceptar."),
        };

        private static readonly TemaAyuda[] TemasIngles =
        {
            new TemaAyuda("Getting started",
                "Home shows the status of each unit and today's scheduled arrivals and departures.\n\n" +
                "Select Menu to expand or collapse the sidebar. When collapsed, hover over an icon to read its name.\n\n" +
                "Press F1 from the main window to open this help."),
            new TemaAyuda("Managing bookings",
                "Check Arrivals today and Departures today for each guest, their unit code and the expected time. Use the code to find the unit on the map.\n\n" +
                "This prototype displays sample arrivals and departures. Creating and editing bookings are still pending."),
            new TemaAyuda("Accommodation",
                "Find units by their code. Codes beginning with P are pitches, and codes beginning with B are bungalows.\n\n" +
                "Each unit shows whether it is available, occupied, being cleaned or under maintenance. The counters above the map summarise these statuses."),
            new TemaAyuda("Frequently asked questions",
                "How do I change the text size, theme or language?\nOpen Settings, choose your preferences and select OK.\n\n" +
                "How do I restore the initial settings?\nIn Settings, select Restore defaults and then OK."),
        };

        private void Busqueda_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (ListaTemas != null)
                FiltrarTemas();
        }

        private void FiltrarTemas()
        {
            string filtro = Busqueda.Text.Trim();
            var comparador = CultureInfo.InvariantCulture.CompareInfo;
            const CompareOptions opciones = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
            var coincidencias = temas.Where(tema => filtro.Length == 0
                || comparador.IndexOf(tema.Titulo, filtro, opciones) >= 0
                || comparador.IndexOf(tema.Contenido, filtro, opciones) >= 0).ToList();

            ListaTemas.ItemsSource = coincidencias;
            ListaTemas.SelectedIndex = coincidencias.Count == 0 ? -1 : 0;
            MostrarTema();
        }

        private void ListaTemas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            MostrarTema();
        }

        private void MostrarTema()
        {
            if (TituloTema == null || ContenidoTema == null)
                return;

            var tema = ListaTemas.SelectedItem as TemaAyuda;
            TituloTema.Text = tema != null ? tema.Titulo : "";
            TituloTema.Visibility = tema != null ? Visibility.Visible : Visibility.Collapsed;
            ContenidoTema.Text = tema != null ? tema.Contenido : (string)FindResource("TxtSinResultados");
        }
    }
}
