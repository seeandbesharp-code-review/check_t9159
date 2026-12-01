using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderItemResponseDTO(int ProductName, int Quantity);  
    public record OrderItemRequestDTO(int ProductId, int Quantity);
    public record OrderItemDTO(int ProductId, int Quantity);
}
