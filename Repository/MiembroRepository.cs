public List<Miembro> ObtenerTodos()
{
    List<Miembro> lista = new List<Miembro>();
    
    using var connection = dbConfig.GetConnection();
    connection.Open();

    const string sql = "SELECT cedula, nombre_completo, telefono FROM Miembros";
    
    using var command = new SQLiteCommand(sql, connection);
    using var reader = command.ExecuteReader();

    while (reader.Read())
    {
        // ELIMINA CUALQUIER ETIQUETA [cite...] DE ESTA SECCIÓN
        lista.Add(new Miembro(
            reader["cedula"].ToString() ?? "",
            reader["nombre_completo"].ToString() ?? "",
            reader["telefono"].ToString() ?? ""
        ));
    }
    return lista;
}