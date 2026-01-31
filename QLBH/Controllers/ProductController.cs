using Microsoft.AspNetCore.Mvc;
using QLBH.Repositories; 
using QLBH.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace QLBH.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductRepository _productRepo;
        private readonly ICategoryRepository _categoryRepo;

        public ProductController(IProductRepository productRepo, ICategoryRepository categoryRepo)
        {
            _productRepo = productRepo;
            _categoryRepo = categoryRepo;
        }

        // 1. Hiển thị danh sách sản phẩm
        [Route("Product/Index")]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Trang sản phẩm";
            var products = await _productRepo.GetAllAsync();
            return View(products);
        }

        // 2. Giao diện Thêm mới (GET)
        [Route("Product/Create")]
        public async Task<IActionResult> Create()
        {
            ViewData["Title"] = "Tạo sản phẩm mới";
            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        // 3. Xử lý Thêm mới (POST)
        [HttpPost]
        [Route("Product/Create")]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.ImageFile != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(product.ImageFile.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }
                    product.ImageUrl = "/images/" + fileName;
                }

                await _productRepo.AddAsync(product);
                return RedirectToAction("Index");
            }

            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View(product);
        }

        // 4. Giao diện Sửa (GET)
        [Route("Product/Edit/{id}")]
        public async Task<IActionResult> Edit(int id)
        {
            var product = await _productRepo.GetByIdAsync(id);
            if (product == null) return NotFound();

            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // 5. Xử lý Sửa (POST) 
        [HttpPost]
        [Route("Product/Edit/{id}")]
        public async Task<IActionResult> Edit(int id, Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.ImageFile != null)
                {
                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(product.ImageFile.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images", fileName);

                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }
                    product.ImageUrl = "/images/" + fileName;
                }

                await _productRepo.UpdateAsync(product);
                return RedirectToAction("Index");
            }

            var categories = await _categoryRepo.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", product.CategoryId);
            return View(product);
        }

        // 6. Xử lý Xóa
        [Route("Product/Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productRepo.DeleteAsync(id);
            return RedirectToAction("Index");
        }
    }
}
