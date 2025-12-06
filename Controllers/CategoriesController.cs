using AutoMapper;
using Home_furnishings.DTOs.Category;
using Home_furnishings.DTOs.Common;
using Home_furnishings.Repository;
using Microsoft.AspNetCore.Mvc;

namespace Home_furnishings.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoriesController(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        // GET: api/Categories
        [HttpGet]
        public ActionResult<ApiResponse<List<CategoryDto>>> GetAllCategories()
        {
            var categories = _categoryRepository.GetActiveCategories();
            var categoryDtos = _mapper.Map<List<CategoryDto>>(categories);
            return Ok(ApiResponse<List<CategoryDto>>.SuccessResponse(categoryDtos));
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public ActionResult<ApiResponse<CategoryDto>> GetCategory(int id)
        {
            var category = _categoryRepository.GetById(id);
            if (category == null)
            {
                return NotFound(ApiResponse<CategoryDto>.ErrorResponse("Category not found"));
            }

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return Ok(ApiResponse<CategoryDto>.SuccessResponse(categoryDto));
        }
    }
}