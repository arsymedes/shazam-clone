using Microsoft.EntityFrameworkCore;

namespace ShazamClone.Models.Entities;

[Index(nameof(Title), nameof(Artist), IsUnique = true)]
public class SongEntity
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Artist { get; set; }
}