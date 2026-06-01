namespace ProyectoMatematicas
{
    public partial class MainPage : ContentPage
    {
        

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnEcuacionesClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(nameof(Ecuaciones));
        }
    }
}
