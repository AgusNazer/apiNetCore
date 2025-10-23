namespace apiPracticaCore.Models
{
    // sin utilizar entity framework, debemos crear las clases asi
    public class Empleados
    {
        public int IdEmpleado { get; set; }
        public string nombre { get; set; }
        public string apellido { get; set; }
        public int edad {  get; set; }
        public string numero { get; set; }
        public string email { get; set; }
        public string direccion { get; set; }

    }
}
