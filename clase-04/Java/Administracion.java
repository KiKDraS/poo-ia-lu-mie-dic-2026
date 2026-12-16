import java.util.ArrayList;
import java.util.List;

// Clase principal que coincide con el nombre del archivo Administracion.java
public class Administracion {
    public static void main(String[] args) {
        Administrativo administrativo = new Administrativo(123456, "Pepin", 123);

        Alumno alumno = new Alumno(123456789, "Juan Pérez");
        AlumnoBecado alumnoBecado = new AlumnoBecado(456123789, "María Gómez", 0.5);

        administrativo.inscribirAlumno(alumno);
        administrativo.inscribirAlumno(alumnoBecado);

        administrativo.mostrarAlumnosInscriptos();
    }
}

/*
    Abstracciones del Programa === POO => Planos del modelo
*/
abstract class Persona {
    private String nombre;
    protected int dni;

    public Persona(int dni, String nombre) {
        this.nombre = nombre;
        this.dni = dni;
    }

    public String getNombre() {
        return nombre;
    }

    public void correr() {
        System.out.print("Soy una persona corriendo");
    }

    public void correr(int velocidad) {
        System.out.printf("Soy una persona corriendo de forma: %d", velocidad);
    }

    public abstract void mostrarFicha();
}

class Administrativo extends Persona {
    private int legajo;
    private List<Alumno> alumnos = new ArrayList<>();

    public Administrativo(int dni, String nombre, int legajo) {
        super(dni, nombre);
        this.legajo = legajo;
    }

    public void inscribirAlumno(Alumno alumno) {
        alumnos.add(alumno);
    }

    public void mostrarAlumnosInscriptos() {
        System.out.println("Alumnos inscriptos por: " + getNombre());
        // Nota: En el código original de C# solo se llamaba a GetNombre() sin imprimirlo.
        // Aquí se mantiene la misma lógica (y se añade un comentario por si deseas imprimirlos).
        alumnos.forEach(alumno -> {
            alumno.getNombre(); 
            // Si quieres ver los nombres en consola, descomenta la siguiente línea:
            // alumno.mostrarFicha();
        });
    }

    @Override
    public void mostrarFicha() {
        System.out.printf("[Administrativo] %s | DNI: %d | Legajo: #%d%n", getNombre(), dni, legajo);
    }
}

class Alumno extends Persona {
    private List<Pago> pagos = new ArrayList<>();
    protected double cuotaBase = 1000;

    public Alumno(int dni, String nombre) {
        super(dni, nombre);
    }

    public Alumno(int dni, String nombre, Pago pago) {
        super(dni, nombre);
        pagarCuota(pago);
    }

    public void pagarCuota(Pago pago) {
        pagos.add(pago);
    }

    public double calcularCuota() {
        return cuotaBase;
    }

    @Override
    public void mostrarFicha() {
        System.out.printf("[Alumno Regular] %s | DNI: %d | Total a abonar: $%.2f%n", getNombre(), dni, calcularCuota());
    }
}

// 'final' en Java equivale a 'sealed' en C# (impide que otras clases hereden de ella)
final class AlumnoBecado extends Alumno {
    private double porcentajeBeca;

    public AlumnoBecado(int dni, String nombre, double porcentajeBeca) {
        super(dni, nombre);
        this.porcentajeBeca = porcentajeBeca;
    }

    @Override
    public double calcularCuota() {
        return cuotaBase * (1 - porcentajeBeca);
    }

    @Override
    public void mostrarFicha() {
        System.out.printf("[Alumno Becado (%.0f%%)] %s | DNI: %d | Total a abonar: $%.2f%n", 
            porcentajeBeca * 100, getNombre(), dni, calcularCuota());
    }
}

class Pago {
    private String fecha;
    private double monto;

    public Pago(String fecha, double monto) {
        this.fecha = fecha;
        this.monto = monto;
    }

    public double getMonto() {
        return monto;
    }

    public String getFecha() {
        return fecha;
    }
}