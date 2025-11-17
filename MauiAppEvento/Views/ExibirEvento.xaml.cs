using MauiAppEvento.Models;

namespace MauiAppEvento.Views;

public partial class ExibirEvento : ContentPage
{
    public ExibirEvento()
    {
        InitializeComponent();

        
        pck_evento.ItemsSource = App.ListaEventos;
        pck_evento.ItemDisplayBinding = new Binding("NomeEvento");
    }

    private void Button_Consultar(object sender, EventArgs e)
    {
        if (pck_evento.SelectedItem == null)
        {
            DisplayAlert("Aviso", "Selecione um evento para consultar.", "OK");
            return;
        }

        
        MauiAppEvento.Models.Evento selecionado = (MauiAppEvento.Models.Evento)pck_evento.SelectedItem;

        DisplayAlert(
            "Informações do Evento",
            $"Nome: {selecionado.NomeEvento}\n" +
            $"Local: {selecionado.NomeLocal}\n" +
            $"Início: {selecionado.DataInicio:dd/MM/yyyy}\n" +
            $"Fim: {selecionado.DataFim:dd/MM/yyyy}\n" +
            $"Participantes: {selecionado.QuantParticipante}\n" +
            $"Valor por participante: {selecionado.ValorParticipante:C2}\n" +
            $"Valor total do evento: {(selecionado.ValorParticipante * selecionado.QuantParticipante):C2}\n",

            "OK"
        );
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
}
