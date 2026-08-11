using FluentValidation;
using TestApp.Application.Auth.DTOs;
using TestApp.Application.Common.Interfaces;
using TestApp.Application.Common.Security;
using TestApp.Application.Users;

namespace TestApp.Application.Auth;

public class AuthService : IAuthService
{
    private readonly IUserService _userService;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly IValidator<LoginDto> _loginValidator;

    public AuthService(IUserService userService, IJwtTokenService jwtTokenService, IValidator<LoginDto> loginValidator)
    {
        _userService = userService;
        _jwtTokenService = jwtTokenService;
        _loginValidator = loginValidator;
    }

    public async Task<AuthResultDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        await _loginValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var user = await _userService.GetByUsernameAsync(dto.Username, cancellationToken)
            ?? throw new UnauthorizedAccessException("Invalid username or password.");

        if (!PasswordHasher.Verify(dto.Password, user.PasswordHash, user.PasswordSalt))
            throw new UnauthorizedAccessException("Invalid username or password.");

        var token = _jwtTokenService.GenerateToken(user.Id, user.Username, user.Role);

        return new AuthResultDto(token, user.Username, user.Role);
    }
}
