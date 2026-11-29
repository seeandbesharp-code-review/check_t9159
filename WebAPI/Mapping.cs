using AutoMapper;
using DTOs;
using Entities;
using Services;
namespace WebAPI
{
    public class Mapping:Profile
    {
        public Mapping()
        {
            CreateMap<Category, CategoryDTO>().ForCtorParam("Products", p => p.MapFrom(src => src.Products.Select(p => p.ProductName)));
            CreateMap<Product, ProductDTO>().ForCtorParam("CategoryName", c => c.MapFrom(src => src.Category.CategoryName));
            CreateMap<User, UserResponseDTO>();
            CreateMap<Order, OrderResponseDTO>().ForCtorParam("OrderItems", p => p.MapFrom(src => src.OrderItems.Select(o => o.Product.ProductName)));
            CreateMap<OrderItem, OrderItemDTO>();
            CreateMap<Order, OrderRequestDTO>();
            CreateMap<UserRequestDTO, User>();
            CreateMap<LoginUserDTO, LoginUser>();
        }
    }
}
