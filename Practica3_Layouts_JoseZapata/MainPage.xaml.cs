namespace Practica3_Layouts_JoseZapata

{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }
        private async void OnFormularioClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new FormularioPage());
        }

        private async void OnDashboardClicked(object sender, EventArgs e)
        {
            
            await Navigation.PushAsync(new DashboardPage());
            
        }

        private async void OnGaleriaClicked(object sender, EventArgs e)
        {
            
            await Navigation.PushAsync(new GaleriaPage());
            
        }

        private async void OnPerfilClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new PerfilPage());
        }
    }   
}
