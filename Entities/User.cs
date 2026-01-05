namespace backend.Entities;
public class User
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Registration { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required bool Permission { get; set; }
}
