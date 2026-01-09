using AutoMapper;
using Films.Domain.DTOs;
using Films.Domain.Entities;
using Films.Domain.Interfaces.Repositories;
using Films.Domain.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Films.Application.Services;

public class ActorService : IActorService
{
    private readonly IActorRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<ActorService> _logger;

    public ActorService(IActorRepository repository, IMapper mapper, ILogger<ActorService> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<IEnumerable<ActorDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var actors = await _repository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<ActorDto>>(actors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting all actors in service");
            throw;
        }
    }

    public async Task<ActorDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            var actor = await _repository.GetByIdAsync(id, cancellationToken);
            return actor == null ? null : _mapper.Map<ActorDto>(actor);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting actor by id in service: {Id}", id);
            throw;
        }
    }

    public async Task<ActorDto> CreateAsync(ActorCreateDto createDto, CancellationToken cancellationToken = default)
    {
        try
        {
            var actor = _mapper.Map<Actor>(createDto);
            var created = await _repository.AddAsync(actor, cancellationToken);
            return _mapper.Map<ActorDto>(created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating actor in service");
            throw;
        }
    }

    public async Task UpdateAsync(int id, ActorUpdateDto updateDto, CancellationToken cancellationToken = default)
    {
        try
        {
            var existing = await _repository.GetByIdAsync(id, cancellationToken);
            if (existing == null)
            {
                throw new InvalidOperationException($"Actor with id {id} not found");
            }

            _mapper.Map(updateDto, existing);
            await _repository.UpdateAsync(existing, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating actor in service: {Id}", id);
            throw;
        }
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        try
        {
            await _repository.DeleteAsync(id, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting actor in service: {Id}", id);
            throw;
        }
    }

    public async Task<IEnumerable<ActorDto>> SearchAsync(string searchTerm, CancellationToken cancellationToken = default)
    {
        try
        {
            var actors = await _repository.SearchAsync(searchTerm, cancellationToken);
            return _mapper.Map<IEnumerable<ActorDto>>(actors);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching actors in service: {SearchTerm}", searchTerm);
            throw;
        }
    }
}
