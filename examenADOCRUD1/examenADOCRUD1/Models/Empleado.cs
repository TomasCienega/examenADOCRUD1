namespace examenADOCRUD1.Models
{
    public class Empleado
    {
        public int IdEmpleado { get; set; }
        public string NombreEmpleado { get; set; } = string.Empty;
        public Departamento DepartamentoRef {  get; set; } = new();
    }
}
