using System.Globalization;

namespace backend.Dtos.Users;

public record UpdateUserDto(int Id, string Name, string Email, bool Permission, string Registration);
