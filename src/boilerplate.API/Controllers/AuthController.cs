using boilerplate.Core.Common;
using boilerplate.Core.DTOs;
using boilerplate.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace boilerplate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[EnableRateLimiting("auth")] // ← tüm controller'a uygulanır
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        var result = await _authService.RegisterAsync(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, ApiResponse<AuthResponseDto>.Fail(result.Error!));

        return StatusCode(201, ApiResponse<AuthResponseDto>.Ok(result.Data!));
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, ApiResponse<AuthResponseDto>.Fail(result.Error!));

        return Ok(ApiResponse<AuthResponseDto>.Ok(result.Data!));
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto dto)
    {
        var result = await _authService.RefreshTokenAsync(dto.RefreshToken);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, ApiResponse<AuthResponseDto>.Fail(result.Error!));

        return Ok(ApiResponse<AuthResponseDto>.Ok(result.Data!));
    }

    [HttpPost("revoke")]
    public async Task<IActionResult> Revoke([FromBody] RefreshTokenDto dto)
    {
        var result = await _authService.RevokeTokenAsync(dto.RefreshToken);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, ApiResponse<bool>.Fail(result.Error!));

        return Ok(ApiResponse<bool>.Ok(true));
    }
}