using System.Net;
using System.Net.Http.Json;
using ContactApp.Models;

namespace ContactApp.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<HttpResponseMessage> LoginAsync(string email, string password)
        {
            var loginData = new { Email = email, Password = password };
            return await _httpClient.PostAsJsonAsync("auth/login", loginData);
        }

    }
}
