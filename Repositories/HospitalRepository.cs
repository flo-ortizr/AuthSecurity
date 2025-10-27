using Microsoft.EntityFrameworkCore;
using _4EC_Seguridad.Data;
using _4EC_Seguridad.Models;

namespace _4EC_Seguridad.Repositories
{
    public class HospitalRepository : IHospitalRepository
    {
        private readonly AppDbContext _db;
        public HospitalRepository(AppDbContext db)
        {
            _db = db;
        }
        public async Task Add(Hospital hospital)
        {
            await _db.Hospitals.AddAsync(hospital);
            await _db.SaveChangesAsync();
        }

        public async Task<IEnumerable<Hospital>> GetAll()
        {
            return await _db.Hospitals.ToListAsync();
        }

        public async Task<Hospital> GetOne(Guid id)
        {
            return await _db.Hospitals.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Update(Hospital hospital) 
        {
            _db.Hospitals.Update(hospital);
            await _db.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var h = await _db.Hospitals.FirstOrDefaultAsync(h => h.Id == id);
            if(h != null)
            {
                _db.Hospitals.Remove(h);
                await _db.SaveChangesAsync();
            }
        }
    }
}
