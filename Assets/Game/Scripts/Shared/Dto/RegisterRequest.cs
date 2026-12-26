using System;

namespace CatchUp.Shared.Dto
{
    public class RegisterRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
    }

    public class LoginRequest
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
    
    public class LoginResponse
    {
        public string Token { get; set; }
        public Guid PlayerId { get; set; }
        public string Name { get; set; }
    }
    
    public class PlayerDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}