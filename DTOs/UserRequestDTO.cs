using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;


namespace DTOs
{
    public record UserRequestDTO([Required] string FirstName, [Required] string LastName, [EmailAddress] string Email, [Required] string Password);

}
