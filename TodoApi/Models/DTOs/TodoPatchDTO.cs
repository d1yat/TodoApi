namespace TodoApi.Models.DTOs;

public class TodoPatchDTO
{
    public string? Name { get; set; }
    public bool? IsComplete { get; set; }
}
