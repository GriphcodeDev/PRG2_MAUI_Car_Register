using PRG_MAUI_Car_Register.Model;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Numerics;

namespace PRG_MAUI_Car_Register.View;

public partial class MainPage : ContentPage
{
    private ObservableCollection<Vehicle> vehicleList = new();

    public MainPage()
    {
        InitializeComponent();
        pickerType.SelectedIndex = 0;

        listViewVehicles.ItemsSource = vehicleList.Select(v => v.GetDescription()).ToList();
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        try
        {

            Vehicle vehicle;


            if(pickerType.SelectedIndex == 0)
            {
                vehicle = new Car(entryRegistrationNumber.Text);
            }
            else if (pickerType.SelectedIndex == 1)
            {
                vehicle = new MC(entryRegistrationNumber.Text);
            }
            else
            {
                vehicle = new Truck(entryRegistrationNumber.Text);
            }

            vehicle.Manufacturer = entryManufacturer.Text;
            vehicle.Model = entryModel.Text;

            vehicleList.Add(vehicle);

            entryRegistrationNumber.Text = "";
            entryManufacturer.Text = "";
            entryModel.Text = "";

            listViewVehicles.ItemsSource = null;
            listViewVehicles.ItemsSource = vehicleList;

            ClearTextFields();
        }

        // här "fångas" eventuella felmeddelanden från Vehicle
        catch (ArgumentException ex)
        {
            DisplayAlert("Fel", ex.Message, "OK");
        }
    }

    private void OnRadioCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (e.Value != true) return;

        // Skapa en temporär filtrerad lista baserat på vilken radioknapp som är vald
        List<Vehicle> filteredList;

        if (radioCar.IsChecked)
        {
            filteredList = vehicleList.Where(v => v.VehicleType == Vehicle.Type.Bil).ToList();
        }
        else if (radioMC.IsChecked)
        {
            filteredList = vehicleList.Where(v => v.VehicleType == Vehicle.Type.MC).ToList();
        }
        else if (radioTruck.IsChecked)
        {
            filteredList = vehicleList.Where(v => v.VehicleType == Vehicle.Type.Lastbil).ToList();
        }
        else
        {
            // Om "Alla" är vald, visa hela listan
            filteredList = vehicleList;
        }

        listViewVehicles.ItemsSource = filteredList;
    }

    private void UpdateList()
    {
        List<string> decriptions = new List<string>();

        foreach (Vehicle vehicle in vehicleList)
        {
            if (radioAll.IsChecked)
            {
                decriptions.Add(vehicle.GetDescription());
            }
            else if (radioCar.IsChecked && vehicle is Car) {
                decriptions.Add(vehicle.GetDescription());
            }
            else if (radioMC.IsChecked && vehicle is MC)
            {
                decriptions.Add(vehicle.GetDescription());
            }
            else if (radioTruck.IsChecked && vehicle is Truck)
            {
                decriptions.Add(vehicle.GetDescription());
            }
        }

        listViewVehicles.ItemsSource = decriptions;

    }
    private void OnSearchClicked(object sender, EventArgs e)
    {
        string searchTerm = entrySearchRegistrationNumber.Text?.ToLower();

        if (string.IsNullOrEmpty(searchTerm))
        {
            entrySearchRegistrationNumber.Text = "Ange ett registreringsnummer för att söka.";
            return;
        }

        var foundVehicle = vehicleList.FirstOrDefault(v => v.RegistrationNumber?.ToLower() == searchTerm);

        if (foundVehicle != null)
        {
            labelSearchResult.Text = $"Fordon hittat:\n" +
                                     $"Registreringsnummer: {foundVehicle.RegistrationNumber}\n" +
                                     $"Tillverkare: {foundVehicle.Manufacturer}\n" +
                                     $"Modell: {foundVehicle.Model}\n" +
                                     $"Typ: {foundVehicle.VehicleType}";
        }
        else
        {
            labelSearchResult.Text = "Inget fordon hittades med det registreringsnumret.";
        }
    }

    private void ClearTextFields()
    {
        entryRegistrationNumber.Text = string.Empty;
        entryManufacturer.Text = string.Empty;
        entryModel.Text = string.Empty;
    }
}
