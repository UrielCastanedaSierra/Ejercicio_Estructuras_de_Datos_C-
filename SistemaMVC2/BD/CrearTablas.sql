-- Crear la base de datos
CREATE DATABASE SistemaCalificaciones1;
USE SistemaCalificaciones1;

-- Tabla de Alumnos
CREATE TABLE Alumno (
    id INT PRIMARY KEY,
    tipoDocumento VARCHAR(5) NOT NULL,
    nombres VARCHAR(40) NOT NULL,
    apellidos VARCHAR(40) NOT NULL,
    telefono VARCHAR(20),
    direccion VARCHAR(60),
    codigoCiudad INT,
    fechaNacimiento DATE NOT NULL,
    estatura  SMALLINT,
    genero CHAR(1) CHECK (genero IN ('M','F')),   -- M: Masculino, F: Femenino
    egresado CHAR(1) CHECK (egresado IN ('S','N')), -- S: Sí, N: No
    estado BOOLEAN NOT NULL DEFAULT TRUE
);

-- Tabla de Asignaturas
CREATE TABLE Asignatura (
    codAsignatura VARCHAR(6) PRIMARY KEY,
    nombreAsignatura VARCHAR(50) NOT NULL
);

-- Tabla de Notas de los Alumnos
CREATE TABLE NotasAlumno (
    id INT NOT NULL,
    codAsignatura VARCHAR(6) NOT NULL,
    nota1 FLOAT CHECK (nota1 BETWEEN 0 AND 5),
    nota2 FLOAT CHECK (nota2 BETWEEN 0 AND 5),
    nota3 FLOAT CHECK (nota3 BETWEEN 0 AND 5),
    nota4 FLOAT CHECK (nota4 BETWEEN 0 AND 5),
    PRIMARY KEY (id, codAsignatura), -- Llave compuesta
    FOREIGN KEY (id) REFERENCES Alumno(id) ON DELETE CASCADE ON UPDATE CASCADE,
    FOREIGN KEY (codAsignatura) REFERENCES Asignatura(codAsignatura) ON DELETE CASCADE ON UPDATE CASCADE
);
