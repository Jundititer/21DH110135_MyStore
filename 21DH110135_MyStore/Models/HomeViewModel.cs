using System.Collections.Generic;
using System.Web.Mvc;

namespace _21DH110135_MyStore.Models
{
    public class HomeViewModel
    {
        // Search
        public string SearchTerm { get; set; }

        // Featured Products (Top 10 most sold)
        public List<Product> FeaturedProducts { get; set; }

        // Product List (20 least sold, paginated)
        public List<Product> Products { get; set; }

        // Pagination
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public int TotalPages { get; set; }

        // Categories for search dropdown
        public SelectList Categories { get; set; }

        public HomeViewModel()
        {
            FeaturedProducts = new List<Product>();
            Products = new List<Product>();
            Page = 1;
            PageSize = 6;
        }
    }
}

