using backend.Entities;

namespace backend.Dtos.Users;
public record UserDto(string Name, string Registration, string Email, string Password, bool Permission)
{
    public static implicit operator User(UserDto dto)
    {
        return new User()
        {
            Name = dto.Name,
            Registration = dto.Registration,
            Email = dto.Email,
            Permission = dto.Permission,
            Password = dto.Password
        };
    }
};
