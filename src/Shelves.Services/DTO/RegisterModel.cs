using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Shelves.Domain;

public class RegisterModel
{
    [Required, MaxLength(50)]
    public string FirstName { get; set; }
    [Required, MaxLength(50)]
    public string LastName { get; set; }
    [Required, MaxLength(50)]
    public string UserName { get; set; }
    [Required, EmailAddress]
    public string Email { get; set; }
    [Required, MinLength(6), MaxLength(100)]
    public string Password { get; set; }
}
