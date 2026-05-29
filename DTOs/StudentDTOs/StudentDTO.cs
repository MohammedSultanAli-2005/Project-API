namespace Project.DTOs.StudentDTOs
{
    public class StudentDTO
    {
        public string Name { get; set; }
        public string StudentNumber { get; set; }

        public string? Level { get; set; }
        public string? PhoneNumber { get; set; }

        public decimal? GPA { get; set; }

        public int DepartmentID { get; set; }
        public int UniversityID { get; set; }
        public int SpecialtyID { get; set; }

        public string Email { get; set; }
        public string Password { get; set; }

    }

}
