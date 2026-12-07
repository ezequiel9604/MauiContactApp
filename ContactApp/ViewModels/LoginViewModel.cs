using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ContactApp.Views;
using ContactApp.Services;
using System.Net.Http.Json;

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
        public async Task LoginAsync()
        {
            try
            {
                if(string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
                {
                    await Shell.Current.DisplayAlertAsync("Validation Error", "Email and Password cannot be empty.", "OK");
                    return;
                }


                var res = await _authService.LoginAsync(Email, Password);
                if (res.IsSuccessStatusCode)
                {
                    var token = await res.Content.ReadAsStringAsync();
                    Console.WriteLine($"Auth Token: {token}");
                    await SecureStorage.SetAsync("auth_token", token);

                    await Task.Delay(500);

                    await Shell.Current.GoToAsync(nameof(ContactPage));
                }
                else
                {
                    // Handle login failure
                    var errorMessage = await res.Content.ReadFromJsonAsync<ErrorMessageApi>();
                    await Shell.Current.DisplayAlertAsync("Login Failed", errorMessage?.ToString(), "OK");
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
