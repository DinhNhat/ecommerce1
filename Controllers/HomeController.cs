using Microsoft.AspNetCore.Mvc;
using SportsStoreSln1.Models;
using SportsStoreSln1.Models.ViewModels;

namespace SportsStoreSln1.Controllers;

public class HomeController : Controller
{
    private IStoreRepository repository;
    
    public int PageSize = 10;
    
    public HomeController(IStoreRepository repo) {
        repository = repo;
    }
    
    public ViewResult Index(int productPage = 1)
        => View(new ProductsListViewModel {
            Products = repository.Products
                .OrderBy(p => p.ProductID)
                .Skip((productPage - 1) * PageSize)
                .Take(PageSize),
            PagingInfo = new PagingInfo {
                CurrentPage = productPage,
                ItemsPerPage = PageSize,
                TotalItems = repository.Products.Count()
            }
        });
}