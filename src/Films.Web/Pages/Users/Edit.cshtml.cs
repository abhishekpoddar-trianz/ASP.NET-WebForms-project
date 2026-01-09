using Films.Domain.DTOs;
using Films.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Films.Web.Pages.Users;

public class EditModel : PageModel
{
    private readonly IUserService _userService;
    private readonly ILogger<EditModel> _logger;

    public EditModel(IUserService userService, ILogger<EditModel> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    [BindProperty]
    public int Id { get; set; }

    [BindProperty]
    [Required(ErrorMessage = "Username is required")]
    [StringLength(100)]
    public string Username { get; set; } = string.Empty;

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

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var user = await _userService.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            Id = user.Id;
            Username = user.Username;
            Email = user.Email;
            FirstName = user.FirstName;
            LastName = user.LastName;
            TypeUserId = user.TypeUserId;

            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading user for edit: {Id}", id);
            return NotFound();
        }
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        try
        {
            var updateDto = new UserUpdateDto
            {
                Username = Username,
                Email = Email,
                FirstName = FirstName,
                LastName = LastName,
                TypeUserId = TypeUserId,
                ModifiedBy = "system"
            };

            await _userService.UpdateAsync(Id, updateDto);
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user: {Id}", Id);
            ModelState.AddModelError(string.Empty, "An error occurred while updating the user.");
            return Page();
        }
    }
}
