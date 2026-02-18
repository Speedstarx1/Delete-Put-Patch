using static CarProject.Domain.Enums.DomainEnums;
namespace CarProject.Application.Implementation
{
    public class UpdateCarDto
    {
        public int Id { get; set; }
        public FuelTypes FuelType { get; set; }
        public int FuelLiter { get; set; }
        public string Model { get; set; }
        public DateTime ManufactureDate { get; set; }
        public CarDimensionsDto CarDimentions { get; set; }
    }

    
}
