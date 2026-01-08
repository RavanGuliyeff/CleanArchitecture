namespace Peerstack.Domain.Entities
{
    public class StudentDetail
    {
        public int Id { get; set; }
        public string Address { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public string GuardianName { get; set; } = string.Empty;
        public string GuardianContact { get; set; } = string.Empty;
        // Navigation property
        public string UserId { get; set; } = string.Empty;
        public AppUser User { get; set; } = null!;
    }
}
