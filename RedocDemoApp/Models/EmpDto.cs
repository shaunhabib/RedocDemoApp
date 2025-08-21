namespace RedocDemoApp.Models
{
    public class EmpDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public bool IsActive { get; set; }
        public DateTime JoinDate { get; set; }
        public List<AddressDto> Address { get; set; }
    }

    public class AddressDto
    {
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? Country { get; set; }
        public string? District { get; set; }
        public string? Area { get; set; }
    }
}
