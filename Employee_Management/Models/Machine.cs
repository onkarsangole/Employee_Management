using System.Diagnostics.Metrics;

namespace Employee_Management.Models
{
    public class Machine
    {
        public int Id { get; set; }

        public string? MachineName { get; set; }

        public bool IsActive { get; set; }
        public ICollection<Measurement> measurements { get; set; }
    }
}
