using Projecte_2_MAUI.Utils;

namespace Projecte_2_MAUI.Pagines;

public partial class Cataleg : ContentPage
{
	public Cataleg()
	{
		InitializeComponent();
		cosas.ItemsSource = ApiClient.GetProductes().Result;
    }
}