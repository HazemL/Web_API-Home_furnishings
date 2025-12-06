namespace Home_furnishings.DTOs.Cart
{
    public class CartDto
    {
        public int CartId { get; set; }
        public List<CartItemDto> Items { get; set; }
        public float TotalPrice { get; set; }
        public int TotalItems { get; set; }
    }
}