using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Shelves.Domain;
using Shelves.Services.DTO;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Shelves.Services.Auth.AuthServices;

public class AuthService : IAuthService
{
    private readonly  UserManager<ApplicationUser> _userManager;
    private readonly JWT _jwt;
    public AuthService(UserManager<ApplicationUser> userManager,IOptions<JWT> jwt)
    {
        _userManager = userManager;
    }
    public async Task<AuthModel> RegisterAsync(RegisterModel model)
    {
        if (await _userManager.FindByEmailAsync(model.Email) is not null)
            return new AuthModel { Message = "Email is already registered!", IsAuthenticated = false };

        if (await _userManager.FindByNameAsync(model.UserName) is not null)
            return new AuthModel { Message = "Username is already registered!", IsAuthenticated = false };

        var user = new ApplicationUser
        {
            UserName = model.UserName,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName
        };


        var Result = await _userManager.CreateAsync(user, model.Password);
        if (!Result.Succeeded)
        {
            var errors = string.Join(", ", Result.Errors.Select(x => x.Description)); /// LinQ
            return new AuthModel { Message = $"User creation failed! Errors: {errors}", IsAuthenticated = false };
        }
        await _userManager.AddToRoleAsync(user, "Librarian");

        var jwtSecurityToken = await CreateJwtToken(user);
        return new AuthModel
        {
            Email = user.Email,
            ExpiresOn = jwtSecurityToken.ValidTo,
            IsAuthenticated = true,
            Roles = new List<string> { "Librarian" },
            Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken),
            UserName = user.UserName
        };
    }

    public async Task<JwtSecurityToken> CreateJwtToken(ApplicationUser user)
    {
        var userClaims = await _userManager.GetClaimsAsync(user);
        var roles = await _userManager.GetRolesAsync(user);
        var roleClaims = new List<Claim>();

        foreach (var role in roles)
            roleClaims.Add(new Claim("roles", role));

        var claims = new[]
        {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.Email),
                new Claim("uid", user.Id)
            }
        .Union(userClaims)
        .Union(roleClaims);

        var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        var jwtSecurityToken = new JwtSecurityToken(
            issuer: _jwt.Issuer,
            audience: _jwt.Audience,
            claims: claims,
            expires: DateTime.Now.AddDays(_jwt.DurationInDays),
            signingCredentials: signingCredentials);

        return jwtSecurityToken;
    }

    /////
    ////     public async Task<AuthModel> GetTokenAsync(TokenRequestModel model)
    ////{
    ////    var authModel = new AuthModel();

    ////    var user = await _userManager.FindByEmailAsync(model.Email);

    ////    if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
    ////    {
    ////        authModel.Message = "Email or Password is incorrect!";
    ////        return authModel;
    ////    }

    ////    var jwtSecurityToken = await CreateJwtToken(user);
    ////    var rolesList = await _userManager.GetRolesAsync(user);

    ////    authModel.IsAuthenticated = true;
    ////    authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
    ////    authModel.Email = user.Email;
    ////    authModel.UserName = user.UserName;
    ////    authModel.ExpiresOn = jwtSecurityToken.ValidTo;
    ////    authModel.Roles = rolesList.ToList();

    ////    return authModel;
    ////}

    /// <summary>


}

