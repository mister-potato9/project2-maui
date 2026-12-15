namespace Projecte_2_MAUI
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            count++;

            if (count == 1)
                CounterBtn.Text = $"He sacrificado {count} vez al dios Mapachil";
            else
                CounterBtn.Text = $"He sacrificado {count} veces al dios Mapachil";

            SemanticScreenReader.Announce(CounterBtn.Text);
        }

        private void btDesplazamiento_Clicked(object sender, EventArgs e)
        {

        }
    }
}
