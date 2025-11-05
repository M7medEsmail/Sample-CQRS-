using CQRS.Commands;
using CQRS.Entity;
using CQRS.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CQRS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(IMediator sender) : ControllerBase
    {
        private readonly IMediator _sender = sender;

        [HttpGet("GetAllProducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _sender.Send(new GetAllProductQuery());
            return Ok(products);
        }


        [HttpGet("{id}", Name = "GetProductById")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var product = await _sender.Send(new GetProductByIdQuery(id));
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }


        [HttpPost("CreateProduct")]
        public async Task<IActionResult> CreateProduct([FromBody] Product product)
        {
            var productCreated = await _sender.Send(new AddProductCommand(product));
            return CreatedAtRoute("GetProductById", new { id = productCreated.Id }, productCreated);
        }
    }
}
