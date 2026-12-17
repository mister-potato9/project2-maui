using Projecte_2_MAUI.Modelo;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace Projecte_2_MAUI.Utils
{
    public static class ApiClient
    {
        
        private static HttpClient sharedClient = new()
        {
            BaseAddress = new Uri(Preferences.Default.Get("ApiUrl", "default")),
        };

        public static async Task<List<Producte>> GetProductes ()
        {
            List<Producte> productes;

            HttpResponseMessage response = await sharedClient.GetAsync("products");

            return productes = await response.Content.ReadFromJsonAsync<List<Producte>>() ?? [];
        }
    }

   

}
