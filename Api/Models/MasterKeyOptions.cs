namespace Api.Models
{
    public class MasterKeyOptions
    {
        public string[] Keys { get; set; } = Array.Empty<string>();
        public string HeaderName { get; set; } = "X-Master-Key";
        public string AuthorizationScheme { get; set; } = "Master";
    }
}
