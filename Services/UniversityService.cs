using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.DTOs.UnuversityDTOs;
using Project.Models;
using Project.Models.Enums;
using System.Diagnostics.Contracts;

namespace Project.Services
{
    public class UniversityService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<AspNetUser> userManager;

        public UniversityService(ApplicationDbContext dbContext,UserManager<AspNetUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }


        public async Task<IEnumerable< University>> GetUniversityAll()
        {
            try
            {

                return await dbContext.Universities.AsNoTracking().ToListAsync();
            }
            catch (Exception ex )
            {

                return null;
            }
        }

        public async Task<University?> GetUniversityById(int UniversityId,bool includeStudent=false,bool includeDepartment=false )
        {
            try
            {
                if (includeStudent)
                    return await dbContext.Universities.AsNoTracking().Include(u=>u.Students).FirstOrDefaultAsync(u => u.UniversityID == UniversityId);
                else if(includeDepartment)
                    return await dbContext.Universities.AsNoTracking().Include(u => u.Departments).FirstOrDefaultAsync(u => u.UniversityID == UniversityId);
                else
                    return await dbContext.Universities.AsNoTracking().FirstOrDefaultAsync(u => u.UniversityID == UniversityId);

            }
            catch (Exception ex)
            {

                return null;
            }


        }



        public async Task<University> AddUniversityAsync(UniversityDTO universityDto)
        {
            try
            {
                var user = await CreateASPnetUaserObject(universityDto);

                var result = await userManager.CreateAsync(user, universityDto.Password);

                if (!result.Succeeded)
                {
                    return null;
                }

                var uninersity = await CreateUniversityObject(universityDto, user);

                await dbContext.Universities.AddAsync(uninersity);
                await dbContext.SaveChangesAsync();

                return uninersity;


            }
            catch (Exception)
            {

                return null;
            }


        }

       


        public async Task<University> UpdateUniversityAsync(int id ,UpdateUniversityDTO dTO)
        {
            try
            {

                var exUniversity = await dbContext.Universities.Include(u=>u.User).FirstOrDefaultAsync(u=>u.UniversityID==id);

                if (exUniversity == null)
                    return null;

                else
                {

                    await UpdateWithUser(exUniversity, dTO);

                    await dbContext.SaveChangesAsync();

                    return exUniversity;

                }


            }
            catch (Exception)
            {

               return null;
            }
        }
        
      
        public async Task<(bool,string)> DeleteUniversityAsync(int id )
        {

            try
            {
                var univ = await dbContext.Universities.FirstOrDefaultAsync(u => u.UniversityID == id);

                if (univ == null)
                {
                    return (false, "The University could not be deleted.");
                }
                else
                    dbContext.Universities.Remove(univ);
                await dbContext.SaveChangesAsync();
                return (true, "The University is Deleted ");

            }
            catch (Exception ex)
            {

                return (false, $"An Error accured , Error Message {ex.Message}");
            }
       
        }



        private async Task UpdateWithUser(University exUniversity,UpdateUniversityDTO university)
        {
            exUniversity.Name = university.Name;
            exUniversity.Email = university.Email;
            exUniversity.Address = university.Address;
            exUniversity.PhoneNumber = university.PhoneNumber;
            exUniversity.IsActive = true;



            exUniversity.User.Email = university.Email;
            exUniversity.User.FullName = university.Name;
            exUniversity.User.PhoneNumber = university.PhoneNumber;
            exUniversity.User.IsActive = true;

        }




      private async Task<University> CreateUniversityObject(UniversityDTO dto,AspNetUser user)
      {
            University university = new University
            {
                Name = dto.Name,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber,
                IsActive = true,
                Email = dto.Email,
                UserID=user.Id,
            };
            return university;
      }


        private async Task<AspNetUser> CreateASPnetUaserObject(UniversityDTO dto)
        {
            var user = new AspNetUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                FullName = dto.Name,
                IsActive = true,
                AccountType = AccountType.University,
                CreatedAt = DateTime.UtcNow,

            };

            return user;
        }














    }
}
