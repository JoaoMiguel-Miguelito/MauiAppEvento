using MauiAppEvento.Models;

namespace MauiAppEvento
{
    public partial class App : Application
    {

        public static List<Evento> ListaEventos { get; set; } = new List<Evento>();

        public App()
        {
            InitializeComponent();
            MainPage = new NavigationPage(new Views.EventoPage());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 700;

            return window;
        }
    }
}