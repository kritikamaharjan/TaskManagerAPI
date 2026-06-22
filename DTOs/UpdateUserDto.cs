namespace TaskManagerAPI.DTOs
{
    public class UpdateUserDto
    {
        public string? Username { get; set; }  // optional, can be null if not updating
        public string? Email { get; set; }     // optional
        public string? Password { get; set; }  // optional, hashed in PasswordHelper
    }
}