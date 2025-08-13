using JWTWebApis.Models;

namespace JWTWebApis.Services
{
    public class ProductServices : IProductServices
    {
        JwttokenDbContext db;
        public ProductServices(JwttokenDbContext db)
        {
            this.db = db;
        }
        public string AddProduct(Tblproduct product)
        {
            db.Tblproducts.Add(product);
            db.SaveChanges();
            return "product addedd successffuly";
        }

        public string DeleteProduct(int id)
        {
            Tblproduct p = db.Tblproducts.Find(id);
            db.Tblproducts.Remove(p);
            db.SaveChanges();
            return "product deleted successfully";
        }

        public List<Tblproduct> GetAllProducts()
        {
            return db.Tblproducts.ToList();
        }

        public Tblproduct GetProductById(int id)
        {

            Tblproduct p = db.Tblproducts.Find(id);
            return p;
        }

        public string UpdateProduct(Tblproduct product)
        {
            db.Entry<Tblproduct>(product).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            db.SaveChanges();
            return "product updated successfully";
        }
    }
}
