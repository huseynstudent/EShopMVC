using EShopp.Domain.Entities;

namespace EShopp.Aplication.Abstacts;

public interface IProductService
{
    void AddProduct(Product product);
    void RemoveProduct(int id);
    void UpdateProduct(Product product);
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product> GetProductByIdAsync(int id);

}
