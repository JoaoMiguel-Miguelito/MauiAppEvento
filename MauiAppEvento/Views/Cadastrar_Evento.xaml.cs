using MauiAppEvento.Models;

namespace MauiAppEvento.Views;

public partial class Cadastrar_Evento : ContentPage
{
    public Cadastrar_Evento()
    {
        InitializeComponent();

        dtpck_comeco.MinimumDate = DateTime.Now;
        dtpck_comeco.MaximumDate = DateTime.Now.AddMonths(1);

        dtpck_fim.MinimumDate = dtpck_comeco.Date.AddDays(1);
        dtpck_fim.MaximumDate = dtpck_comeco.Date.AddMonths(6);
    }

    private void dtpck_comeco_DateSelected(object sender, DateChangedEventArgs e)
    {
        dtpck_fim.MinimumDate = dtpck_comeco.Date.AddDays(1);
        dtpck_fim.MaximumDate = dtpck_comeco.Date.AddMonths(6);
    }

    
    private void Button_Cadastro(object sender, EventArgs e)
    {
        if (App.ListaEventos.Any(e => e.NomeEvento.Equals(nome_evento.Text, StringComparison.OrdinalIgnoreCase)))
        {
            DisplayAlert("Aviso", "Já existe um evento com esse nome!", "OK");
            return;
        }
        try
        {
            
            Evento novoEvento = new Evento
            {
                NomeEvento = nome_evento.Text,
                DataInicio = dtpck_comeco.Date,
                DataFim = dtpck_fim.Date,
                QuantParticipante = int.Parse(num_participe.Text),
                NomeLocal = local.Text,
                ValorParticipante = double.Parse(custo_participante.Text)
            };

            
            App.ListaEventos.Add(novoEvento);

            DisplayAlert("Sucesso", $"Evento {novoEvento.NomeEvento} cadastrado!", "OK");
        }
        catch
        {
            DisplayAlert("Erro", "Verifique os campos preenchidos!", "OK");
        }
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }

    private void OnNumParticipeTextChanged(object sender, TextChangedEventArgs e)
    {
        if (!string.IsNullOrEmpty(e.NewTextValue))
            ((Entry)sender).Text = new string(e.NewTextValue.Where(char.IsDigit).ToArray());
    }

    private void OnDecimalTextChanged(object sender, TextChangedEventArgs e)
    {
        var entry = (Entry)sender;

        if (string.IsNullOrEmpty(e.NewTextValue))
            return;

        string permitido = "0123456789,.";
        string filtrado = new string(e.NewTextValue.Where(c => permitido.Contains(c)).ToArray());

        if (filtrado.Count(c => c == ',' || c == '.') > 1)
        {
            int idx = filtrado.LastIndexOfAny(new char[] { ',', '.' });
            filtrado = filtrado.Remove(idx, 1);
        }

        entry.Text = filtrado;
    }

    private void dtpck_fim_DateSelected(object sender, DateChangedEventArgs e)
    {

    }
}
