using Project.Models.Enums;

namespace Project.DTOs.InstitutionDTOs
{
    public class InstitutionDTO
    {

        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string? Address { get; set; }
        public InstitutionType? InstitutionType { get; set; }

        public string Password { get; set; }

        public string? ContactPersonName { get; set; }

    }
}
