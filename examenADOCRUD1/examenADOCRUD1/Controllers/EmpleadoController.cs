using examenADOCRUD1.Data;
using examenADOCRUD1.Models;
using examenADOCRUD1.ViewModel;
using Microsoft.AspNetCore.Mvc;

namespace examenADOCRUD1.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly DepartamentoData _departamentoData;
        private readonly EmpleadoData _empleadoData;
        public EmpleadoController(DepartamentoData departamentoData, EmpleadoData empleadoData)
        {
            _departamentoData = departamentoData;
            _empleadoData = empleadoData;
        }
        public async Task<IActionResult> Index(int idDep)
        {
            var vm = new EmpledoVM();
            vm.ListaDepartamentos = await _departamentoData.ListarDeptos();
            ViewBag.IdSeleccionado = idDep;
            try
            {
                if (idDep>0)
                {
                    vm.ListaEmpleados = await _empleadoData.ListarEmplsPorDep(idDep);
                }
                else
                {
                    vm.ListaEmpleados = await _empleadoData.ListarEmpls();
                }
                return View(vm);
            }
            catch(Exception ex)
            {
                vm.ListaEmpleados = new List<Empleado>();
                vm.ListaDepartamentos = new List<Departamento>();
                ViewData["Error"] = "Error al cargar datos: " + ex.Message;
                return View(vm);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int idEmpl)
        {
            var vm = new EmpledoVM(); // Asegúrate que el nombre sea EmpledoVM o EmpleadoVM
            try
            {
                // 1. Buscamos al empleado
                vm.RefModeloEmp = (await _empleadoData.ObtenerEmpleado(idEmpl))!;

                if (vm.RefModeloEmp == null)
                {
                    // Si no existe, mejor mandamos un mensaje al Index
                    TempData["Mensaje"] = "Empleado no encontrado";
                    TempData["Tipo"] = "warning";
                    return RedirectToAction("Index");
                }

                // 2. Cargamos la lista de departamentos para el select
                vm.ListaDepartamentos = await _departamentoData.ListarDeptos();

                // 3. MANDAMOS EL VM COMPLETO A LA VISTA
                return View(vm);
            }
            catch (Exception ex)
            {
                // Usamos TempData para que el error sobreviva al Redirect
                TempData["Mensaje"] = "Error al cargar edición: " + ex.Message;
                TempData["Tipo"] = "danger";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Editar(EmpledoVM vm)
        {
            // 1. Validamos el modelo de entrada
            if (!ModelState.IsValid)
            {
                vm.ListaDepartamentos = await _departamentoData.ListarDeptos();
                return View(vm);
            }

            try
            {
                // 2. Intentamos guardar. Usamos ! para confirmar que no es nulo.
                bool exito = await _empleadoData.EditarEmpleado(vm.RefModeloEmp!);

                if (exito)
                {
                    TempData["AlertMessage"] = "¡Actualizado correctamente!";
                    TempData["AlertIcon"] = "success"; // "success" suele poner el icono verde
                    return RedirectToAction("Index");
                }

                // Si llegó aquí es porque la DB devolvió 0 (no se editó nada)
                ModelState.AddModelError("", "No se pudo actualizar. Es posible que el registro ya no exista.");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Error crítico: " + ex.Message;
                TempData["Tipo"] = "danger";
            }

            // 3. CAMINO DE SALIDA ÚNICO PARA ERRORES:
            // Si llegamos aquí (por error en DB o catch), recargamos y regresamos a la vista
            vm.ListaDepartamentos = await _departamentoData.ListarDeptos();
            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> Guardar(EmpledoVM vm)
        {
            try
            {
                // El VM trae dentro el objeto EmpleadoModelRef poblado por la vista
                // Se lo pasamos al método de tu capa Data
                bool exito = await _empleadoData.GuardarEmpleado(vm.RefModeloEmp);

                if (exito)
                {
                    TempData["Mensaje"] = "¡Empleado guardado exitosamente!";
                    TempData["Tipo"] = "success";
                }
                else
                {
                    TempData["Mensaje"] = "No se pudo guardar, revisa la conexión.";
                    TempData["Tipo"] = "warning";
                }
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Error crítico: " + ex.Message;
                TempData["Tipo"] = "danger";
            }

            // Siempre redirigimos al Index para limpiar el formulario y ver la tabla actualizada
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(EmpledoVM vm)
        {
            try
            {
                // 1. Ejecutamos el borrado y guardamos el resultado (true/false)
                bool eliminado = await _empleadoData.EliminarUsuario(vm.RefModeloEmp.IdEmpleado);

                if (eliminado)
                {
                    TempData["AlertMessage"] = "Registro eliminado";
                    TempData["AlertIcon"] = "warning";
                }
                else
                {
                    TempData["AlertMessage"] = "No se pudo eliminar el registro";
                    TempData["AlertIcon"] = "error";
                }

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Error crítico: " + ex.Message;
                TempData["Tipo"] = "danger";
                return RedirectToAction("Index");
            }
        }
    }
}
