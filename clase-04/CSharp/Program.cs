namespace CSharp
{
    /*
        Ejecución del Programa === Lugar en el que se usan/crean los Objetos => Los elementos concretos del modelo
    */
    class Program
    {
        static void Main()
        {
            // Console.WriteLine("Esto es lo que dotnet run compila y ejecuta");

            // Persona objPersona = new Persona(123456789, "Pepe");
            // Persona objPersona1 = new(987654321, "Pepa");

            // Asigno un nombre
            // objPersona.SetNombre("Pepe");
            // objPersona1.SetNombre("Pepa");

            // Pregunto el nombre
            // Console.WriteLine($"El nombre de objPersona es: {objPersona.GetNombre()}");
            // Console.WriteLine($"El nombre de objPersona1 es: {objPersona1.GetNombre()}");
            // objPersona.Correr();


            Administrativo administrativo = new(123456, "Pepin", 123);

            Alumno alumno = new(123456789, "Juan Pérez");
            AlumnoBecado alumnoBecado = new(456123789, "María Gómez", 0.5);


            administrativo.InscribirAlumno(alumno);
            administrativo.InscribirAlumno(alumnoBecado);

            administrativo.MostrarAlumnosInscriptos();
        }
    }


    /*
        Abstracciones del Programa === POO => Planos del modelo


        Paradigma de la Programación Orientada a Objetos
            -> El paradigma de programación orientada a objetos plantea que todo sistema o proceso informático puede modelarse con Objetos que se encuentren vivos en algún tipo de Ambiente y se relacionan con otros Objetos enviando y recibiendo Mensajes. Es decir, programar bajo este paradigma, implica que nuestros programas, deberán ser pensados sólo con objetos y mensajes.
            -> 4 Pilares
                -> Abstracción - Se utiliza para pensar qué capacidades debe tener una Clase
                -> Herencia - Se utiliza para no repetir código innecesario
                    -> Una Clase debería heredar de otra si podemos pensarla como la Clase de la que hereda
                -> Encapsulamiento - Una Clase no debe permitir modificaciones por fuera de la misma
                    -> Modificadores de Visibilidad - Elementos que permite indicar DÓNDE se pueden usar los Atributos y Métodos que se escriben en la Clase
                        -> public - Se pueden modificar/usar en cualquier lado
                        -> private - Sólo se pueden modificar/usar dentro la Clase en que se los declara
                        -> protected - Se pueden modificar/usar en la Clase en la que se escribe y sus Clases herederas
                    -> Por Regla General
                        -> Atributos - private
                        -> Métodos - public    
                    -> Getters/Setters - Métodos para leer/modificar los valores almacenados en los Atributos      
                -> Polimorfismo - Un mismo Método hace cosas distintas dependiendo de la Clase
                    -> Sobrecarga Método por Herencia - En la Clase heredera, volvemos a escribir un método para modificar la funcionalidad
                    -> Sobrecarga de Método - Escribir el mismo Método más de una vez, pasándole parámetros distintos
                    -> Sobrecarga de Constructor - Escribir el mismo Constructor más de una vez, pasándole parámetros distintos
            -> Clase - Modelo sobre el que se crean los Objetos  
                -> Atributos (variables)
                    -> Responden la pregunta ¿Qué tiene?
                -> Métodos (funciones)  
                    -> Responden la pregunta ¿Qué puede hacer?
                -> Son Tipo de Dato
            -> Objeto - Instancia de una Clase
                -> new - Palabra reservada para indicar que se va a crear una instancia de clase
    */

    abstract class Persona
    {
        /*
            Atributos === Características de una Clase
        */
        private string Nombre;
        protected int Dni;

        // constructor
        public Persona(int dni, string nombre)
        {
            Nombre = nombre;
            Dni = dni;
        }


        /*
            Setters/Getters
        */

        // Permito que otra persona me pregunte mi nombre
        public string GetNombre()
        {
            return Nombre;
        }

        // Permito que otra persona me de un nombre
        // public void SetNombre(string nombre)
        // {
        //     Nombre = nombre;
        // }

        /*
            Métodos === Acciones de una Clase
        */
        public void Correr()
        {
            Console.Write("Soy una persona corriendo");
        }

        public void Correr(int velocidad)
        {
            Console.Write($"Soy una persona corriendo de forma: ${velocidad}");
        }

        public abstract void MostrarFicha();
    }

    // constructor primario
    class Administrativo(int dni, string nombre, int legajo) : Persona(dni, nombre)
    {
        private int Legajo = legajo;
        private List<Alumno> Alumnos = [];


        public void InscribirAlumno(Alumno alumno)
        {
            Alumnos.Add(alumno);
        }

        public void MostrarAlumnosInscriptos()
        {
            Console.WriteLine($"Alumnos inscriptos por: ${GetNombre()}");
            Alumnos.ForEach(alumno => alumno.GetNombre());
        }

        public override void MostrarFicha()
        {
            Console.WriteLine($"[Administrativo] {GetNombre()} | DNI: {Dni} | Legajo: #{Legajo}");
        }

    }

    class Alumno : Persona
    {
        private List<Pago> Pagos = [];
        protected double cuotaBase = 1000;

        public Alumno(int dni, string nombre) : base(dni, nombre) { }
        public Alumno(int dni, string nombre, Pago pago) : base(dni, nombre)
        {
            PagarCuota(pago);
        }

        public void PagarCuota(Pago pago)
        {
            Pagos.Add(pago);
        }

        public virtual double CalcularCuota()
        {
            return cuotaBase;
        }

        public override void MostrarFicha()
        {
            Console.WriteLine($"[Alumno Regular] {GetNombre()} | DNI: {Dni} | Total a abonar: ${CalcularCuota()}");
        }
    }

    sealed class AlumnoBecado(int dni, string nombre, double porcentajeBeca) : Alumno(dni, nombre)
    {
        private double PorcentajeBeca = porcentajeBeca;

        // Polimorfismo por Sobrecarga de Método por Herencia === Vuelvo a escribir el método de la super clase, para modificar la acción
        public override double CalcularCuota()
        {
            return cuotaBase * (1 - PorcentajeBeca);
        }

        public override void MostrarFicha()
        {
            Console.WriteLine($"[Alumno Becado ({PorcentajeBeca * 100}%)] {GetNombre()} | DNI: {Dni} | Total a abonar: ${CalcularCuota()}");
        }
    }

    class Pago(string fecha, double monto)
    {
        private string Fecha = fecha;

        private double Monto = monto;

        public double GetMonto()
        {
            return Monto;
        }

        public string GetFecha()
        {
            return Fecha;
        }
    }
}


