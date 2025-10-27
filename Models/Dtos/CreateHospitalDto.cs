using System.ComponentModel.DataAnnotations;

namespace _4EC_Seguridad.Models.Dtos
{
    public record CreateHospitalDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Type { get; set; }
    }
}
