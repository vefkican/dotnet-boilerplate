namespace boilerplate.Core.DTOs;

public record RegisterDto(string Email, string Password);
public record LoginDto(string Email, string Password);
public record RefreshTokenDto(string RefreshToken);

public record AuthResponseDto(
    string AccessToken,
    string RefreshToken,
    DateTime AccessTokenExpires,
    DateTime RefreshTokenExpires
);