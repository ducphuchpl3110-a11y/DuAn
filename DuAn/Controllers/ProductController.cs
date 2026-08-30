using Microsoft.AspNetCore.Mvc;
using DuAn.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DuAn.Controllers
{
    public class ProductController : Controller
    {
        // 1. Dữ liệu giả lập Danh mục
        private List<Category> GetCategories()
        {
            return new List<Category>
            {
                new Category { Id = 1, Name = "Quần Áo" },
                new Category { Id = 2, Name = "Túi xách" },
                new Category { Id = 3, Name = "Đồng hồ" },
                new Category { Id = 4, Name = "Tivi" }
            };
        }

        // 2. Dữ liệu giả lập Sản phẩm
        private List<Product> GetProducts()
        {
            return new List<Product>
            {
                new Product { Id = 1, Name = "Bộ đồ bơi cho trẻ em nam", Image = "/images/Avatar/03.jpg", Price = 50000, SalePrice = 35000, CategoryId = 1, Description = "Lorem ipsum dolor sit amet...", Status = true, CreatedAt = new DateTime(2021, 7, 15, 12, 0, 0) },
                new Product { Id = 2, Name = "Bộ đồ bơi cho trẻ em nữ", Image = "/images/Avatar/03.jpg", Price = 50000, SalePrice = 35000, CategoryId = 1, Description = "Lorem ipsum dolor sit amet...", Status = true, CreatedAt = new DateTime(2021, 7, 15, 12, 0, 0) },
                new Product { Id = 3, Name = "Túi thời trang mẫu mới 2021", Image = "/images/Avatar/03.jpg", Price = 50000, SalePrice = 35000, CategoryId = 2, Description = "Túi xách cực đẹp...", Status = true, CreatedAt = new DateTime(2021, 7, 15, 12, 0, 0) }
            };
        }

        // Action hiển thị danh sách (Đổi Route thành /san-pham)
        [Route("san-pham", Name = "product_index")]
        public IActionResult Index(int? categoryId)
        {
            var categories = GetCategories();
            var products = GetProducts();

            // Nếu người dùng click vào 1 danh mục bên trái -> Lọc sản phẩm theo categoryId
            if (categoryId.HasValue)
            {
                products = products.Where(p => p.CategoryId == categoryId.Value).ToList();
            }

            // Gửi danh sách Category sang View bằng ViewBag để vẽ menu bên trái
            ViewBag.Categories = categories;

            // Gửi danh sách Product sang làm Model chính
            return View(products);
        }

        // Action xem chi tiết
        [Route("chi-tiet-san-pham/{id?}", Name = "product_details")]
        public IActionResult Details(int id)
        {
            var product = GetProducts().FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}