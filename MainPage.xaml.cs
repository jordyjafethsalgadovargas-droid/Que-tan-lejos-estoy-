using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace QueTanLejosEstoyJJ
{
    public partial class MainPage : ContentPage
    {
        private static readonly Location UbicacionTegucigalpa = new(14.1058, -87.2047);

        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnUbicacion_Clicked(object sender, EventArgs e)
        {
            try
            {
                // 1) Permiso (igual que la App 1)
                var permiso = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                if (permiso != PermissionStatus.Granted)
                {
                    lblEstado.Text = "Sin permiso de ubicacion.";
                    return;
                }

                // 2) Leer el GPS (igual que la App 1)
                var peticion = new GeolocationRequest(GeolocationAccuracy.Medium,
                TimeSpan.FromSeconds(10));

                Location? ubicacion = await Geolocation.Default.GetLocationAsync(peticion);

                if (ubicacion == null)
                {
                    lblEstado.Text = "No se pudo leer el GPS";
                    return;
                }

                // 3) Calculamos la distancia en linea recta hasta Tegucigalpa
                double distancia = Location.CalculateDistance(
                    ubicacion,
                    UbicacionTegucigalpa,
                    DistanceUnits.Kilometers);

                var centro = new Location(
                    (ubicacion.Latitude + UbicacionTegucigalpa.Latitude) / 2,
                    (ubicacion.Longitude + UbicacionTegucigalpa.Longitude) / 2);

                mapa.MoveToRegion(MapSpan.FromCenterAndRadius(
                    centro,
                    Distance.FromKilometers(Math.Max(distancia / 2, 1))));

                // 4) Borramos pines viejos y ponemos los dos puntos
                mapa.Pins.Clear();

                mapa.Pins.Add(new Pin
                {
                    Label = "Estoy aqui",
                    Location = ubicacion,
                    Type = PinType.Place
                });

                mapa.Pins.Add(new Pin
                {
                    Label = "Tegucigalpa, Honduras",
                    Location = UbicacionTegucigalpa,
                    Type = PinType.Place
                });

                lblEstado.Text = $"Distancia en línea recta: {distancia:F2} km";

            }
            catch (FeatureNotEnabledException) { lblEstado.Text = "Enciende el GPS."; }
            catch (FeatureNotSupportedException) { lblEstado.Text = "Este equipo no tiene GPS."; }
            catch (PermissionException) { lblEstado.Text = "Permiso denegado"; }
        }
    }
}
