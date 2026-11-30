using FixNet.Domain.Abstractions;

namespace FixNet.Domain.Technic;

public class Technician : IAuditable
{
    public TechnicianId Id { get; private set; }
    public bool IsActive { get; private set; }
    public string Specialization { get; private set; } = string.Empty;
    public Phone Phone { get; private set; } = null!;
    public DateTime CreatedAt { get; }
    public DateTime UpdatedAt { get; }

    private Technician()
    {
    }

    public static Technician Create(string specialization, Phone phone) =>
        new()
        {
            Id = TechnicianId.Create(),
            IsActive = false,
            Specialization = specialization,
            Phone = phone
        };
}