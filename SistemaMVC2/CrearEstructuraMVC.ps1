# CrearEstructuraMVC.ps1
# Script para generar una estructura básica de MVC en C#    
# con opciones para proyectos de consola o ASP.NET.
# Autor: ChatGPT
# Fecha: 2024-06-10
# Versión: 1.0
# Uso: .\CrearEstructuraMVC.ps1 -NombreClase <"NombreDeLaClase">  (opcional, por defecto "Alumno"   )
# Uso: .\CrearEstructuraMVC.ps1 -NombreClase "Alumno"

param (
    [string]$NombreClase = "Alumno"
)

function Crear-Carpeta {
    param ([string]$Ruta)
    if (-not (Test-Path $Ruta)) {
        New-Item -ItemType Directory -Path $Ruta | Out-Null
    }
}

function Crear-Archivo {
    param (
        [string]$Ruta,
        [string[]]$Contenido
    )
    if (-not (Test-Path $Ruta)) {
        Set-Content -Path $Ruta -Value $Contenido
    } else {
        Write-Host "⚠️ Archivo ya existe: $Ruta"
    }
}

# Detectar nombre del proyecto desde la carpeta actual
$nombreProyecto = Split-Path -Leaf (Get-Location)

# Pregunta al usuario
$esAspNet = Read-Host "¿Deseas generar estructura para ASP.NET? (S/N)"
$esAspNet = $esAspNet.ToUpper()

# Crear carpetas comunes
Crear-Carpeta "Models"
Crear-Carpeta "Controllers"
Crear-Carpeta "Views"

# Crear Modelo
$contenidoModelo = @(
    "using System;",
    "",
    "namespace $nombreProyecto.Models",
    "{",
    "    public class $NombreClase",
    "    {",
    "        public int Id { get; set; }",
    "        public string Nombre { get; set; }",
    "        public double Nota { get; set; }",
    "    }",
    "}"
)
Crear-Archivo "Models\$NombreClase.cs" $contenidoModelo

# Crear Controlador
$contenidoControlador = @(
    "using System.Collections.Generic;",
    "using $nombreProyecto.Models;",
    "",
    "namespace $nombreProyecto.Controllers",
    "{",
    "    public class ${NombreClase}Controller",
    "    {",
    "        private List<$NombreClase> alumnos = new List<$NombreClase>();",
    "",
    "        public List<$NombreClase> ObtenerAlumnos()",
    "        {",
    "            return alumnos;",
    "        }",
    "    }",
    "}"
)
Crear-Archivo "Controllers\${NombreClase}Controller.cs" $contenidoControlador

# Crear Vista según tipo de proyecto
if ($esAspNet -eq "S") {
    Crear-Carpeta "Views\$NombreClase"

    $contenidoVistaAsp = @(
        "@model List<$nombreProyecto.Models.$NombreClase>",
        "",
        "<h2>Listado de $NombreClase</h2>",
        "<ul>",
        "    @foreach (var item in Model)",
        "    {",
        "        <li>@item.Nombre - @item.Nota</li>",
        "    }",
        "</ul>"
    )
    Crear-Archivo "Views\$NombreClase\Index.cshtml" $contenidoVistaAsp
    Write-Host "`n✅ Vista ASP.NET generada en Views\$NombreClase\Index.cshtml"
}
else {
    $contenidoMenuView = @(
        "using System;",
        "using System.Collections.Generic;",
        "",
        "namespace $nombreProyecto.Views",
        "{",
        "    public class MenuView",
        "    {",
        "        public void MostrarMenu()",
        "        {",
        "            Console.WriteLine(\"=== Menú Principal ===\");",
        "            Console.WriteLine(\"1. Registrar alumno\");",
        "            Console.WriteLine(\"2. Mostrar alumnos\");",
        "            Console.WriteLine(\"3. Salir\");",
        "        }",
        "    }",
        "}"
    )
    Crear-Archivo "Views\MenuView.cs" $contenidoMenuView
    Write-Host "`n✅ Vista de consola generada en Views\MenuView.cs"
}

Write-Host "`n🎯 Estructura MVC generada exitosamente para '$NombreClase' en el proyecto '$nombreProyecto'."

# ------------------------ Registro en log.txt
# 🕒 Obtener fecha y hora actual
$fechaActual = Get-Date -Format "yyyy-MM-dd HH:mm:ss"

# 📝 Construir contenido del log
$estructura = if ($esAspNet -eq "S") { "ASP.NET (Index.cshtml)" } else { "Consola (MenuView.cs)" }

$archivosGenerados = if ($esAspNet -eq "S") {
    "Models\$NombreClase.cs", "Controllers\${NombreClase}Controller.cs", "Views\$NombreClase\Index.cshtml"
} else {
    "Models\$NombreClase.cs", "Controllers\${NombreClase}Controller.cs", "Views\MenuView.cs"
}

$contenidoLog = @(
    "=== Registro de ejecución ===",
    "Proyecto: $nombreProyecto",
    "Fecha: $fechaActual",
    "Clase generada: $NombreClase",
    "Estructura: $estructura",
    "Archivos creados:",
    ($archivosGenerados | ForEach-Object { "  - $_" }),
    ""
)

# 📂 Guardar en log.txt
Add-Content -Path "log.txt" -Value $contenidoLog
Write-Host "`n🗂️ Registro guardado en log.txt"
