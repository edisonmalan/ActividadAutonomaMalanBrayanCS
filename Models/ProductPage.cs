namespace MALAN_BRAYAN_ACTIVIDAD_AUTONOMA_CS.Models
{
    public class ProductPage
    {
        public List<Product> Items { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public string? Category { get; set; }

        public bool HasPrev => Page > 1;
        public bool HasNext => Page * PageSize < TotalCount;
    }
}
