using Films.Domain.DTOs;
using Films.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Films.Web.Pages.Actors;

public class CreateModel : PageModel
{
    private readonly IActorService _actorService;
    private readonly ILogger<CreateModel> _logger;

    public CreateModel(IActorService actorService, ILogger<CreateModel> logger)
    {
        _actorService = actorService;
        _logger = logger;
    }

    [BindProperty]
    [Required(ErrorMessage = "Actor name is required")]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [BindProperty]
    [StringLength(100)]
    public string? Surname { get; set; }

    [BindProperty]
    public int? SexId { get; set; }

    [BindProperty]
    public DateTime? BirthDate { get; set; }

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
            var createDto = new ActorCreateDto
            {
                Name = Name,
                Surname = Surname,
                SexId = SexId,
                BirthDate = BirthDate,
                CreatedBy = "system"
            };

            await _actorService.CreateAsync(createDto);
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating actor");
            ModelState.AddModelError(string.Empty, "An error occurred while creating the actor.");
            return Page();
        }
    }
}
