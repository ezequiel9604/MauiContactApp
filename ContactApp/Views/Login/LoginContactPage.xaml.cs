using ContactApp.Models;
using ContactApp.ViewModels;

namespace ContactApp.Views.Login;

public partial class LoginContactPage : ContentPage
{
    private readonly LoginViewModel _viewModel;

    public LoginContactPage(LoginViewModel viewModel)
	{
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;

        errorLabel.IsVisible = false;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await checkUserLoggedIn();
    }

    private async Task checkUserLoggedIn()
    {
        //SecureStorage.Remove("auth_token");

        var token = await SecureStorage.GetAsync("auth_token");
        if (!string.IsNullOrEmpty(token))
        {
            await Shell.Current.GoToAsync($"//{nameof(ContactPage)}");
        }
    }

    private async void BtnLogin_Clicked(object sender, EventArgs e)
    {

        if(loadingOverlay.IsVisible)
        {
            return;
        }

        loadingOverlay.IsVisible = true;

        await _viewModel.LoginCommand.ExecuteAsync(null);

        loadingOverlay.IsVisible = false;
    }

}