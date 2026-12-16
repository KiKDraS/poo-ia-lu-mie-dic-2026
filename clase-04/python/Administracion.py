from abc import ABC, abstractmethod
from typing import List, Optional, final


# ==============================================================================
# Abstracciones del Programa === POO => Planos del modelo
# ==============================================================================

class Persona(ABC):
    def __init__(self, dni: int, nombre: str):
        # En Python, el doble guion bajo (__) simula 'private' (name mangling)
        # y un guion bajo (_) indica por convención que es 'protected'.
        self.__nombre: str = nombre
        self._dni: int = dni

    def get_nombre(self) -> str:
        return self.__nombre

    # Python no soporta sobrecarga de métodos tradicional (mismo nombre, distintos parámetros).
    # Se resuelve usando un parámetro opcional con valor por defecto (None).
    def correr(self, velocidad: Optional[int] = None) -> None:
        if velocidad is None:
            print("Soy una persona corriendo", end="")
        else:
            print(f"Soy una persona corriendo de forma: {velocidad}", end="")

    @abstractmethod
    def mostrar_ficha(self) -> None:
        pass


class Pago:
    def __init__(self, fecha: str, monto: float):
        self.__fecha: str = fecha
        self.__monto: float = monto

    def get_monto(self) -> float:
        return self.__monto

    def get_fecha(self) -> str:
        return self.__fecha


class Alumno(Persona):
    # Al igual que con los métodos, la sobrecarga de constructores en Python
    # se maneja mediante parámetros opcionales en __init__.
    def __init__(self, dni: int, nombre: str, pago: Optional[Pago] = None):
        super().__init__(dni, nombre)
        self.__pagos: List[Pago] = []
        self._cuota_base: float = 1000.0
        
        if pago is not None:
            self.pagar_cuota(pago)

    def pagar_cuota(self, pago: Pago) -> None:
        self.__pagos.append(pago)

    def calcular_cuota(self) -> float:
        return self._cuota_base

    def mostrar_ficha(self) -> None:
        print(f"[Alumno Regular] {self.get_nombre()} | DNI: {self._dni} | Total a abonar: ${self.calcular_cuota():.2f}")


# @final indica a los analizadores de código que esta clase no debe ser heredada (equivale a 'sealed')
@final
class AlumnoBecado(Alumno):
    def __init__(self, dni: int, nombre: str, porcentaje_beca: float):
        super().__init__(dni, nombre)
        self.__porcentaje_beca: float = porcentaje_beca

    def calcular_cuota(self) -> float:
        return self._cuota_base * (1 - self.__porcentaje_beca)

    def mostrar_ficha(self) -> None:
        print(
            f"[Alumno Becado ({self.__porcentaje_beca * 100:.0f}%)] "
            f"{self.get_nombre()} | DNI: {self._dni} | Total a abonar: ${self.calcular_cuota():.2f}"
        )


class Administrativo(Persona):
    def __init__(self, dni: int, nombre: str, legajo: int):
        super().__init__(dni, nombre)
        self.__legajo: int = legajo
        self.__alumnos: List[Alumno] = []

    def inscribir_alumno(self, alumno: Alumno) -> None:
        self.__alumnos.append(alumno)

    def mostrar_alumnos_inscriptos(self) -> None:
        print(f"Alumnos inscriptos por: {self.get_nombre()}")
        for alumno in self.__alumnos:
            alumno.get_nombre()
            # Si deseas imprimir los datos de cada alumno en consola, descomenta la siguiente línea:
            # alumno.mostrar_ficha()

    def mostrar_ficha(self) -> None:
        print(f"[Administrativo] {self.get_nombre()} | DNI: {self._dni} | Legajo: #{self.__legajo}")


# ==============================================================================
# Ejecución del Programa === Punto de entrada equivalente a Main()
# ==============================================================================

if __name__ == "__main__":
    administrativo = Administrativo(123456, "Pepin", 123)

    alumno = Alumno(123456789, "Juan Pérez")
    alumno_becado = AlumnoBecado(456123789, "María Gómez", 0.5)

    administrativo.inscribir_alumno(alumno)
    administrativo.inscribir_alumno(alumno_becado)

    administrativo.mostrar_alumnos_inscriptos()