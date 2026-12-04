namespace MisGastos10.View;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await Task.Delay(2000);
        if (Window is not null)
            Window.Page = new AppShell();
    }
}