using Films.Domain.Entities;
using Films.Infrastructure.Data;
using Films.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Films.IntegrationTests.Repositories;

public class FilmRepositoryTests
{
    private readonly FilmsDbContext _context;
    private readonly FilmRepository _repository;
    private readonly Mock<ILogger<FilmRepository>> _mockLogger;

    public FilmRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<FilmsDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new FilmsDbContext(options);
        _mockLogger = new Mock<ILogger<FilmRepository>>();
        _repository = new FilmRepository(_context, _mockLogger.Object);
    }

    [Fact]
    public async Task AddAsync_AddsFilmToDatabase()
    {
        // Arrange
        var film = new Film
        {
            Name = "Test Film",
            Description = "Test Description",
            CreatedDate = DateTime.UtcNow,
            IsActive = true,
            CreatedBy = "TestUser"
        };

        // Act
        var result = await _repository.AddAsync(film);

        // Assert
        result.Id.Should().BeGreaterThan(0);
        var filmInDb = await _context.Films.FindAsync(result.Id);
        filmInDb.Should().NotBeNull();
        filmInDb!.Name.Should().Be("Test Film");
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyActiveFilms()
    {
        // Arrange
        await _context.Films.AddRangeAsync(
            new Film { Name = "Active Film", IsActive = true, CreatedDate = DateTime.UtcNow, CreatedBy = "User" },
            new Film { Name = "Inactive Film", IsActive = false, CreatedDate = DateTime.UtcNow, CreatedBy = "User" }
        );
        await _context.SaveChangesAsync();

        // Act
        var result = await _repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(1);
        result.First().Name.Should().Be("Active Film");
    }
}
