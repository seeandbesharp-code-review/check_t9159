using System;
using System.Collections.Generic;
using System.Text;

namespace DTOs
{
    public record UserResponseDTO(int Id, string FirstName, string LastName, string Email);
   
}
