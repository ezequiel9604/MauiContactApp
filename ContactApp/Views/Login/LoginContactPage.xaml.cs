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

}