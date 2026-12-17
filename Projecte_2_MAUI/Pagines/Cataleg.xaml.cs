using Projecte_2_MAUI.Utils;

namespace Projecte_2_MAUI.Pagines;

public partial class Cataleg : ContentPage
{
	public Cataleg()
	{
		InitializeComponent();
		
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        try
        {


            cosas.ItemsSource = await ApiClient.GetProductes();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"No s'han pogut carregar els productes: {ex.Message}", "OK");
        }
    }
}