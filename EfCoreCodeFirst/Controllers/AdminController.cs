using EfCoreCodeFirst.Models.Entities.Concretes;
using EfCoreCodeFirst.Repositories;
using EfCoreCodeFirst.ViewModel.Categories;
using EfCoreCodeFirst.ViewModel.Products;
using Microsoft.AspNetCore.Mvc;

namespace EfCoreCodeFirst.Controllers;

public class AdminController : Controller
{
    private readonly CategoryRepository _categoryRepo;
    private readonly ProductRepository _productRepo;

    public AdminController(CategoryRepository categoryRepo, ProductRepository productRepo)
    {
        _categoryRepo = categoryRepo;
        _productRepo = productRepo;
    }

    public IActionResult Index()
    {
        return View(_productRepo.GetAll());
    }

    public IActionResult CategoryList()
    {
        return View(_categoryRepo.GetAll());
    }

    public IActionResult CreateCategory()
    {
        return View("AddCategory");
    }

    [HttpPost]
    public IActionResult CreateCategory(AddCategoryVM vm)
    {
        if (!ModelState.IsValid)
            return View("AddCategory", vm);

        _categoryRepo.Add(new Category { Name = vm.Name });
        return RedirectToAction(nameof(CategoryList));
    }

    public IActionResult UpdateCategory(int id)
    {
        var entity = _categoryRepo.GetById(id);
        if (entity == null) return NotFound();

        return View("EditCategory", new AddCategoryVM
        {
            Name = entity.Name
        });
    }

    [HttpPost]
    public IActionResult UpdateCategory(int id, AddCategoryVM vm)
    {
        if (!ModelState.IsValid)
            return View("EditCategory", vm);

        var entity = _categoryRepo.GetById(id);
        if (entity == null) return NotFound();

        entity.Name = vm.Name;
        _categoryRepo.Update(entity);
        return RedirectToAction(nameof(CategoryList));
    }

    public IActionResult RemoveCategory(int id)
    {
        var entity = _categoryRepo.GetById(id);
        if (entity == null) return NotFound();

        return View("DeleteCategory", entity);
    }

    [HttpPost]
    public IActionResult RemoveCategoryConfirmed(int id)
    {
        _categoryRepo.Delete(id);
        return RedirectToAction(nameof(CategoryList));
    }

    public IActionResult ProductList()
    {
        return View(_productRepo.GetAll());
    }

    public IActionResult CreateProduct()
    {
        ViewBag.Categories = _categoryRepo.GetAll();
        return View("AddProduct");
    }

    [HttpPost]
    public IActionResult CreateProduct(AddProductVM vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _categoryRepo.GetAll();
            return View("AddProduct", vm);
        }

        _productRepo.Add(new Product
        {
            Name = vm.Name,
            Price = vm.Price,
            Description = vm.Description,
            CategoryId = vm.CategoriId!.Value
        });

        return RedirectToAction(nameof(Index));
    }

    public IActionResult UpdateProduct(int id)
    {
        var entity = _productRepo.GetById(id);
        if (entity == null) return NotFound();

        ViewBag.Categories = _categoryRepo.GetAll();

        return View("EditProduct", new AddProductVM
        {
            Name = entity.Name,
            Price = entity.Price,
            Description = entity.Description,
            CategoriId = entity.CategoryId
        });
    }

    [HttpPost]
    public IActionResult UpdateProduct(int id, AddProductVM vm)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Categories = _categoryRepo.GetAll();
            return View("EditProduct", vm);
        }

        var entity = _productRepo.GetById(id);
        if (entity == null) return NotFound();

        entity.Name = vm.Name;
        entity.Price = vm.Price;
        entity.Description = vm.Description;
        entity.CategoryId = vm.CategoriId!.Value;

        _productRepo.Update(entity);
        return RedirectToAction(nameof(Index));
    }

    public IActionResult RemoveProduct(int id)
    {
        var entity = _productRepo.GetById(id);
        if (entity == null) return NotFound();

        return View("DeleteProduct", entity);
    }

    [HttpPost]
    public IActionResult RemoveProductConfirmed(int id)
    {
        _productRepo.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}