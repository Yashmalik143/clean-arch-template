using TestApp.Application.Auth.DTOs;

namespace TestApp.Application.Auth;

public interface IAuthService
{
    Task<AuthResultDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default);
}
