using Microsoft.AspNetCore.Mvc;

namespace CodeChanges.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GitFileController : ControllerBase
    {
        private static List<string> products = new List<string>
      {
          "Laptop",
          "Mobile",
          "Tablet",
          "Keyboard",
          "Headphone"
      };
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            if (id < 0 || id >= products.Count)
                return NotFound("Product does not exists");
            return Ok(products[id]);
        }
        [HttpPost]
        public IActionResult AddProduct([FromBody] string product)
        {

            products.Add(product);
            return Ok("Product added succssfully");
        }
        [HttpGet]
        public IActionResult GetAllProducts()
        {


            return Ok(products);
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            if (id < 0 || id > products.Count)
                return NotFound("Product does not exists");
            products.Remove(products[id]);
            return Ok("Product deleted successfully");
        }
    }
}
