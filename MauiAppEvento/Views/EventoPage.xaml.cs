using MauiAppHotel.Views;

namespace MauiAppEvento.Views;

public partial class EventoPage : ContentPage
{
    internal string NomeEvento;
    internal DateTime DataInicio;
    internal DateTime DataFim;
    internal int QuantParticipante;
    internal string NomeLocal;
    internal double ValorParticipante;

    public EventoPage()
	{
		InitializeComponent();
	}

    private void Button_Cadastro(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Cadastrar_Evento()
        {

        });


    }

    private void Button_Consulta(object sender, EventArgs e)
    {
        Navigation.PushAsync(new ExibirEvento()
        {

        });
    }

     private void Button_Sobre(object sender, EventArgs e)
    {
        Navigation.PushAsync(new Sobre()
        {

        });
    }
}