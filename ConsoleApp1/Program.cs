// See https://aka.ms/new-console-template for more information
Estudiante e = new Estudiante();
int edad;
int n;
bool esNumero;
bool esEdadValida;
do {     Console.WriteLine("Ingrese el nombre del estudiante:");
    e.Nombre = Console.ReadLine();
} while (string.IsNullOrEmpty(e.Nombre) || e.Nombre.Length <= 3);
do
{
    Console.WriteLine("Ingrese edad del estudiante:");
    esEdadValida = int.TryParse(Console.ReadLine(),out edad);
        if (esEdadValida) { 
            e.Edad = edad;
    }
    else
        {
            Console.WriteLine("Debe ingresar un número válido");
        }
}
while (!esEdadValida || edad <= 0);
do
{
    Console.WriteLine("Ingrese la nota del estudiante:");

    esNumero = int.TryParse(Console.ReadLine(), out n);

    if (!esNumero)
        Console.WriteLine("Debe ingresar un número válido");
    else
        e.Nota = n;

} while (!esNumero || n < 0 || n > 100);

Console.WriteLine("Resultado: " + e.Estado());

Console.ReadLine();
class Estudiante
{
    private string nombre;

    public string Nombre
    {
        get { return nombre; }
        set { if (value.Length > 3)  
            nombre = value;
        else Console.WriteLine("el nombre no se puede agregar ya que no cumple con mas de 3 caracteres"); }
    }
    private int edad;

    public int Edad
    {
        get { return edad; }
        set { if(value >0) 
            edad = value;
            else Console.WriteLine("La edad debe ser mayor a 0 ");
        }
    }

    private int nota;

    public int Nota
    {
        get { return nota; }
        set
        {
            if (value >= 0 && value <= 100)
                nota = value;
            else
                Console.WriteLine("La nota debe estar entre 0 y 100");
        }
    }

    public string Estado()
    {
        if (nota >= 61)
            return "Aprobado";
        else
            return "Reprobado";
    }
}




