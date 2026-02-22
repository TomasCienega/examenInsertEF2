using examenInsertEF2.Context;
using examenInsertEF2.Models;
using examenInsertEF2.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace examenInsertEF2.Controllers
{
    public class EmpleadoController : Controller
    {
        private readonly ExamenInsertEf2Context _context;
        public EmpleadoController(ExamenInsertEf2Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int idDep)
        {
            var vm = new EmpleadoVM();
            ViewBag.IdSeleccionado = idDep;
            try
            {
                vm.ListaDepartamentos = await _context.Departamentos.ToListAsync();
                if (idDep>0)
                {
                    vm.ListaEmpleados = await _context.Empleados.FromSqlRaw("exec sp_ListarUsuariosPorIdDep {0}", idDep).ToListAsync();
                }
                else
                {
                    vm.ListaEmpleados = await _context.Empleados.Include(tD => tD.IdDepartamentoNavigation).ToListAsync();
                }
                return View(vm);
            }
            catch (Exception ex) {

                //Al hacer new List<Empleado>(), le dices a la vista:
                //"Mira, no traigo datos porque hubo un error, pero aquí tienes una lista vacía para que no te rompas".
                vm.ListaEmpleados = new List<Empleado>();
                vm.ListaDepartamentos = new List<Departamento>();
                ViewData["Error"] = "Error al cargar datos: " + ex.Message;
                return View(vm);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Guardar(EmpleadoVM vm)
        {
            try
            {
                // El VM trae dentro el objeto EmpleadoModelRef poblado por la vista
                // Se lo pasamos al método de tu capa Data

                await _context.AddAsync(vm.EmpleadoModelReference);
                int _filas_afectadas = await _context.SaveChangesAsync();

                if (_filas_afectadas > 0)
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
    }
}
