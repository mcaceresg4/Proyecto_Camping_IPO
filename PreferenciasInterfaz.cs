using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;

namespace Proyecto_Camping_IPO
{
    internal enum TamanoTexto
    {
        Pequeno = -2,
        Normal = 0,
        Grande = 2,
    }

    internal sealed class PreferenciasInterfaz
    {
        public bool EnIngles { get; set; }
        public bool TemaOscuro { get; set; }
        public TamanoTexto Tamano { get; set; }

        private static readonly Dictionary<string, string> TextosEnIngles = new Dictionary<string, string>
        {
            { "TxtAppTitulo", "Campsite management" },
            { "TxtMenu", "Menu" },
            { "TxtPlegarMenu", "Expand or collapse the menu" },
            { "TxtSalir", "Exit" },
            { "TxtSalirAyuda", "Close the application" },
            { "TxtInicio", "Home" },
            { "TxtReservas", "Bookings" },
            { "TxtBungalows", "Bungalows" },
            { "TxtParcelas", "Pitches" },
            { "TxtMonitores", "Instructors" },
            { "TxtActividades", "Activities" },
            { "TxtAyuda", "Help" },
            { "TxtAcerca", "About" },
            { "TxtAjustes", "Settings" },
            { "TxtCerrar", "Close" },
            { "TxtAceptar", "OK" },
            { "TxtCancelar", "Cancel" },
            { "TxtIdioma", "Language" },
            { "TxtTamano", "Text size" },
            { "TxtTema", "Theme" },
            { "TxtEspanol", "Spanish" },
            { "TxtIngles", "English" },
            { "TxtPequeno", "Small" },
            { "TxtNormal", "Medium" },
            { "TxtGrande", "Large" },
            { "TxtClaro", "Light" },
            { "TxtOscuro", "Dark" },
            { "TxtRestaurar", "Restore defaults" },
            { "TxtMuestra", "Preview" },
            { "TxtAjustesNota", "Changes take effect when you select OK." },
            { "TxtBuscarAyuda", "Search help" },
            { "TxtTemas", "Help topics" },
            { "TxtSinResultados", "No topics match your search." },
            { "TxtAutores", "Project team" },
            { "TxtCurso", "Human–Computer Interaction I · UCLM" },
            { "TxtFecha", "December 2026 · Academic year 2026/2027" },
            { "TxtVersion", "Version" },
            { "TxtPlanoTitulo", "Campsite map" },
            { "TxtLlegadas", "Arrivals today" },
            { "TxtSalidas", "Departures today" },
            { "TxtTitular", "Guest" },
            { "TxtAlojamiento", "Unit" },
            { "TxtHora", "Time" },
            { "TxtBar", "Bar" },
            { "TxtAseos", "Restrooms" },
            { "TxtPiscina", "Pool" },
            { "TxtEmbarcadero", "Dock" },
            { "TxtLibres", "Available" },
            { "TxtOcupados", "Occupied" },
            { "TxtLimpieza", "Cleaning" },
            { "TxtReparacion", "Maintenance" },
            { "TxtEnReparacion", "In repair" },
            { "TxtLibre", "Available" },
            { "TxtOcupado", "Occupied" },
            { "TxtInfoLibres", "Units available to book" },
            { "TxtInfoOcupados", "Units with an ongoing stay" },
            { "TxtInfoLimpieza", "Units awaiting cleaning" },
            { "TxtInfoReparacion", "Units unavailable for maintenance" },
        };

        private static readonly Dictionary<string, string> ColoresOscuros = new Dictionary<string, string>
        {
            { "Fondo", "#1C241F" },
            { "Superficie", "#243028" },
            { "Suave", "#2D3C31" },
            { "Seleccion", "#3B5241" },
            { "Texto", "#E9F0EA" },
            { "Secundario", "#B9C9BD" },
            { "Titulo", "#D7EBD8" },
            { "Linea", "#47594B" },
            { "Cabecera", "#263F30" },
            { "Verde", "#42674C" },
            { "VerdeHover", "#527B5C" },
            { "Plano", "#26352B" },
            { "Camino", "#455A49" },
            { "Zona", "#34463A" },
            { "BordeZona", "#5E7564" },
            { "FondoLibre", "#314B38" },
            { "BordeLibre", "#5F8566" },
            { "FondoOcupado", "#573936" },
            { "BordeOcupado", "#9D6B65" },
            { "FondoLimpieza", "#514827" },
            { "BordeLimpieza", "#8F7D45" },
            { "FondoReparacion", "#553E2B" },
            { "BordeReparacion", "#926B4B" },
        };

        private static Dictionary<string, object> valoresOriginales;

        public void Aplicar()
        {
            ResourceDictionary recursos = Application.Current.Resources;
            if (valoresOriginales == null)
            {
                valoresOriginales = TextosEnIngles.Keys.Concat(ColoresOscuros.Keys)
                    .ToDictionary(clave => clave, clave => recursos[clave]);
            }

            foreach (var texto in TextosEnIngles)
                recursos[texto.Key] = EnIngles ? (object)texto.Value : valoresOriginales[texto.Key];

            foreach (var color in ColoresOscuros)
            {
                recursos[color.Key] = TemaOscuro
                    ? new SolidColorBrush((Color)ColorConverter.ConvertFromString(color.Value))
                    : valoresOriginales[color.Key];
            }

            int ajuste = (int)Tamano;
            recursos["LetraPequena"] = 12.0 + ajuste;
            recursos["LetraBase"] = 14.0 + ajuste;
            recursos["LetraSeccion"] = 18.0 + ajuste;
            recursos["LetraTitulo"] = 26.0 + ajuste;
        }
    }
}
