using FitLife.Models;
using FitLife.Repository;

namespace FitLife.Services;

// El constructor recibe el repositorio automáticamente
public class MiembroService(MiembroRepository repository)
{
    public List<Miembro> ListarMiembros() => repository.ObtenerTodos();

    // Aquí puedes agregar el resto de funciones (Buscar, Actualizar, etc.)
}