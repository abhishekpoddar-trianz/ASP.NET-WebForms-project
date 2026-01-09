namespace Films.Domain.DTOs;

public class UserDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int? TypeUserId { get; set; }
    public string? TypeUserName { get; set; }
}

public class UserCreateDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int? TypeUserId { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}

public class UserUpdateDto
{
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public int? TypeUserId { get; set; }
    public string ModifiedBy { get; set; } = string.Empty;
}
