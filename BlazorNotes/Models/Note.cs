namespace BlazorNotes.Models;

public class Note
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ModifiedAt { get; set; }
    public bool IsCompleted { get; set; }
    public bool IsArchived { get; set; }
}
