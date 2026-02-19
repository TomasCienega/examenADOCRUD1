using examenADOCRUD1.Models;

namespace examenADOCRUD1.ViewModel
{
    public class EmpledoVM
    {
        public List<Empleado> ListaEmpleados { get; set; } = new();
        public Empleado RefModeloEmp { get; set; } = new();
        public List<Departamento> ListaDepartamentos { get; set; } = new();
    }
}
