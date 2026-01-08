using Films.Domain.Entities;
using Films.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;

namespace Films.Web.Pages.Actors;

public class EditModel : PageModel
{
    private readonly IActorService _actorService;
    private readonly ILogger<EditModel> _logger;

    public EditModel(IActorService actorService, ILogger<EditModel> logger)
    {
        _actorService = actorService;
        _logger = logger;
    }

    [BindProperty]
    public ActorInputModel Actor { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var actor = await _actorService.GetByIdAsync(id);

            if (actor == null)
            {
                return NotFound();
            }

            Actor = new ActorInputModel
            {
                Id = actor.Id,
                Name = actor.Name,
                Description = actor.Description,
                CreatedBy = actor.CreatedBy,
                CreatedDate = actor.CreatedDate,
                IsActive = actor.IsActive
            };

            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading actor for edit: {ActorId}", id);
            return RedirectToPage("./Index");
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
            var actor = new Actor
            {
                Id = Actor.Id,
                Name = Actor.Name,
                Description = Actor.Description,
                CreatedBy = Actor.CreatedBy,
                CreatedDate = Actor.CreatedDate,
                IsActive = Actor.IsActive,
                ModifiedBy = Actor.ModifiedBy
            };

            await _actorService.UpdateAsync(Actor.Id, actor);
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating actor: {ActorId}", Actor.Id);
            ModelState.AddModelError(string.Empty, "An error occurred while updating the actor.");
            return Page();
        }
    }

    public class ActorInputModel
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [StringLength(100)]
        public string CreatedBy { get; set; } = string.Empty;

        [StringLength(100)]
        public string? ModifiedBy { get; set; }

        public DateTime CreatedDate { get; set; }
        public bool IsActive { get; set; }
    }
}
