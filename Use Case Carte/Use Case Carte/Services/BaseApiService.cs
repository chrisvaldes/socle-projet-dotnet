 
using System.Net.Http.Headers;
using Blazored.LocalStorage;
namespace Use_Case_Carte.Services
{
    public abstract class BaseApiService
    {
        protected readonly HttpClient _http;
        protected readonly ILocalStorageService _storage;

        protected BaseApiService(HttpClient http, ILocalStorageService storage)
        {
            _http = http;
            _storage = storage;
        }

        protected async Task AddAuthHeader()
        {
            try
            {
                var token = await _storage.GetItemAsync<string>("authToken");

                if (string.IsNullOrWhiteSpace(token))
                {
                    _http.DefaultRequestHeaders.Authorization = null;
                    return;
                }

                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
            catch (Exception ex)
            {
                // En cas d'erreur, on supprime l'en-tête d'autorisation
                _http.DefaultRequestHeaders.Authorization = null;

                // À remplacer par ton système de logs si tu en as un
                Console.WriteLine($"Erreur dans AddAuthHeader : {ex.Message}");
            }
        }
    }
}