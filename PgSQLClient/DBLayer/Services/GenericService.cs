using Microsoft.EntityFrameworkCore;
using PgSQLClient.DBLayer.Models;
using System.Reflection;

namespace PgSQLClient.DBLayer.Services
{
    public class GenericService<Entity> where Entity : class, IBaseEntity
    {
        private readonly DBContext _context;

        public GenericService(DBContext dbContext)
        {
            _context = dbContext;
        }

        public IQueryable<Entity> GetAll()
        {
            return _context.Set<Entity>().AsNoTracking();
        }

        public Task<Entity?> GetById(long id)
        {
            return _context.Set<Entity>().AsNoTracking().FirstOrDefaultAsync(e => e.id == id);
        }

        public async Task<Entity> Create(Entity entity)
        {
            await _context.Set<Entity>().AddAsync(entity);
            await _context.SaveChangesAsync();

            return await Task.FromResult(entity);
        }

        //Update single
        public async Task<Entity?> Update(Entity entity)
        {
            try
            {
                var entry = _context.Set<Entity>().Update(entity);

                PropertyInfo[] properties = typeof(Entity).GetProperties();
                foreach (PropertyInfo property in properties)
                {
                    var objVal = property.GetValue(entity);
                    if (objVal == null || property.Name.Equals("id") || property.Name.Equals("guid") || property.Name.Equals("createdAt") || property.Name.Equals("createdBy"))
                        entry.Property(property.Name).IsModified = false;
                }

                await _context.SaveChangesAsync();

                return await GetById(entity.id);
            }
            catch (Exception ex)
            { 
                throw ex; 
            }
        }

        public async Task<bool> Delete(long id)
        {
            try
            {
                var entity = await GetById(id);
                _context.Set<Entity>().Remove(entity);
                var deleteCount = await _context.SaveChangesAsync();

                return deleteCount > 0 ? true : false;
            }
            catch (Exception ex)
            { 
                throw ex; 
            }
        }
    }//class

}//namespace
