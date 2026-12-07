using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

namespace DondeEstoy
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }


        private async void Button_Clicked(object sender, EventArgs e)
        {
            // 1) Permiso (igual que le App 1)
            try
            {
                var permiso = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                if (permiso != PermissionStatus.Granted)
                {
                    lblEstado.Text = "Sin permiso de ubicación.";
                    return;
                }

                // 2) Leer el GPS (Igual que la App 1)

                var peticion = new GeolocationRequest(GeolocationAccuracy.Medium,
                    TimeSpan.FromSeconds(10));

                Location? ubicacion = await Geolocation.Default.GetLocationAsync(peticion);

                if (ubicacion == null)
                {
                    lblEstado.Text = "No se pudo leer el GPS. Intenta de nuevo.";
                    return;
                }

                // 3) La ubicacion del GPS se le pasa directo al mapa
                // La misma clase (Location)

                mapa.MoveToRegion(MapSpan.FromCenterAndRadius(
                    ubicacion, Distance.FromKilometers(1)));

                // 4) Borramos pines viejos y ponemos uno nuevo donde estamos
                mapa.Pins.Clear();

                mapa.Pins.Add(new Pin
                {
                    Label = "Estoy aqui",
                    Location = ubicacion,
                    Type = PinType.Place
                });

                
                lblEstado.Text = $"Latitud: {ubicacion.Latitude:F5}\nLongitud: {ubicacion.Longitude:F5}";
            }

            catch (FeatureNotEnabledException) { lblEstado.Text = "Activa el GPS del celular";}
            catch (FeatureNotSupportedException) { lblEstado.Text = "El equipo no tiene GPS";}
            catch (PermissionException) { lblEstado.Text = "Permiso denegado";}

        }
    }
}