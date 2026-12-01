// Inicializador de objeto
var p = new Persona { Nombre = "Ana", Edad = 30 };

// Referencias: b y a apuntan al mismo objeto
var a = new Persona { Nombre = "Luis" };
var b = a;

b.Nombre = "Marta";

Console.WriteLine(a.Nombre);

class Persona
{
    public string Nombre { get; set; } = "";
    public int Edad { get; set; }
}
