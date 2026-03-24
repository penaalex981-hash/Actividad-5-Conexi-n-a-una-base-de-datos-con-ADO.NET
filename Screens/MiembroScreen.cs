using Spectre.Console;
using FitLife.Services;

namespace FitLife.Screens;

public class MiembroScreen(MiembroService service)
{
    public void MostrarTabla()
    {
        var miembros = service.ListarMiembros();
        
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[yellow]LISTADO DE MIEMBROS[/]")
            .AddColumn("[blue]Cédula[/]")
            .AddColumn("[blue]Nombre[/]")
            .AddColumn("[blue]Teléfono[/]");

        foreach (var m in miembros)
        {
            table.AddRow(m.Cedula, m.NombreCompleto, m.Telefono);
        }

        AnsiConsole.Write(table);
    }
}