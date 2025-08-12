using Domain.Dto;
using Domain.Entities;
using Domain.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "MasterKey")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        /// <summary>
        /// Obtiene todos los productos.
        /// </summary>
        /// <returns>Lista de productos.</returns>
        /// <response code="200">Devuelve la lista de productos.</response>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Product>>> GetAll()
        {
            var products = await _service.GetAll();
            return Ok(products);
        }

        /// <summary>
        /// Obtiene un producto por su ID.
        /// </summary>
        /// <param name="id">ID del producto.</param>
        /// <returns>Producto encontrado o NotFound.</returns>
        /// <response code="200">Devuelve el producto encontrado.</response>
        /// <response code="404">Si no se encuentra el producto.</response>
        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Product>> GetById(int id)
        {
            var product = await _service.GetById(id);
            if (product == null)
                return NotFound(new { message = "Producto no encontrado" });

            return Ok(product);
        }

        /// <summary>
        /// Crea un nuevo producto.
        /// </summary>
        /// <param name="product">Objeto producto.</param>
        /// <returns>Producto creado.</returns>
        /// <response code="201">Devuelve el producto creado.</response>
        /// <response code="400">Si el modelo no es válido.</response>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<Product>> Create(ProductDto product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.Create(product);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>
        /// Actualiza un producto existente.
        /// </summary>
        /// <param name="id">ID del producto.</param>
        /// <param name="product">Objeto producto con datos actualizados.</param>
        /// <returns>No Content si es exitoso.</returns>
        /// <response code="204">Producto actualizado correctamente.</response>
        /// <response code="400">Si los datos son inválidos.</response>
        /// <response code="404">Si el producto no existe.</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, ProductDto product)
        {
            if (id != product.Id)
                return BadRequest(new { message = "El ID no coincide" });

            var existing = await _service.GetById(id);
            if (existing == null)
                return NotFound(new { message = "Producto no encontrado" });

            await _service.Update(product);
            return NoContent();
        }

        /// <summary>
        /// Elimina un producto.
        /// </summary>
        /// <param name="id">ID del producto.</param>
        /// <returns>No Content si es exitoso.</returns>
        /// <response code="204">Producto eliminado correctamente.</response>
        /// <response code="404">Si el producto no existe.</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _service.GetById(id);
            if (existing == null)
                return NotFound(new { message = "Producto no encontrado" });

            await _service.Delete(existing);
            return NoContent();
        }
    }
}
