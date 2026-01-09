using Films.Domain.DTOs;
using Films.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Films.Web.Pages.Users;

public class CreateModel : PageModel
{
    private readonly IUserService _userService;
    private readonly ILogger<CreateModel> _logger;

    public CreateModel(IUserService userService, ILogger<CreateModel> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [BindProperty]
    [Required(ErrorMessage = "Username is required")]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

    [BindProperty]
    [Required(ErrorMessage = "Password is required")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters long")]
    public string Password { get; set; } = string.Empty;

    [BindProperty]
    [EmailAddress]
    [StringLength(200)]
    public string? Email { get; set; }

    [BindProperty]
    [StringLength(100)]
    public string? FirstName { get; set; }

    [BindProperty]
    [StringLength(100)]
    public string? LastName { get; set; }

    [BindProperty]
    public int? TypeUserId { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var createDto = new UserCreateDto
            {
                Username = Username,
                Password = Password,
                Email = Email,
                FirstName = FirstName,
                LastName = LastName,
                TypeUserId = TypeUserId,
                CreatedBy = "system"
            };

            await _userService.CreateAsync(createDto);
            return RedirectToPage("./Index");
        }
        catch (InvalidOperationException ex) when (ex.Message.Contains("already exists"))
        {
            ModelState.AddModelError(nameof(Username), ex.Message);
            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            ModelState.AddModelError(string.Empty, "An error occurred while creating the user.");
            return Page();
        }
    }
}
