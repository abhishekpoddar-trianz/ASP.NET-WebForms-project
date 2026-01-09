using Films.Domain.DTOs;
using Films.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Films.Web.Pages.Films;

public class CreateModel : PageModel
{
    private readonly IFilmService _filmService;
    private readonly ILogger<CreateModel> _logger;

    public CreateModel(IFilmService filmService, ILogger<CreateModel> logger)
    {
        _filmService = filmService;
        _logger = logger;
    }

    [BindProperty]
    [Required(ErrorMessage = "Film name is required")]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    [StringLength(1000)]
    public string? Description { get; set; }

    [BindProperty]
    public int? Year { get; set; }

    [BindProperty]
    [StringLength(100)]
    public string? Genre { get; set; }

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
            var createDto = new FilmCreateDto
            {
                Name = Name,
                Description = Description,
                Year = Year,
                Genre = Genre,
                CreatedBy = "system"
            };

            await _filmService.CreateAsync(createDto);
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating film");
            ModelState.AddModelError(string.Empty, "An error occurred while creating the film.");
            return Page();
        }
    }
}
