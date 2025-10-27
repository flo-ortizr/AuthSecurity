namespace _4EC_Seguridad.Models.Dtos
{
    public record RegisterDto
    {
        public string Email { get; init; } = string.Empty;
        public string Username  { get; init; } = string.Empty ;
        public string Password { get; init; } = string.Empty;
        public string Role {  get; set; } = "User";
    }
}
