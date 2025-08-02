using ecommerce.Dto;
using ecommerce.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace ecommerce.Controllers
{
    [Route("/[controller]")]
    [ApiController]
    public class Products : ControllerBase
    {
        private readonly EcommContext productManager;

        public Products(EcommContext ProductManager)
        {
            productManager = ProductManager;
        }
        [HttpGet]
        public IActionResult GetProduct()
        {
            var products =productManager.product.ToList();
            return Ok(products);

        }
        [HttpPost]
        public IActionResult AddProduct(AddProductDto dto)
        {
            if (ModelState.IsValid)
            {
                var product = new Product
                {
                    Title = dto.Title,
                    Price = dto.Price,
                    Description = dto.Description,
                    Category = dto.Category,
                    Image = dto.Image,
                    Rate = dto.Rate,
                    Count = dto.Count
                };
                productManager.product.Add(product);
                productManager.SaveChanges();
                return Created();

            }
            else
            {
                return BadRequest("Unexpected Input");
            }

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id,UpdateProductDto product)
        {
           Product founded=await productManager.product.FindAsync(id);
            if (founded != null)
            {
                if (product.Title != null) founded.Title = product.Title;
                if (product.Price != null) founded.Price = product.Price.Value;
                if (product.Description != null) founded.Description = product.Description;
                if (product.Category != null) founded.Category = product.Category;
                if (product.Image != null) founded.Image = product.Image;
                if (product.Rate != null) founded.Rate = product.Rate.Value;
                if (product.Count != null) founded.Count = product.Count.Value;



                productManager.product.Update(founded);
                productManager.SaveChanges();
                return Ok("upadated successfully");

            }
            else
            {
                return NotFound("Not founded Product");
            }


        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
               Product product=await productManager.product.FindAsync(id);
            if (product != null)
            {
                productManager.product.Remove(product);
                productManager.SaveChanges();
                return Ok("Deleted successfuly");

            }
            else
            {
                return NotFound("product not found");
            }
        }
    }
}
