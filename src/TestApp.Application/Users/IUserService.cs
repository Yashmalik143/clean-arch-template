using TestApp.Application.Users.DTOs;
using TestApp.Domain.Entities;

namespace TestApp.Application.Users;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);

    Task<UserDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken = default);
}
