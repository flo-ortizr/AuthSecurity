using _4EC_Seguridad.Models;
using _4EC_Seguridad.Models.Dtos;
using _4EC_Seguridad.Repositories;

namespace _4EC_Seguridad.Services
{
    public class HospitalService : IHospitalService
    {
        private readonly IHospitalRepository _repo;
        public HospitalService(IHospitalRepository repo)
        {
            _repo = repo;
        }
        public async Task<Hospital> CreateHospital(CreateHospitalDto dto)
        {
            var hospital = new Hospital
            {
                Id = dto.Id,
                Name = dto.Name,
                Address = dto.Address,
                Type = dto.Type
            };
            await _repo.Add(hospital);
            return hospital;
        }

        public async Task<IEnumerable<Hospital>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Hospital> GetOne(Guid id)
        {
            return await _repo.GetOne(id);
        }

        public async Task Update(Hospital hospital)
        {
            await _repo.Update(hospital);
        }

        public async Task Delete(Guid id) 
        {
            await _repo.Delete(id);
        }
    }
}
