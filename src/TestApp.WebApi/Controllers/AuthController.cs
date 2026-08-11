using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TestApp.Application.Auth;
using TestApp.Application.Auth.DTOs;
using TestApp.Application.Users;
using TestApp.Application.Users.DTOs;

namespace TestApp.WebApi.Controllers;

// Only generated when UseJwt = true
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserService _userService;

    public AuthController(IAuthService authService, IUserService userService)
    {
        _authService = authService;
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register(RegisterUserDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var user = await _userService.RegisterAsync(dto, cancellationToken);
            return Ok(user);
        }
        catch (ValidationException ex)
        {
            return ValidationProblem(string.Join("; ", ex.Errors.Select(e => e.ErrorMessage)));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResultDto>> Login(LoginDto dto, CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _authService.LoginAsync(dto, cancellationToken));
        }
        catch (ValidationException ex)
        {
            return ValidationProblem(string.Join("; ", ex.Errors.Select(e => e.ErrorMessage)));
        }
        catch (UnauthorizedAccessException)
        {
            return Unauthorized("Invalid username or password.");
        }
    }
}
