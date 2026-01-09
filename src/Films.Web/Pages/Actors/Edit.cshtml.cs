using Films.Domain.DTOs;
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
    public int Id { get; set; }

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

    public async Task<IActionResult> OnGetAsync(int id)
    {
        try
        {
            var actor = await _actorService.GetByIdAsync(id);
            if (actor == null)
            {
                return NotFound();
            }

            Id = actor.Id;
            Name = actor.Name;
            Surname = actor.Surname;
            SexId = actor.SexId;
            BirthDate = actor.BirthDate;

            return Page();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error loading actor for edit: {Id}", id);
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
            var updateDto = new ActorUpdateDto
            {
                Name = Name,
                Surname = Surname,
                SexId = SexId,
                BirthDate = BirthDate,
                ModifiedBy = "system"
            };

            await _actorService.UpdateAsync(Id, updateDto);
            return RedirectToPage("./Index");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating actor: {Id}", Id);
            ModelState.AddModelError(string.Empty, "An error occurred while updating the actor.");
            return Page();
        }
    }
}
