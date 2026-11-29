using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTOs
{
    public record LoginUserDTO([EmailAddress] string Email, [Required] string Password);

}
