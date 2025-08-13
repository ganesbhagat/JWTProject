using Microsoft.AspNetCore.Http;
using JWTWebApis.Models;
using Microsoft.AspNetCore.Mvc;
using JWTWebApis.Services;
using Microsoft.AspNetCore.Authorization;

namespace JWTWebApis.Controllers
{
    //[Route("api/[controller]")]
    [Authorize]
    [ApiController]
  
    public class ProductController : ControllerBase
    {
        IProductServices productServices;
        public ProductController(IProductServices productServices)
        {
            this.productServices = productServices;
        }
        [HttpGet]
        [Route("api/product")]
        public List<Tblproduct> GetAllProduct()
        {
            return productServices.GetAllProducts();
        }
        [HttpGet]
        [Route("api/product/{id}")]
       public Tblproduct GetProductById(int id)
        {
            return productServices.GetProductById(id);
        }
        [HttpPost]
        [Route("api/product")]
        public string AddProduct(Tblproduct product)
        {
            return productServices.AddProduct(product);
             /*"product addedd successfuly";*/
        }
        [HttpDelete]
        [Route("api/product/{id}")]
        public string DeleteProduct(int id)
        {
            return productServices.DeleteProduct(id);
            /*"product deleted successfully";*/
        }
        [HttpPut]
        [Route("api/product")]
        public string UpdateProduct(Tblproduct product)
        {
            return productServices.UpdateProduct(product);
             /*"product updated succssefully";*/
        }
    }
}
