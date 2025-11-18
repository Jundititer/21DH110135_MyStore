using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using _21DH110135_MyStore.Models;

namespace _21DH110135_MyStore.Controllers
{
    public class HomeController : Controller
    {
        private MyStoreEntities db = new MyStoreEntities();

        public ActionResult Index(string search, int? page)
        {
            HomeViewModel viewModel = new HomeViewModel
            {
                SearchTerm = search,
                Page = page ?? 1,
                PageSize = 6
            };

            // Get all products with Category included
            var allProducts = db.Product.Include(p => p.Category).AsQueryable();

            // Apply search filter if provided
            if (!string.IsNullOrEmpty(viewModel.SearchTerm))
            {
                string searchTerm = viewModel.SearchTerm.Trim();
                allProducts = allProducts.Where(p => 
                    p.ProductName.Contains(searchTerm) || 
                    (p.ProductDescription != null && p.ProductDescription.Contains(searchTerm)) ||
                    p.Category.CategoryName.Contains(searchTerm));
            }

            // Get product sales count (from OrderDetail)
            var productSales = db.OrderDetail
                .GroupBy(od => od.ProductID)
                .Select(g => new { ProductID = g.Key, TotalSold = g.Sum(od => od.Quantity) })
                .ToList();

            // Get all products as list first (to work in memory)
            var allProductsListForFeatured = allProducts.ToList();
            var allProductIdsForFeatured = allProductsListForFeatured.Select(p => p.ProductID).ToList();

            // Get featured products (Top 10 most sold) - apply search filter if provided
            var featuredProductIds = productSales
                .Where(ps => allProductIdsForFeatured.Contains(ps.ProductID))
                .OrderByDescending(ps => ps.TotalSold)
                .Take(10)
                .Select(ps => ps.ProductID)
                .ToList();

            if (featuredProductIds.Any())
            {
                // Create a dictionary for ordering by sales rank
                var featuredOrderDict = featuredProductIds
                    .Select((id, index) => new { ProductID = id, Order = index })
                    .ToDictionary(x => x.ProductID, x => x.Order);

                viewModel.FeaturedProducts = allProductsListForFeatured
                    .Where(p => featuredProductIds.Contains(p.ProductID))
                    .OrderBy(p => featuredOrderDict[p.ProductID])
                    .Take(10)
                    .ToList();
            }
            else
            {
                // If no sales data, show top 10 products by ID (newest) - apply search filter if provided
                viewModel.FeaturedProducts = allProductsListForFeatured
                    .OrderByDescending(p => p.ProductID)
                    .Take(10)
                    .ToList();
            }

            // Get least sold products (20 products with least sales or no sales)
            // First, get all products as list to work in memory
            var allProductsList = allProducts.ToList();
            var allProductIds = allProductsList.Select(p => p.ProductID).ToList();
            
            // Get product IDs with sales, ordered by least sold
            var leastSoldProductIds = productSales
                .Where(ps => allProductIds.Contains(ps.ProductID))
                .OrderBy(ps => ps.TotalSold)
                .Take(20)
                .Select(ps => ps.ProductID)
                .ToList();

            // Add products with no sales
            var productsWithNoSales = allProductIds
                .Where(id => !productSales.Any(ps => ps.ProductID == id))
                .Take(20 - leastSoldProductIds.Count)
                .ToList();

            leastSoldProductIds.AddRange(productsWithNoSales);

            // Filter and order products in memory
            List<Product> productList;
            if (leastSoldProductIds.Any())
            {
                // Create a dictionary for ordering
                var orderDict = leastSoldProductIds
                    .Select((id, index) => new { ProductID = id, Order = index })
                    .ToDictionary(x => x.ProductID, x => x.Order);

                productList = allProductsList
                    .Where(p => leastSoldProductIds.Contains(p.ProductID))
                    .OrderBy(p => orderDict[p.ProductID])
                    .ToList();
            }
            else
            {
                // If no sales data, show products ordered by ID
                productList = allProductsList.OrderBy(p => p.ProductID).ToList();
            }

            // Get total count for pagination
            viewModel.TotalCount = productList.Count;
            viewModel.TotalPages = (int)Math.Ceiling((double)viewModel.TotalCount / viewModel.PageSize);

            // Apply pagination in memory
            viewModel.Products = productList
                .Skip((viewModel.Page - 1) * viewModel.PageSize)
                .Take(viewModel.PageSize)
                .ToList();

            // Load categories for search dropdown
            viewModel.Categories = new SelectList(db.Category, "CategoryID", "CategoryName");

            return View(viewModel);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
