using System.Security.Claims;
using System.Text.Encodings.Web;
using Api.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

public class MasterKeyAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    private readonly IConfiguration _config;
    private readonly MasterKeyOptions _options;

    public MasterKeyAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> optionsMonitor,
        ILoggerFactory logger,
        UrlEncoder encoder,
        ISystemClock clock,
        IConfiguration config,
        IOptions<MasterKeyOptions> masterKeyOptions)
        : base(optionsMonitor, logger, encoder, clock)
    {
        _config = config;
        _options = masterKeyOptions.Value;
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        string headerName = _options.HeaderName ?? "X-Master-Key";
        if (!Request.Headers.TryGetValue(headerName, out var headerValues))
        {
            if (Request.Headers.TryGetValue("Authorization", out var authValues))
            {
                var auth = authValues.ToString();
                var scheme = _options.AuthorizationScheme ?? "Master";
                if (auth.StartsWith(scheme + " ", StringComparison.OrdinalIgnoreCase))
                {
                    var token = auth.Substring(scheme.Length).Trim();
                    return ValidateToken(token);
                }
            }

            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var tokenFromHeader = headerValues.ToString().Trim();
        return ValidateToken(tokenFromHeader);
    }

    private Task<AuthenticateResult> ValidateToken(string token)
    {
        if (string.IsNullOrEmpty(token))
            return Task.FromResult(AuthenticateResult.Fail("No master key provided."));

        if (_options.Keys?.Contains(token) ?? false)
        {

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, "MasterKeyUser"),
                new Claim("auth_method", "masterkey")
            };
            var identity = new ClaimsIdentity(claims, Scheme.Name);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }

        return Task.FromResult(AuthenticateResult.Fail("Invalid master key."));
    }
}
