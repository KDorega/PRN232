using BusinessObjects;
using BusinessObjects.Models;

namespace Services
{
    public interface IProductService
    {
        List<Product> GetProducts();

        Product GetProductById(int id);

        void SaveProduct(Product p);

        void UpdateProduct(Product p);

        void DeleteProduct(Product p);
    }
}