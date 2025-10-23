
using apiPracticaCore.Models;

namespace apiPracticaCore.Servicios
{
    public interface IEmpleadosService
    {
        Task<List<Empleado>> AllUsers();
        Task<int> AddUser(Empleado empleado);
        Task<int> UpdateUser(Empleado empleado);
        Task<int> DeleteUser(int id);
    }
}
