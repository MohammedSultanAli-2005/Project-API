using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.DTOs.InstitutionDTOs;
using Project.Models;
using Project.Models.Enums;

namespace Project.Services
{
    public class InstitutionService
    {
        private readonly ApplicationDbContext dbContext;
        private readonly UserManager<AspNetUser> userManager;

        public InstitutionService(ApplicationDbContext dbContext,UserManager<AspNetUser> userManager)
        {
            this.dbContext = dbContext;
            this.userManager = userManager;
        }

        public async Task<IEnumerable<TrainingInstitution>> GetInstitutionAll()
        {
            try
            {
                return await dbContext
                    .TrainingInstitutions
                    .AsNoTracking()
                    .ToListAsync();
            }
            catch (Exception)
            {

                return null;
            }
        }

        
        public  async Task<TrainingInstitution?> GetInstitutionById(int institutionsId, bool includeOpportunity=false)
        {
            try
            {

                if(includeOpportunity)
                    return await dbContext
                        .TrainingInstitutions
                        .AsNoTracking()
                        .Include(i=>i.TrainingOpportunities)
                        .FirstOrDefaultAsync(i=>i.InstituationID==institutionsId);
                else
                    return await dbContext
                       .TrainingInstitutions
                       .AsNoTracking()
                       .FirstOrDefaultAsync(i => i.InstituationID == institutionsId);

            }
            catch (Exception)
            {

                return null;
            }
        }



        public async Task<TrainingInstitution> AddInstitutionAsync(InstitutionDTO institutionDto)
        {
            try
            {

                var user = await CreateASPnetUaserObject(institutionDto);

                var result = await userManager.CreateAsync(user, institutionDto.Password);

                if(!result.Succeeded)
                {
                    return null;
                }

                var institution = await CreateInstiuationObject(institutionDto,user);

                await dbContext.TrainingInstitutions.AddAsync(institution);

                await dbContext.SaveChangesAsync();

                return institution;


            }
            catch (Exception)

            {

                return null;
            }
        }


        public async Task<TrainingInstitution> UpdateInstitutionAsync(int id,UpdateInstitutionDTO institution)
        {
            try
            {
                var exTrainingInstitution = await dbContext.TrainingInstitutions.Include(i=>i.User).FirstOrDefaultAsync(i => i.InstituationID == id);

                if (exTrainingInstitution == null)
                    return null;

                else
                {

                    await UpdateWithUser(exTrainingInstitution, institution);

                    await dbContext.SaveChangesAsync();

                    return exTrainingInstitution;   

                }

            }
            catch (Exception)
            {

                return null;
            }
        }


        public async Task<(bool,string)> DeleteInstitutionAsync(int id)
        {
            try
            {
                var inst = await dbContext.TrainingInstitutions.FirstOrDefaultAsync(i => i.InstituationID == id);

                if (inst == null)
                    return (false, "The TrainingInstitution could not be deleted.");

                else
                    dbContext.TrainingInstitutions.Remove(inst);
                await dbContext.SaveChangesAsync();
                return (true, "TrainingInstitution is deleted");
            }
            catch (Exception ex)
            {

               return (false, $"An Error accured , Error Message {ex.Message}");
            }
        }



        private async Task<TrainingInstitution> CreateInstiuationObject(InstitutionDTO dto ,AspNetUser user)
        {
            var institution = new TrainingInstitution
            {
                Name = dto.Name,
                InstitutionType = dto.InstitutionType,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email,
                IsActive = true,
                UserID = user.Id,
                ContactPersonName=dto.ContactPersonName,

            };
            return institution;
        }

        private async Task<AspNetUser> CreateASPnetUaserObject(InstitutionDTO dto)
        {
            var user = new AspNetUser
            {
                UserName = dto.Email,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                FullName = dto.Name,
                IsActive = true,
                AccountType=AccountType.Institution,
                CreatedAt=DateTime.UtcNow,

            };

            return user;
        }



        private async Task UpdateWithUser(TrainingInstitution exTrainingInstitution,UpdateInstitutionDTO institution)
        {
            exTrainingInstitution.Name = institution.Name;
            exTrainingInstitution.PhoneNumber = institution.PhoneNumber;
            exTrainingInstitution.Address = institution.Address;
            exTrainingInstitution.Email = institution.Email;
            exTrainingInstitution.IsActive = true;

            exTrainingInstitution.User.Email = institution.Email;
            exTrainingInstitution.User.FullName = institution.Name;
            exTrainingInstitution.User.PhoneNumber = institution.PhoneNumber;
            exTrainingInstitution.User.IsActive = true;
            


        }


    }
}
