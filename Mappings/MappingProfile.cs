using AutoMapper;
using Home_furnishings.Models;
using Home_furnishings.DTOs.Auth;
using Home_furnishings.DTOs.Product;
using Home_furnishings.DTOs.Category;
using Home_furnishings.DTOs.Cart;
using Home_furnishings.DTOs.Order;

namespace Home_furnishings.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User mappings
            CreateMap<RegisterDto, ApplicationUser>();

            // Product mappings
            CreateMap<Product, ProductDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name));
            CreateMap<CreateProductDto, Product>();
            CreateMap<UpdateProductDto, Product>();

            // Category mappings
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.ProductCount, opt => opt.MapFrom(src => src.Products.Count(p => p.IsActive)))
                .ForMember(dest => dest.SampleImageUrl, opt => opt.MapFrom(src => src.Products.FirstOrDefault(p => p.IsActive).ImageUrl));

            // Cart mappings
            CreateMap<CartProduct, CartItemDto>()
                .ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product.ProductId))
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name))
                .ForMember(dest => dest.Price, opt => opt.MapFrom(src => src.Product.Price))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Product.ImageUrl))
                .ForMember(dest => dest.IsInStock, opt => opt.MapFrom(src => src.Product.IsActive && src.Product.Quantity > 0))
                .ForMember(dest => dest.AvailableStock, opt => opt.MapFrom(src => src.Product.Quantity));

            // Order mappings
            CreateMap<Order, OrderDto>();
            CreateMap<OrderItem, OrderItemDto>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));
        }
    }
}