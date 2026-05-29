using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Project.DTOs.StudentDTOs
{
    public class UpdateStudentDTO
    {
        public string Name { get; set; }
        public string StudentNumber { get; set; }

        public string? Level { get; set; }
        public string? PhoneNumber { get; set; }

        

       

        public string? ProfileImagePath { get; set; }

        public string? CVPath { get; set; }

        public string Email { get; set; }
    }
}

