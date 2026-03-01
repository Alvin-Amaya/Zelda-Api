using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using Zelda_Api.Enities;

namespace Zelda_Api.Services
{
    internal class GameService
    {
        private readonly HttpClient _httpClient;

        public GameService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://zelda.fanapis.com/api/");
        }

        public async Task<List<Game>> GetGames()
        {
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync("games");
                if (!httpResponse.IsSuccessStatusCode) return new List<Game>();
                var apiResponse = await httpResponse.Content.ReadFromJsonAsync<ApiResponse>();
                return apiResponse?.Data.ToList() ?? new List<Game>();
            } 
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching games: {ex.Message}");
                return new List<Game>();
            }
        }
    }
}
