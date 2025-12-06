using System.ComponentModel.DataAnnotations;

namespace Home_furnishings.DTOs.Product
{
    public class CreateProductDto
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [Range(0.01, 999999.99)]
        public float Price { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required]
        [Url]
        public string ImageUrl { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        public bool IsActive { get; set; } = true;

        [Required]
        public int CategoryId { get; set; }
    }
}