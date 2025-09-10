namespace ShazamClone.Models.Entities;

public class CoupleEntity
{
    public uint Id { get; set; }
    public int AnchorTime { get; set; }
    public Guid SongId { get; set; }


    public uint FingerprintId { get; set; } // Foreign Key
}