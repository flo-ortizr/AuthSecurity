using _4EC_Seguridad.Models;
using _4EC_Seguridad.Models.Dtos;

namespace _4EC_Seguridad.Services
{
    public interface IHospitalService
    {
        Task<IEnumerable<Hospital>> GetAll();
        Task<Hospital> GetOne(Guid id);
        Task<Hospital> CreateHospital(CreateHospitalDto dto);
        Task Update(Hospital hospital);
        Task Delete (Guid id);
    }
}
