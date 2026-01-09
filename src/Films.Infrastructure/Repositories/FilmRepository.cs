using Films.Domain.Entities;
using Films.Domain.Interfaces.Repositories;
using Films.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Films.Infrastructure.Repositories;

public class FilmRepository : IFilmRepository
{
    private readonly FilmsDbContext _context;
    private readonly ILogger<FilmRepository> _logger;

    public FilmRepository(FilmsDbContext context, ILogger<FilmRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Film>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Films
                .AsNoTracking()
                .Where(f => f.IsActive)
                .OrderBy(f => f.Name)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all films");
            throw;
        }
    }

    public async Task<Film?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Films
                .AsNoTracking()
                .Include(f => f.RefAFs)
                    .ThenInclude(r => r.Actor)
                .Include(f => f.RefDAFs)
                    .ThenInclude(r => r.Director)
                .FirstOrDefaultAsync(f => f.Id == id && f.IsActive, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting film by id: {Id}", id);
            throw;
        }
    }

    public async Task<Film> AddAsync(Film film, CancellationToken cancellationToken = default)
    {
        try
        {
            film.CreatedDate = DateTime.UtcNow;
            film.IsActive = true;

            _context.Films.Add(film);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Film added: {Name}", film.Name);
            return film;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding film: {Name}", film.Name);
            throw;
        }
    }

    public async Task UpdateAsync(Film film, CancellationToken cancellationToken = default)
    {
        try
        {
            film.ModifiedDate = DateTime.UtcNow;

            _context.Films.Update(film);
            await _context.SaveChangesAsync(cancellationToken);

            _logger.LogInformation("Film updated: {Id}", film.Id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating film: {Id}", film.Id);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var film = await _context.Films.FindAsync(new object[] { id }, cancellationToken);
            if (film != null)
            {
                film.IsActive = false;
                film.ModifiedDate = DateTime.UtcNow;
                await _context.SaveChangesAsync(cancellationToken);

                _logger.LogInformation("Film soft deleted: {Id}", id);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting film: {Id}", id);
            throw;
        }
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Films.AnyAsync(f => f.Id == id && f.IsActive, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if film exists: {Id}", id);
            throw;
        }
    }

    public async Task<IEnumerable<Film>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            return await _context.Films
                .AsNoTracking()
                .Where(f => f.IsActive &&
                    (f.Name.Contains(searchTerm) ||
                     (f.Description != null && f.Description.Contains(searchTerm))))
                .OrderBy(f => f.Name)
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching films: {SearchTerm}", searchTerm);
            throw;
        }
    }
}
