using EShopp.Aplication.Abstacts;
using EShopp.DAL.UnitOfWork;
using EShopp.Domain.Entities;

namespace EShopp.Aplication.Concretes;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public void AddProduct(Product product)
    {
        _unitOfWork.Products.AddAsync(product);
        _unitOfWork.SaveChangesAsync();
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return await _unitOfWork.Products.GetAllAsync();
    }

    public async Task<Product> GetProductByIdAsync(int id)
    {
        return await _unitOfWork.Products.GetByIdAsync(id);
    }

    public void RemoveProduct(int id)
    {
        _unitOfWork.Products.Delete(id);
        _unitOfWork.SaveChangesAsync();

    }

    public void UpdateProduct(Product product)
    {
        _unitOfWork.Products.Update(product);
        _unitOfWork.SaveChangesAsync();

    }
}
