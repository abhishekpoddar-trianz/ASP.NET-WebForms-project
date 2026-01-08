using Films.Domain.Entities;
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
    public ActorInputModel Actor { get; set; } = new();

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
            var actor = new Actor
            {
                Name = Actor.Name,
                Description = Actor.Description,
                CreatedBy = Actor.CreatedBy
            };

            await _actorService.CreateAsync(actor);
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating actor");
            ModelState.AddModelError(string.Empty, "An error occurred while creating the actor.");
            return Page();
        }
    }

    public class ActorInputModel
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(100)]
        public string CreatedBy { get; set; } = string.Empty;
    }
}
