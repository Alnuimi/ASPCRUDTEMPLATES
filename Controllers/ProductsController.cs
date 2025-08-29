using System;
using ASPCRUDTEMPLATES.Store;
using Microsoft.AspNetCore.Mvc;

namespace ASPCRUDTEMPLATES.Controllers;

public class ProductsController(ProductStore productStore) : Controller
{

    [HttpGet]
    public IActionResult Index()
    {
        var products = productStore.GetAll();
        return View(products);
    }

    [HttpGet]
    public IActionResult Details(Guid id)
    {
        var product = productStore.GetById(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    [HttpGet]
    public IActionResult Edit(Guid id)
    {
        var product = productStore.GetById(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }
    [HttpPost]
    public IActionResult Edit(Guid id, string name, decimal price)
    {
        var product = productStore.GetById(id);
        if (product == null)
        {
            return NotFound();
        }
        product.Name = name;
        product.Price = price;
        productStore.Update(product);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public IActionResult Create(Models.Products product)
    {
        product.Id = Guid.NewGuid();

        productStore.Add(product);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Delete(Guid id)
    {
        var product = productStore.GetById(id);
        if (product == null)
        {
            return NotFound();
        }
        return View(product);
    }

    [HttpPost , ActionName("Delete")]
    public IActionResult DeleteConfirmed(Guid id)
    {
        productStore.Delete(id);
        return RedirectToAction("Index");
    }
}
