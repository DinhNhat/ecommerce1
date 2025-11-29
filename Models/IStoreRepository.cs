namespace SportsStoreSln1.Models;

public interface IStoreRepository
{
    IQueryable<Product> Products { get; }
}