using Microsoft.EntityFrameworkCore;
using PgSQLClient.DBLayer.Models;

namespace PgSQLClient.DBLayer.Services
{
    public class UserService : GenericService<User>
    {
        private readonly DBContext dbcontext;

        public UserService(DBContext dbcontext) : base(dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public async Task<string> GetUserById(long userId)
        {
            try
            {
                var user = await dbcontext.user.Where(x => x.id == userId)
                    .Select(s => new { s.fullname }).FirstOrDefaultAsync();
                return user != null ? user.fullname : string.Empty;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<bool> DeleteUserById(long userId)
        {
            try
            {
                return await Delete(userId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<string> GetUserByZipcode(string zip)
        {
            try
            {
                var user = await dbcontext.user.Where(x => x.addressb.zipcode == zip)
                    .Select(s => new { s.fullname }).FirstOrDefaultAsync();
                return user != null ? user.fullname : string.Empty;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<string> GetCityByZipcode(string zip)
        {
            try
            {
                var user = await dbcontext.user.Where(x => x.address.zipcode.Contains(zip))
                    .Select(s => new { s.address.city }).FirstOrDefaultAsync();
                return user != null ? user.city : string.Empty;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<string> GetStreetByZipcode(string zip)
        {
            try
            {
                var user = await dbcontext.user.Where(x => x.addressb.zipcode.Contains(zip))
                    .Select(s => new { s.addressb.street }).FirstOrDefaultAsync();
                return user != null ? user.street : string.Empty;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<string> UpdateAddressByUserId(string zip, string street, string city, long id)
        {
            try
            {
                User? user = await GetById(id);
                if (user != null)
                {
                    user.addressb.street = street;
                    user.addressb.city = city;
                    user.addressb.zipcode = zip;
                    user.address.street = street;
                    user.address.city = city;
                    user.address.zipcode = zip;

                    await Update(user);
                    return "updated";
                }
                else
                    return "not found";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<string> CreateNewUser(string zip, string street, string city, string fullname, string email)
        {
            try
            {
                User? newUser = new();

                newUser.addressb = new Address
                {
                    street = street,
                    city = city,
                    zipcode = zip
                };

                newUser.address = new Address
                {
                    street = street,
                    city = city,
                    zipcode = zip
                };
                newUser.email = email;
                newUser.fullname = fullname;
                newUser.createdAt = DateTime.Now.ToUniversalTime();

                await Create(newUser); //Generic method in Parent class
                return "created";
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }//class
}//namespace
