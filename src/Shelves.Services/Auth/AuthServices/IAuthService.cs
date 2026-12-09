using Shelves.Domain;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

namespace Shelves.Services.Auth.AuthServices;

public interface IAuthService
{
    
    Task<AuthModel> RegisterAsync(RegisterModel model);
    ////Task<AuthModel> GetTokenAsync(TokenRequestModel model);
    Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user);
}
