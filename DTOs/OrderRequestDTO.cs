using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderRequestDTO(int UserId, DateTime Date, decimal TotalSum, ICollection<OrderItemDTO> OrderItems);
   
}
