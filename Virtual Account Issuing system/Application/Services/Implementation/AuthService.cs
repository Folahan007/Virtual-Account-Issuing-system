using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using Virtual_Account_Issuing_system.Application.Models.ReponseModels;
using Virtual_Account_Issuing_system.Application.Models.RequestModels;
using Virtual_Account_Issuing_system.Application.Services.Interface;
using Virtual_Account_Issuing_system.Domain.Entities;
using Virtual_Account_Issuing_system.Infrastructure.Database;

namespace Virtual_Account_Issuing_system.Application.Services.Implementation
{
    public class AuthService : IAuthService
    {
        private readonly AppDbContext context;
        private readonly IConfiguration configuration;

        public AuthService(AppDbContext context, IConfiguration configuration)
        {
            this.context = context;
            this.configuration = configuration;
        }

        public async Task<ApiResponse<string>> Register(RegisterRequestModel request)
        {
            try
            {
                var existingUser = await context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
                if (existingUser != null)
                    return ApiResponse<string>.Failure("User already exists");

                var user = new User();
                var hashPassword = new PasswordHasher<User>().HashPassword(user, request.Password);

                user.Username = request.Username;
                user.PasswordHash = hashPassword;
                user.RoleId = 3;
                user.IsEnabled = true;

                context.Users.Add(user);
                await context.SaveChangesAsync();
                return ApiResponse<string>.Success(request.Username, "User registered successfully");
            }
            catch(Exception ex)
            {
                return ApiResponse<string>.Failure($"{ex}");
            }
            
        }

        public async Task<ApiResponse<LoginResponseModel>> Login(LoginRequestModel request)
        {
            try
            {
                var user = await context.Users.Include(x => x.Role).FirstOrDefaultAsync(u => u.Username == request.Username);
                if (user == null)
                    return ApiResponse<LoginResponseModel>.Failure("User does not exist");

                var passwordVerificationResult = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password);
                if (passwordVerificationResult == PasswordVerificationResult.Failed)
                {
                    return ApiResponse<LoginResponseModel>.Failure("Invalid Username or Password", StatusCodes.Status400BadRequest);
                }
                return ApiResponse<LoginResponseModel>.Success(await CreateTokenResponse(user), "Login Successful");
            }
            catch (Exception ex)
            {
                return ApiResponse<LoginResponseModel>.Failure($"{ex}");
            }
        }

        private async Task<LoginResponseModel> CreateTokenResponse(User user)
        {
            var response = new LoginResponseModel
            {
                Token = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshTokenAsync(user)
            };

            return response;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.Role, user.Role.Name)
            };

            var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var tokenDescription = new JwtSecurityToken(

                claims: claims,
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                expires: DateTime.Now.AddMinutes(30),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(tokenDescription);
        }
        private async Task<string> GenerateAndSaveRefreshTokenAsync(User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await context.SaveChangesAsync();
            return refreshToken;

        }
        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
    }
}
