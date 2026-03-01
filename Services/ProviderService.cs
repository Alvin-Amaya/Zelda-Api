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
        private List<T> elements;

        public ProviderService(string tag)
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://zelda.fanapis.com/api/");
            this.tag = tag;
        }

        public async Task<List<T>> GetElements()
        {
            if (elements != null && elements.Count > 0) return elements;
            try
            {
                HttpResponseMessage httpResponse = await _httpClient.GetAsync(this.tag + "?limit=100");
                if (!httpResponse.IsSuccessStatusCode) return new List<T>();
                var apiResponse = await httpResponse.Content.ReadFromJsonAsync<ApiResponse<T>>();
                elements = apiResponse?.Data.ToList() ?? new List<T>();
                return elements;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error fetching {this.tag}: {ex.Message}");
                elements = new List<T>();
                return elements;
            }
        }

        public T GetById(string id)
        {
            if (elements == null || elements.Count == 0)
            {
                GetElements().Wait();
            }
            return elements.FirstOrDefault(e => e.GetType().GetProperty("id")?.GetValue(e)?.ToString() == id);
        }
    }
}
