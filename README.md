# Centro Logístico

Aplicación de consola en C# para gestionar vehículos de transporte y demostrar 17 bloques de programación orientada a objetos. Proyecto educativo adaptado del ejercicio de zoológico suministrado como referencia. Requiere el SDK de .NET 8 (o un SDK compatible y runtime .NET 8). No usa paquetes externos.

## Ejecutar

En la carpeta que contiene `CentroLogistico.csproj`:

```bash
dotnet build
dotnet run
```

## Menú

1. Registrar vehículo: código único, tipo, capacidad en kg, zona y prioridad.
2. Listar flota.
3. Buscar por código.
4. Ordenar por capacidad con burbuja, sin cambiar el orden original.
5. Cotizar transporte: tarifa base RD$/kg, normal, express +25% o corporativa -10%. Tarifas ficticias de práctica.
6. Exportar XML y verificar su lectura.
7. Demostración de los 17 conceptos con datos separados.
8. Salir.

La flota admite 50 vehículos. `flota.json` se crea al iniciar y se actualiza al registrar; al volver a ejecutar se reconstruyen los objetos. Si no se puede leer, el sistema se detiene para no sobrescribir el archivo. XML es una exportación y demostración de lectura, no una fuente de carga de la flota. Los archivos `demo-flota.*` no alteran la flota. Los datos locales están excluidos del repositorio mediante `.gitignore`.

## Archivos y conceptos

- `Vehiculos.cs`: clases, referencias, sobrecarga, constructores, herencia, polimorfismo, `abstract`, `protected`, `sealed`, `new`, estáticos, interfaces explícitas, enums, structs y finalizador didáctico.
- `Flota.cs` y `Flota.Consultas.cs`: clase parcial, arreglos, búsqueda, ordenamiento burbuja, DTO, persistencia JSON/XML y genéricos.
- `Patrones.cs`: Factory Method, Abstract Factory, Singleton, Builder, Adapter, Composite, Facade, MVC, Strategy, delegados. Ilustra separación de responsabilidades, abierto/cerrado y dependencia de abstracciones de SOLID; no pretende demostrar exhaustivamente SOLID.
- `Program.cs`: menú, validaciones, uso de los conceptos y demostración de los 17 bloques del ejercicio de referencia.

## Prueba manual sugerida

Registrar CAM-001 (camión, 3500 kg, zona nacional, prioridad alta), y MOT-001 (motocicleta, 40 kg, zona urbana, prioridad baja). Listar, buscar CAM-001, ordenar y comprobar que MOT-001 sale primero. Cotizar 10 kg a RD$50/kg con tarifa express: RD$625. Exportar XML: debe leer dos registros. Salir, volver a ejecutar y comprobar que los dos registros se conservan. Ejecutar opción 7 para explicar cada concepto. El finalizador depende del recolector de basura; la llamada a GC es solo educativa.

## Defensa oral

La clase abstracta Vehiculo reúne datos comunes de los tipos de transporte. Las clases hijas implementan Tipo y pueden redefinir Desplazar. La clase parcial Flota almacena objetos en un arreglo y separa consultas del almacenamiento. Para conservar información se serializa un arreglo de DTO con el tipo de vehículo y se reconstruye cada objeto al iniciar. Los patrones ilustran cómo separar la creación, coordinación y cálculo de tarifas.

El proyecto se revisó estáticamente; ejecutar `dotnet build` y las pruebas anteriores en la computadora antes de entregar.
