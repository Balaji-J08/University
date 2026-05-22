using Microsoft.AspNetCore.Mvc;
using UniversityAPI.Application.DTOs;
using UniversityAPI.Application.Interfaces;
using UniversityAPI.Application.Common.Exceptions;

namespace UniversityAPI.Presentation.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Login - Generate JWT Token
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto loginRequest)
    {
        try
        {
            _logger.LogInformation("Login attempt for user: {Email}", loginRequest.Email);
            var response = await _authService.LoginAsync(loginRequest);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Failed login attempt for user: {Email}", loginRequest.Email);
            return Unauthorized(new { message = "Invalid email or password" });
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation error during login");
            return BadRequest(new { errors = ex.Errors });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login for user: {Email}", loginRequest.Email);
            throw;
        }
    }

    /// <summary>
    /// Register new user
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LoginResponseDto>> Register([FromBody] RegisterRequestDto registerRequest)
    {
        try
        {
            _logger.LogInformation("Registration attempt for email: {Email}", registerRequest.Email);
            var response = await _authService.RegisterAsync(registerRequest);
            return CreatedAtAction(nameof(Login), null, response);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation error during registration");
            return BadRequest(new { errors = ex.Errors });
        }
        catch (Exception ex) when (ex.Message.Contains("already exists"))
        {
            _logger.LogWarning(ex, "Registration conflict for email: {Email}", registerRequest.Email);
            return Conflict(new { message = "Email already exists" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration for email: {Email}", registerRequest.Email);
            throw;
        }
    }

    /// <summary>
    /// Refresh JWT Token
    /// </summary>
    [HttpPost("refresh-token")]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> RefreshToken([FromBody] RefreshTokenRequestDto refreshTokenRequest)
    {
        try
        {
            _logger.LogInformation("Refresh token attempt");
            var response = await _authService.RefreshTokenAsync(refreshTokenRequest);
            return Ok(response);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Invalid refresh token");
            return Unauthorized(new { message = "Invalid refresh token" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during token refresh");
            throw;
        }
    }
}