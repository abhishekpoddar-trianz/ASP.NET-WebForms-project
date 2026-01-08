using Films.Application.Services;
using Films.Domain.Entities;
using Films.Domain.Interfaces.Repositories;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace Films.UnitTests.Services;

public class FilmServiceTests
{
    private readonly Mock<IFilmRepository> _mockRepository;
    private readonly Mock<ILogger<FilmService>> _mockLogger;
    private readonly FilmService _service;

    public FilmServiceTests()
    {
        _mockRepository = new Mock<IFilmRepository>();
        _mockLogger = new Mock<ILogger<FilmService>>();
        _service = new FilmService(_mockRepository.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllFilms()
    {
        // Arrange
        var films = new List<Film>
        {
            new Film { Id = 1, Name = "Film 1", IsActive = true },
            new Film { Id = 2, Name = "Film 2", IsActive = true }
        };
        _mockRepository.Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(films);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(films);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsFilm_WhenFilmExists()
    {
        // Arrange
        var film = new Film { Id = 1, Name = "Test Film", IsActive = true };
        _mockRepository.Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(film);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(film);
    }

    [Fact]
    public async Task CreateAsync_AddsFilm_WithDefaultValues()
    {
        // Arrange
        var film = new Film { Name = "New Film", CreatedBy = "User" };
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Film>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(film);

        // Act
        var result = await _service.CreateAsync(film);

        // Assert
        result.IsActive.Should().BeTrue();
        result.CreatedDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }
}
