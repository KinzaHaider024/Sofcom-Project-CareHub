namespace CareHub.Models
{
    public class Doctor
    {
        public int Id { get; set; }

        public int? UserId { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string? Specialization { get; set; }

        public string? Phone { get; set; }
    }
}
