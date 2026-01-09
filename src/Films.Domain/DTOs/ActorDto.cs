namespace Films.Domain.DTOs;

public class ActorDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Surname { get; set; }
    public int? SexId { get; set; }
    public string? SexName { get; set; }
    public DateTime? BirthDate { get; set; }
}

public class ActorCreateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Surname { get; set; }
    public int? SexId { get; set; }
    public DateTime? BirthDate { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
}

public class ActorUpdateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Surname { get; set; }
    public int? SexId { get; set; }
    public DateTime? BirthDate { get; set; }
    public string ModifiedBy { get; set; } = string.Empty;
}
