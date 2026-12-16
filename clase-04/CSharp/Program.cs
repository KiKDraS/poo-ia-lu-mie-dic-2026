namespace CSharp
{
    /*
        Ejecución del Programa === Lugar en el que se usan/crean los Objetos
    */
    class Program
    {
        static void Main()
        {
            // Console.WriteLine("Esto es lo que dotnet run compila y ejecuta");

            Persona objPersona = new Persona(123456789, "Pepe");
            Persona objPersona1 = new(987654321, "Pepa");

            // Asigno un nombre
            // objPersona.SetNombre("Pepe");
            // objPersona1.SetNombre("Pepa");

            // Pregunto el nombre
            Console.WriteLine($"El nombre de objPersona es: {objPersona.GetNombre()}");
            Console.WriteLine($"El nombre de objPersona1 es: {objPersona1.GetNombre()}");
            // objPersona.Correr();


            Administrativo administrativo = new(123456, "Pepin", 123);
        }
    }


    /*
        Abstracciones del Programa === POO


        Paradigma de la Programación Orientada a Objetos
            -> El paradigma de programación orientada a objetos plantea que todo sistema o proceso informático puede modelarse con Objetos que se encuentren vivos en algún tipo de Ambiente y se relacionan con otros Objetos enviando y recibiendo Mensajes. Es decir, programar bajo este paradigma, implica que nuestros programas, deberán ser pensados sólo con objetos y mensajes.
            -> 4 Pilares
                -> Abstracción - Se utiliza para pensar qué capacidades debe tener una Clase
                -> Herencia - Se utiliza para no repetir código innecesario
                -> Encapsulamiento - Una Clase no debe permitir modificaciones por fuera de la misma
                    -> Modificadores de Visibilidad - Elementos que permite indicar DÓNDE se pueden usar los Atributos y Métodos que se escriben en la Clase
                        -> public - Se pueden modificar/usar en cualquier lado
                        -> private - Sólo se pueden modificar/usar dentro la Clase
                    -> Por Regla General
                        -> Atributos - private
                        -> Métodos - public    
                    -> Getters/Setters - Métodos para leer/modificar los valores almacenados en los Atributos      
                -> Polimorfismo - Un mismo Método hace cosas distintas dependiendo de la Clase
            -> Clase - Modelo sobre el que se crean los Objetos  
                -> Atributos (variables)
                    -> Responden la pregunta ¿Qué tiene?
                -> Métodos (funciones)  
                    -> Responden la pregunta ¿Qué puede hacer?
                -> Son Tipo de Dato
            -> Objeto - Instancia de una Clase
                -> new - Palabra reservada para indicar que se va a crear una instancia de clase
    */

    class Persona(int dni, string nombre)
    {

        // public void constructor()
        // {

        // }

        /*
            Atributos === Características de una Clase
        */
        private string Nombre = nombre;
        private int Dni = dni;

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

    }

    class Administrativo(int dni, string nombre, int legajo) : Persona(dni, nombre)
    {
        private int Legajo = legajo;
    }

    class Alumno(int dni, string nombre) : Persona(dni, nombre)
    {

    }
}


