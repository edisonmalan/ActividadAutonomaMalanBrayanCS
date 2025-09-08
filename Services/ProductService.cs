using MALAN_BRAYAN_ACTIVIDAD_AUTONOMA_CS.Models;
using Newtonsoft.Json;
using System.Runtime.Intrinsics.X86;

namespace MALAN_BRAYAN_ACTIVIDAD_AUTONOMA_CS.Services
{
    public class ProductService
    {
        private readonly HttpClient _httpClient;
        private const string API = "https://fakestoreapi.com";

        public ProductService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Lista completa (si la sigues necesitando)
        public async Task<List<Product>> GetProductsAsync()
        {
            var json = await _httpClient.GetStringAsync($"{API}/products");
            return JsonConvert.DeserializeObject<List<Product>>(json) ?? new List<Product>();
        }

        // Detalle por id
        public async Task<Product?> GetProductAsync(int id)
        {
            var json = await _httpClient.GetStringAsync($"{API}/products/{id}");
            return JsonConvert.DeserializeObject<Product>(json);
        }

        // Categorías (electronics, jewelery, men's clothing, women's clothing)
        public async Task<List<string>> GetCategoriesAsync()
        {
            var json = await _httpClient.GetStringAsync($"{API}/products/categories");
            return JsonConvert.DeserializeObject<List<string>>(json) ?? new List<string>();
        }

        // Página con filtro opcional por categoría (FakeStore no pagina en servidor; paginamos en memoria)
        public async Task<ProductPage> GetProductsPageAsync(int page = 1, int pageSize = 8, string? category = null)
        {
            // 1) Traer fuente según categoría o no
            List<Product> source;
            if (!string.IsNullOrWhiteSpace(category))
            {
                var json = await _httpClient.GetStringAsync($"{API}/products/category/{Uri.EscapeDataString(category)}");
                source = JsonConvert.DeserializeObject<List<Product>>(json) ?? new List<Product>();
            }
            else
            {
                source = await GetProductsAsync();
            }

            var total = source.Count;
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 8;

            // 2) Paginación
            var items = source
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new ProductPage
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = total,
                Category = category
            };
        }

    }
}
