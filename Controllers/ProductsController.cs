using AutoMapper;
using Home_furnishings.DTOs.Common;
using Home_furnishings.DTOs.Product;
using Home_furnishings.Models;
using Home_furnishings.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Home_furnishings.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductsController(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        // GET: api/Products
        [HttpGet]
        public ActionResult<ApiResponse<List<ProductDto>>> GetAllProducts()
        {
            var products = _productRepository.GetActiveProducts();
            var productDtos = _mapper.Map<List<ProductDto>>(products);
            return Ok(ApiResponse<List<ProductDto>>.SuccessResponse(productDtos));
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public ActionResult<ApiResponse<ProductDto>> GetProduct(int id)
        {
            var product = _productRepository.GetByIdWithCategory(id);
            if (product == null)
            {
                return NotFound(ApiResponse<ProductDto>.ErrorResponse("Product not found"));
            }

            var productDto = _mapper.Map<ProductDto>(product);
            return Ok(ApiResponse<ProductDto>.SuccessResponse(productDto));
        }

        // GET: api/Products/Category/5
        [HttpGet("category/{categoryId}")]
        public ActionResult<ApiResponse<List<ProductDto>>> GetProductsByCategory(int categoryId)
        {
            var products = _productRepository.GetActiveByCategoryId(categoryId);
            var productDtos = _mapper.Map<List<ProductDto>>(products);
            return Ok(ApiResponse<List<ProductDto>>.SuccessResponse(productDtos));
        }

        // GET: api/Products/Featured
        [HttpGet("featured")]
        public ActionResult<ApiResponse<List<ProductDto>>> GetFeaturedProducts([FromQuery] int count = 6)
        {
            var products = _productRepository.GetFeaturedProducts(count);
            var productDtos = _mapper.Map<List<ProductDto>>(products);
            return Ok(ApiResponse<List<ProductDto>>.SuccessResponse(productDtos));
        }

        // POST: api/Products
        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public ActionResult<ApiResponse<ProductDto>> CreateProduct(CreateProductDto createProductDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(ApiResponse<ProductDto>.ErrorResponse("Validation failed", errors));
            }

            var product = _mapper.Map<Product>(createProductDto);
            _productRepository.Insert(product);

            var productDto = _mapper.Map<ProductDto>(product);
            return CreatedAtAction(nameof(GetProduct), new { id = product.ProductId },
                ApiResponse<ProductDto>.SuccessResponse(productDto, "Product created successfully"));
        }

        // PUT: api/Products/5
        [HttpPut("{id}")]
        //[Authorize(Roles = "Admin")]
        public ActionResult<ApiResponse<ProductDto>> UpdateProduct(int id, UpdateProductDto updateProductDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
                return BadRequest(ApiResponse<ProductDto>.ErrorResponse("Validation failed", errors));
            }

            var existingProduct = _productRepository.GetById(id);
            if (existingProduct == null)
            {
                return NotFound(ApiResponse<ProductDto>.ErrorResponse("Product not found"));
            }

            var product = _mapper.Map<Product>(updateProductDto);
            product.ProductId = id;
            _productRepository.Update(id, product);

            var productDto = _mapper.Map<ProductDto>(_productRepository.GetByIdWithCategory(id));
            return Ok(ApiResponse<ProductDto>.SuccessResponse(productDto, "Product updated successfully"));
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public ActionResult<ApiResponse<object>> DeleteProduct(int id)
        {
            var product = _productRepository.GetById(id);
            if (product == null)
            {
                return NotFound(ApiResponse<object>.ErrorResponse("Product not found"));
            }

            _productRepository.Delete(id);
            return Ok(ApiResponse<object>.SuccessResponse(null, "Product deleted successfully"));
        }
    }
}