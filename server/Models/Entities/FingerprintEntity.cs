namespace ShazamClone.Models.Entities;

public class FingerprintEntity
{
    public uint Id { get; set; }
    public List<CoupleEntity> Couples { get; set; }
}