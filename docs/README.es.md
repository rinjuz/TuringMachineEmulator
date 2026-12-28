[English](../README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · **Español** · [Português](README.pt.md) · [简体中文](README.zh.md) · [日本語](README.ja.md)

# Simulador de máquina de Turing

Aplicación para Windows desarrollada con C#, WinUI 3 y .NET 10. Sigue el cabezal por una cinta que crece en ambas direcciones. Observa la transición activa y retrocede un paso para ver qué cambió.

![Sumar uno · Oscuro](screenshots/es-increment.png)

## Primer programa

1. Ejecuta `TuringMachineEmulator.exe` desde la carpeta de publicación o compila el proyecto siguiendo las instrucciones de abajo.
2. Elige **Ejemplos** → **Sumar uno**. La cinta se abre en el paso 0 y el estado q0. Pulsa **Reiniciar** para ver la entrada original `1011`.
3. Pulsa **Paso** o **Iniciar**. El cabezal busca el extremo derecho y propaga el acarreo hacia la izquierda. El resultado `1100` equivale a 12. **Atrás** restaura la cinta, la posición del cabezal y el estado anteriores.

El control de velocidad permite de 0,5 a 32 transiciones por segundo. Pulsa **+** para abrir otra máquina con su propia cinta, reglas, velocidad e historial. Las demás pestañas siguen en segundo plano.

## Ejemplos

Cada ejemplo incluye una cinta en UTF-8 y un programa de transiciones editable.

| Ejemplo | Entrada | Resultado | Archivos |
| --- | --- | --- | --- |
| Sumar uno | `1011` | `1100` | [Cinta](../Examples/01-Increment.txt) · [Reglas](../Examples/01-Increment.tm) |
| Invertir bits | `01101` | `10010` | [Cinta](../Examples/02-Invert.txt) · [Reglas](../Examples/02-Invert.tm) |
| Suma unaria | `111+11` | `11111` | [Cinta](../Examples/03-Unary.txt) · [Reglas](../Examples/03-Unary.tm) |
| Bit adicional | `111` | `1000` | [Cinta](../Examples/04-Overflow.txt) · [Reglas](../Examples/04-Overflow.tm) |
| Contador binario | `00000000` | `11111111` | [Cinta](../Examples/05-Counter.txt) · [Reglas](../Examples/05-Counter.tm) |

Añade los archivos .txt y .tm del mismo nombre a Examples y reinicia la aplicación. En un archivo [.titles](../Examples/01-Increment.titles) del mismo nombre puedes incluir un título por línea (es=Mi ejemplo). Pulsa **?** junto al engranaje para abrir la ayuda en otra ventana.

La tabla omite las celdas vacías de los extremos. El contador recorre los 256 valores de un byte y se detiene en `FF` sin volver a cero. Lee cada valor en `add0` y el último en `HALT`. Un incremento puede requerir varias transiciones.

![Contador binario · FF · Claro](screenshots/es-counter.png)

## Programa tu propia máquina

Crea dos archivos con el mismo nombre base en una carpeta. Usa **Abrir cinta…** para seleccionar el archivo `.txt`. Si falta el `.tm` correspondiente, se mantiene el programa de la pestaña.

### Archivo de cinta

Guarda las tres celdas `101` en `flip.txt`.

```text
1
0
1
```

Cada línea contiene un símbolo Unicode. Una línea vacía o `_` representa una celda vacía. Los espacios en blanco y `#` están reservados. El cabezal empieza en la celda 0 y la cinta crece en ambos sentidos.

### Archivo de transiciones

Guarda este programa en `flip.tm`. Convierte `101` en `010`.

```text
q0 0 1 R q0    # Cambiar cero por uno
q0 1 0 R q0    # Cambiar uno por cero
q0 _ _ S HALT  # Detenerse en la primera celda vacía
```

Cada regla tiene cinco campos separados por espacios que indican el estado actual, el símbolo leído, el símbolo que se escribe, el movimiento y el estado siguiente. Puedes añadir comentarios con `#`. La máquina empieza en `q0` y termina en `HALT`. Escribir `_` borra la celda. `L` mueve el cabezal a la izquierda, `R` a la derecha y `S` lo mantiene en su sitio.

Solo se admite una regla por combinación de estado y símbolo. Si falta, la máquina se detiene y explica el motivo. Usa **Abrir .tm** para cargar un programa o **Editar** para cambiar las reglas. Al aplicar los cambios se reinicia la cinta y se borra el historial.

## Guardar el resultado

Los ejemplos originales se conservan. En modo **En memoria**, usa **Guardar como…** antes de cerrar la pestaña. En modo **En archivo**, la copia se actualiza tras cada paso, retroceso o reinicio. Su ruta aparece en la pestaña.

**Guardar como…** exporta solo la cinta desde la celda registrada más a la izquierda. El archivo no incluye el programa, la posición del cabezal ni el historial.

## Configuración

Pulsa el engranaje junto al título y elige **Idioma**. La opción predeterminada **Idioma de Windows** sigue a Windows y usa inglés si el idioma no está disponible. La selección se guarda y se aplica a todas las pestañas sin reiniciar las máquinas. Las ocho traducciones están en [Locales](../Locales).

En **Tema** puedes elegir **Tema de Windows**, **Claro** u **Oscuro**. El modo automático sigue los cambios de Windows. La selección manual se conserva al volver a abrir la aplicación.

## Compilar y ejecutar

En Windows, instala un SDK compatible con .NET 10, el SDK de Windows para 10.0.26100.0 y las herramientas de WinUI. Abre [TuringMachineEmulator.slnx](../TuringMachineEmulator.slnx) en Visual Studio, selecciona **x64** y ejecuta el proyecto.

Para publicar una versión autónoma x64, ejecuta estos comandos de PowerShell en la carpeta del proyecto.

```powershell
dotnet publish .\TuringMachineEmulator.csproj -c Release -p:Platform=x64 -p:PublishProfile=FolderProfile --self-contained true -o .\Publish
.\Publish\TuringMachineEmulator.exe
```

Distribuye la carpeta `Publish` completa con sus bibliotecas, recursos y ejemplos.

### Ejecutar las pruebas

```powershell
dotnet run --project .\Checks\Checks.csproj
```

Las pruebas cubren los ejemplos, la función de deshacer, la exportación, las máquinas independientes, las reglas incorrectas, la selección de idioma y los comentarios traducidos.
