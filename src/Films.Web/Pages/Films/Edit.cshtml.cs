using Films.Domain.DTOs;
using Films.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Films.Web.Pages.Films;

public class EditModel : PageModel
{
    private readonly IFilmService _filmService;
    private readonly ILogger<EditModel> _logger;

    public EditModel(IFilmService filmService, ILogger<EditModel> logger)
    {
        _filmService = filmService;
        _logger = logger;
    }

    [BindProperty]
    public int Id { get; set; }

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

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var film = await _filmService.GetByIdAsync(id);
            if (film == null)
            {
                return NotFound();
            }

            Id = film.Id;
            Name = film.Name;
            Description = film.Description;
            Year = film.Year;
            Genre = film.Genre;

            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading film for edit: {Id}", id);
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
            var updateDto = new FilmUpdateDto
            {
                Name = Name,
                Description = Description,
                Year = Year,
                Genre = Genre,
                ModifiedBy = "system"
            };

            await _filmService.UpdateAsync(Id, updateDto);
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating film: {Id}", Id);
            ModelState.AddModelError(string.Empty, "An error occurred while updating the film.");
            return Page();
        }
    }
}
