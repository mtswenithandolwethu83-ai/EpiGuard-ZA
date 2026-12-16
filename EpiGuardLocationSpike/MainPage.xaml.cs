namespace EpiGuardLocationSpike
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void GetLocationButton_Clicked(object? sender, EventArgs e)
        {
            try
            {
                LocationStatusLabel.Text = "Requesting location...";

                GetLocationButton.IsEnabled = false;

                // Check whether location permission has been granted
                PermissionStatus permission = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

                // Request permission if it has not been granted
                if (permission != PermissionStatus.Granted)
                {
                    permission = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
                }

                // Stop if permission was denied
                if (permission != PermissionStatus.Granted)
                {
                    LocationStatusLabel.Text = "Location permission was denied.";
                    return;
                }

                // Request the current device location
                GeolocationRequest request = new GeolocationRequest(
                    GeolocationAccuracy.Best,
                    TimeSpan.FromSeconds(10));

                Location? location = await Geolocation.Default.GetLocationAsync(request);

                if (location == null)
                {
                    LocationStatusLabel.Text = "Unable to retrieve location.";
                    return;
                }

                // Display location information
                LatitudeLabel.Text = $"Latitude: {location.Latitude}";
                LongitudeLabel.Text = $"Longitude: {location.Longitude}";
                AccuracyLabel.Text = $"Accuracy: {location.Accuracy} metres";
                UpdateTimeLabel.Text = $"Last update: {DateTime.Now:G}";

                LocationStatusLabel.Text = "Location retrieved successfully!";

            }
            catch (FeatureNotEnabledException)
            {
                LocationStatusLabel.Text = "Please enable location services on your phone.";
            }
            catch (FeatureNotSupportedException)
            {
                LocationStatusLabel.Text = "Location services are not supported.";
            }
            catch (PermissionException)
            {
                LocationStatusLabel.Text = "Location permission error.";
            }
            catch (Exception ex)
            {
                LocationStatusLabel.Text = $"Error: {ex.Message}";
            }
            finally
            {
                 GetLocationButton.IsEnabled = true;
            }
        }
    }
}
