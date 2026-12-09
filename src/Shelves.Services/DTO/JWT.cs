using System;
using System.Collections.Generic;
using System.Text;

namespace Shelves.Services.DTO;

public class JWT
{
    public string Key { get; set; }
    public string Issuer { get; set; }
    public string Audience { get; set; }
    public Double DurationInDays { get; set; }
}
