using CarProject.Domain.Structs;  
using CarProject.Domain.Enums;

namespace CarProject.Application.Dtos.Requests
{
    public class PatchCarDto
    {
        public int Id { get; set; }
        public string? Model { get; set; }
        public DomainEnums.FuelTypes? FuelType { get; set; }  
        public double? FuelLiter { get; set; }
        public DateTime? ManufactureDate { get; set; }
        public CarDimensions? CarDimentions { get; set; }
    }
}


