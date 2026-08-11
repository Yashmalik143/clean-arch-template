using FluentValidation;
using TestApp.Application.Common.Interfaces;
using TestApp.Application.Common.Security;
using TestApp.Application.Users.DTOs;
using TestApp.Domain.Entities;

namespace TestApp.Application.Users;

public class UserService : IUserService
{
    private readonly IRepositoryFactory _repositoryFactory;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<RegisterUserDto> _registerValidator;

    public UserService(IRepositoryFactory repositoryFactory, IUnitOfWork unitOfWork, IValidator<RegisterUserDto> registerValidator)
    {
        _repositoryFactory = repositoryFactory;
        _unitOfWork = unitOfWork;
        _registerValidator = registerValidator;
    }

    public async Task<List<UserDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var users = await _repositoryFactory.Repository<User>().GetAllAsync(cancellationToken);
        return users.Select(ToDto).ToList();
    }

    public async Task<UserDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var user = await _repositoryFactory.Repository<User>().GetByIdAsync(id, cancellationToken);
        return user is null ? null : ToDto(user);
    }

    public async Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var matches = await _repositoryFactory.Repository<User>()
            .FindAsync(u => u.Username == username, cancellationToken);
        return matches.SingleOrDefault();
    }

    public async Task<UserDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken = default)
    {
        await _registerValidator.ValidateAndThrowAsync(dto, cancellationToken);

        var existing = await GetByUsernameAsync(dto.Username, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException("Username already taken.");

        return await _unitOfWork.ExecuteAsync(async () =>
        {
            var (hash, salt) = PasswordHasher.Hash(dto.Password);

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = hash,
                PasswordSalt = salt,
                Role = "User"
            };

            await _repositoryFactory.Repository<User>().AddAsync(user, cancellationToken);

            return ToDto(user);
        }, cancellationToken);
    }

    private static UserDto ToDto(User user) => new(user.Id, user.Username, user.Email, user.Role);
}
