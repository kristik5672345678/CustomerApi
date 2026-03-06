using Dongauzer.Data;
using Dongauzer.Models;
using Dongauzer.Models.AppUserDto;
using Dongauzer.Models.Auth;
using Dongauzer.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Dongauzer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AuthController : Microsoft.AspNetCore.Mvc.ControllerBase
    {
        AppDbContext db;
        JwtTokenService jwtTokenService;

        public AuthController(AppDbContext context, JwtTokenService tokenService)
        {
            db = context;
            jwtTokenService = tokenService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register(Models.Auth.RegisterRequest registerRequest)
        {
            try
            {
                if (db.Users.Any(u => u.Email == registerRequest.Email))
                    ModelState.AddModelError("email", "Пользователь с такой электронной почтой уже существует");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var newUser = new AppUser
                {
                    Id = (await db.Users.MaxAsync(u => (int?)u.Id) ?? 0) + 1,
                    Name = registerRequest.Name,
                    Email = registerRequest.Email,
                    Address = registerRequest.Address,
                    IsActive = registerRequest.IsActive,
                    CreatedAt = DateTime.UtcNow,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerRequest.Password)
                };

                db.Users.Add(newUser);
                await db.SaveChangesAsync();

                string jwt = jwtTokenService.GenerateToken(newUser);

                Response.Cookies.Append("jwt", jwt, new CookieOptions
                {
                    HttpOnly = true
                });

                return Ok(new AuthResponse
                {
                    Token = jwt,
                    User = new AppUserDto
                    {
                        Id = newUser.Id,
                        Name = newUser.Name,
                        Email = newUser.Email,
                        Address = newUser.Address,
                        IsActive = newUser.IsActive,
                        CreatedAt = newUser.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login(Models.Auth.LoginRequest loginRequest)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                AppUser? user = await db.Users.FirstOrDefaultAsync(u => u.Email == loginRequest.Email);
                if (user == null || !BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.PasswordHash))
                    return Unauthorized(new { message = "Неверный логин или пароль" });

                string jwt = jwtTokenService.GenerateToken(user);

                Response.Cookies.Append("jwt", jwt, new CookieOptions
                {
                    HttpOnly = true
                });

                return Ok(new AuthResponse
                {
                    Token = jwt,
                    User = new AppUserDto
                    {
                        Id = user.Id,
                        Name = user.Name,
                        Email = user.Email,
                        Address = user.Address,
                        IsActive = user.IsActive,
                        CreatedAt = user.CreatedAt
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}