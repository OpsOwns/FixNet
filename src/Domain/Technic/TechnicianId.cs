namespace FixNet.Domain.Technic;

public readonly record struct TechnicianId(Guid Value)
{
    public static TechnicianId Empty => new(Guid.Empty);
    public static TechnicianId Create() => new(Guid.CreateVersion7());
}