
using JWTWebApis.Models;

namespace JWTWebApis.Services
{
    public interface IProductServices
    {
        string AddProduct(Tblproduct product);
        string UpdateProduct(Tblproduct product);
        string DeleteProduct(int id);
        List<Tblproduct> GetAllProducts();
        Tblproduct GetProductById(int id);
    }
}
