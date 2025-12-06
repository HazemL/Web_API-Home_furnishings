using System.ComponentModel.DataAnnotations;

namespace Home_furnishings.DTOs.Order
{
    public class CreateOrderDto
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [StringLength(200)]
        public string ShippingAddress { get; set; }

        [Required]
        [StringLength(100)]
        public string ShippingCity { get; set; }

        [StringLength(20)]
        public string PostalCode { get; set; }

        [Required]
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; }

        [Required]
        public string PaymentMethod { get; set; }

        public string Notes { get; set; }
    }
}