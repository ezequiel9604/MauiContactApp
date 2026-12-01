using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using ContactApp.Services;

namespace ContactApp.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly AuthService _authService;


        [ObservableProperty]
        public string email = string.Empty;

        [ObservableProperty]
        public string password = string.Empty;

        public LoginViewModel(AuthService authService)
        {
            _authService = authService;
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            try
            {
                var response = await _authService.LoginAsync(Email, Password);
                if (response.IsSuccessStatusCode)
                {
                    // TODO:
                    // Handle successful login
                    // Navigate to the next page or perform other actions
                }
                else
                {
                    // Handle login failure
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    await Shell.Current.DisplayAlertAsync("Login Failed", errorMessage, "OK");
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions
                await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
            }
        }
    }
}
