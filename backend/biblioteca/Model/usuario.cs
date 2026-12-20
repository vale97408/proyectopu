namespace biblioteca.Model;
public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;

    public string Clave { get; set; } = string.Empty;
    public bool Estado { get; set; }
    public string Correo { get; set; } = string.Empty;
}