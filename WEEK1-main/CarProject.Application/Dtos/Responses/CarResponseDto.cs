using CarProject.Application.Implementation;
using CarProject.Domain.Structs;  


namespace CarProject.Application.Dtos.Responses
{
    public class CarResponseDto
    {
        public int Id {get; set; }
        public string Model { get; set; }
        public int FuelLiter { get; set; }
        public string FuelType { get; set; }
        public DateTime ManufactureDate { get; set; }
        public CarDimensions CarDimentions { get; set; }
    }
}