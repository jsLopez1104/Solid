# Principios SOLID en C#

Ejercicio del curso de POO (UCO). Contiene una implementación en C# de cada
principio SOLID: el de Open/Closed visto en clase (ampliado con dos figuras
nuevas) y los tres restantes.

## Estructura

| Carpeta | Principio | Idea central |
|---|---|---|
| `01-OpenClosed` | **O**pen/Closed | `AreaCalculator` nunca cambia al agregar figuras nuevas (`Circle`, `Square`, `Triangulo`, y ahora `Rectangulo` y `Trapecio`); solo se crean clases nuevas que heredan de `Shape`. |
| `02-Liskov` | **L**iskov Substitution | `Pinguino` y `Aguila` heredan de `Ave` sin romper el contrato: `Pinguino` no implementa `IVolador` (no vuela), así que nunca hay un método `Volar()` mal implementado o que lance excepciones. |
| `03-InterfaceSegregation` | **I**nterface Segregation | En vez de una interfaz `ITrabajador` gigante, se separan `ITrabajable`, `IComible` e `IDurmiente`. `Robot` solo implementa lo que le aplica (`ITrabajable`), sin cargar con `Comer()`/`Dormir()`. |
| `04-DependencyInversion` | **D**ependency Inversion | `ServicioNotificacion` depende de la abstracción `INotificador`, no de `EmailNotificador` ni `SmsNotificador` directamente. La implementación se inyecta por constructor. |

Los principios **S**ingle Responsibility y **O**pen/Closed ya se habían visto
en clase; por eso solo se agregan los 3 restantes (L, I, D) más la
ampliación pedida sobre el ejercicio de Open/Closed.

## Cómo correr cada proyecto

Cada carpeta es un proyecto de consola .NET independiente:

```bash
cd 01-OpenClosed
dotnet run
```

Repetir lo mismo dentro de `02-Liskov`, `03-InterfaceSegregation` y
`04-DependencyInversion`.

Requiere el SDK de .NET 8 instalado (`dotnet --version` para comprobarlo).
