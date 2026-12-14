namespace TestforMemory.Model
{
    public class LoginResponse
    {
        public string Token { get; set; }
        public string Role { get; set; }
        public DateTime Expiry { get; set; }
    }
}
