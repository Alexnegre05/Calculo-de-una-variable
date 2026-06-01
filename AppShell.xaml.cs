namespace ProyectoMatematicas
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(Ecuaciones), typeof(Ecuaciones));
        }
    }
}
