using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.DTOs.StudentDTOs;
using Project.Models;
using Project.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static Project.DTOs.StudentDTOs.UpdateStudentDTO;

namespace Project.Services
{
    public class StudentService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<AspNetUser> userManager;

        public StudentService(ApplicationDbContext dbContext,UserManager<AspNetUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }


        public async Task<IEnumerable<Student>> GetStudentsAll()
        {
            try
            {
                return await dbContext
                    .Students
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception)
            {

               return  null;
            }
        }

        public async Task<Student?> GetStudentById(int studendId )
        {
            try
            {
                return await  dbContext.Students.AsNoTracking().FirstOrDefaultAsync(s => s.StudentID == studendId);
            }
            catch (Exception)
            {

                return null;
            }

        }



        public async Task<Student> AddStudentAsync(StudentDTO studentDto)
        {
            try
            {
                var user = await CreateAspNetUserObject(studentDto);

                var result = await userManager.CreateAsync(user, studentDto.Password);

                if (!result.Succeeded)
                    return null;

                var student = await CreateStudentObject(studentDto, user);

                await dbContext.Students.AddAsync(student);

                await dbContext.SaveChangesAsync();

                return student;

            }
            catch (Exception ex)
            {

                return null;
            }
        }

        //public async Task<Student> AddStudentAsync(StudentDTO studentDto)
        //{
        //    try
        //    {
        //        var user = await CreateAspNetUserObject(studentDto);

        //        if (user == null)
        //            return null;

        //        var result = await userManager.CreateAsync(user, studentDto.Password);

        //        // Debug مهم جداً
        //        if (!result.Succeeded)
        //        {
        //            var errors = string.Join(" | ", result.Errors.Select(e => $"{e.Code}: {e.Description}"));
        //            Console.WriteLine($"Create User Failed: {errors}");
        //            // أو throw new Exception(errors); لو بدك تشوفه في Swagger
        //            return null;
        //        }

        //        // لو وصل هنا يعني نجح فعلاً
        //        var student = await CreateStudentObject(studentDto, user);

        //        await dbContext.Students.AddAsync(student);
        //        await dbContext.SaveChangesAsync();

        //        return student;
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Exception: {ex.Message}");
        //        return null;
        //    }
        //}


        public async Task<Student> UpdateStudentAsync(int id ,UpdateStudentDTO dTO)
        {
            try
            {
                var exStudend = await dbContext.Students.Include(s=>s.User).FirstOrDefaultAsync(s => s.StudentID == id);

                if (exStudend == null)
                    return null;

                else
                {
                     UpdateWithUser(exStudend, dTO);

                    await dbContext.SaveChangesAsync();

                    return exStudend;

                }

            }
            catch (Exception ex)
            {

                throw;
            }
        }



        public async Task<(bool,string)> DeleteStudentAsync(int id )
        {

            try
            {
                var std =await dbContext.Students.FirstOrDefaultAsync(s => s.StudentID == id);
                if (std == null)
                {
                    return (false, "Student could not Deleted ");

                }
                
                dbContext.Students.Remove(std);

                await dbContext.SaveChangesAsync();

                return (true, "studen is Deleted ");
            }
            catch (Exception ex)
            {
                return (false, $"Some Error is happend ,Error Message {ex.Message}");
                
            }
        }


        private async Task<Student> CreateStudentObject(StudentDTO dto,AspNetUser user)
        {
            Student student = new Student
            {
                Name = dto.Name,
                StudentNumber = dto.StudentNumber,
                Level = dto.Level,
                PhoneNumber = dto.PhoneNumber,
                DepartmentID = dto.DepartmentID,
                UniversityID = dto.UniversityID,
                UserID = user.Id,
                SpecialtyID=dto.SpecialtyID,


            };
            return student;
        }

        
        private async Task<AspNetUser> CreateAspNetUserObject(StudentDTO dto)
        {
            AspNetUser user = new AspNetUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                FullName = dto.Name,
                IsActive = true,
                AccountType = AccountType.Student,
                CreatedAt = DateTime.UtcNow,
            };
            return user;
        }


        private void  UpdateWithUser(Student exStudent,UpdateStudentDTO student)
        {

            exStudent.Name=student.Name;
            exStudent.PhoneNumber=student.PhoneNumber;       
            exStudent.Level=student.Level;
            
            exStudent.CVPath=student.CVPath;
            exStudent.ProfileImagePath=student.ProfileImagePath;


            
            exStudent.User.FullName = student.Name;
            exStudent.User.PhoneNumber = student.PhoneNumber;
            exStudent.User.IsActive = true;
            exStudent.User.Email=student.Email;

        }



        
        
      
        


























    }
}
