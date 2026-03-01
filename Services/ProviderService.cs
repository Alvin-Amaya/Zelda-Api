using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using Zelda_Api.Enities;

namespace Zelda_Api.Services
{
    internal class ProviderService<T>
    {
        private readonly HttpClient _httpClient;
        private string tag;

        public ProviderService(string tag)
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://zelda.fanapis.com/api/");
            this.tag = tag;
        }

        public async Task<List<T>> GetElements()
        {
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(this.tag);
                if (!httpResponse.IsSuccessStatusCode) return new List<T>();
                var apiResponse = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<T>>();
                return apiResponse?.Data.ToList() ?? new List<T>();
            } 
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching {this.tag}: {ex.Message}");
                return new List<T>();
            }
        }
    }
}
