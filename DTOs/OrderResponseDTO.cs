using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record OrderResponseDTO(int Id, int UserId, DateTime Date, decimal TotalSum, IEnumerable<string> OrderItems);

}
