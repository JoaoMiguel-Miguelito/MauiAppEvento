namespace MauiAppHotel.Views;

public partial class Sobre : ContentPage
{
	public Sobre()
	{
		InitializeComponent();
	}
    private void Button_Clicked(object sender, EventArgs e)
    {
        Navigation.PopAsync();
    }
    private async void OpenGithubLink(object sender, TappedEventArgs e)
    {
        
        string githubUrl = "https://github.com/JoaoMiguel-Miguelito";

        
        await Launcher.Default.OpenAsync(githubUrl);
    }
}