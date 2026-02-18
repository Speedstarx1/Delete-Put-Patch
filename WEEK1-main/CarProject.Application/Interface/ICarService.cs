using CarProject.Application.Dtos.Responses;
using CarProject.Application.Implementation;
using CarProject.Application.Utility;
using CarProject.Domain.Entities;
using CarProject.Application.Dtos.Requests;


namespace CarProject.Application.Interface
{
    public interface ICarService
    {
        public ResponseModel<CarResponseDto> CreateCar(CreateCarDto createCarDto);
        public ResponseModel<List<CarResponseDto>> GetAllCars();
        public ResponseModel<CarResponseDto>? UpdateCar(int id, UpdateCarDto updateCarDto);
        public ResponseModel<CarResponseDto>? PatchCar(int id, PatchCarDto patchCarDto);
        bool DeleteCar(int id);
        public void Start();
        public void Stop(Car car);
        public void Drive();
        public void Drive(string mode);
        public void Drive(string mode, string offset);
        public bool ActivateSystemControl(Car car, string direction);
        
    }
}