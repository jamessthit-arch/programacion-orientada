var u = new Usuario
{
    Email = "a@b.co"
};

Console.WriteLine(u.Email);
Console.WriteLine(u.Rol);

// u.Rol = "admin";
// Error de compilación.

class Usuario
{
    public required string Email { get; init; }

    public string Rol { get; init; } = "invitado";
}
