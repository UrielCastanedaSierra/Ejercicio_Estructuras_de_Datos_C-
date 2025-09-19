USE SistemaCalificaciones1;

-- ========================================
-- INSERTAR ALUMNOS (todos los campos llenos)
-- ========================================
INSERT INTO Alumno (id, tipoDocumento, nombres, apellidos, telefono, direccion, codigoCiudad, fechaNacimiento, estatura, genero, egresado, estado)
VALUES
(101, 'CC',  'Juanita',    'Guerrero',   '3001111111', 'Calle 10 #5-20', 11001, '2005-01-01', 160, 'F', 'N', TRUE),
(102, 'TI',  'Matías',     'Castañeda',  '3002222222', 'Carrera 7 #12-34', 25075, '2006-02-02', 170, 'M', 'N', TRUE),
(103, 'CC',  'Lucía',      'Ramírez',    '3003333333', 'Av. Siempre Viva 123', 25231, '2007-03-03', 158, 'F', 'N', TRUE),
(104, 'CE',  'Carlos',     'López',      '3004444444', 'Calle 45 #8-60', 11001, '2008-04-04', 172, 'M', 'N', TRUE),
(105, 'PEP', 'Sofía',      'Martínez',   '3005555555', 'Cra 15 #20-50', 25075, '2009-05-05', 165, 'F', 'N', TRUE),
(106, 'TI',  'Andrés',     'Gómez',      '3006666666', 'Cl 30 #14-22', 25231, '2010-06-06', 168, 'M', 'N', TRUE),
(107, 'CC',  'Valentina',  'Torres',     '3007777777', 'Av. Central 45', 11001, '2011-07-07', 155, 'F', 'N', TRUE),
(108, 'TI',  'Tomás',      'Vargas',     '3008888888', 'Calle 50 #25-10', 25075, '2012-08-08', 162, 'M', 'N', TRUE),
(109, 'CE',  'Camila',     'Rojas',      '3009999999', 'Cra 40 #18-05', 25231, '2013-09-09', 159, 'F', 'N', TRUE),
(110, 'CC',  'Sebastián',  'Pérez',      '3010000000', 'Cl 60 #22-30', 11001, '2014-10-10', 171, 'M', 'N', TRUE);

-- ========================================
-- INSERTAR ASIGNATURAS
-- ========================================
INSERT INTO Asignatura (codAsignatura, nombreAsignatura)
VALUES
('MAT101', 'Matemáticas'),
('PROG1',  'Programación I'),
('PROG2',  'Programación II'),
('ESTDAT', 'Estructuras de Datos'),
('REDES1', 'Redes de Comunicaciones');

-- ========================================
-- INSERTAR NOTAS DE ALUMNOS (valores fijos con un decimal)
-- ========================================

-- Alumno 101
INSERT INTO NotasAlumno VALUES (101, 'MAT101', 4.5, 3.8, 4.0, 4.7);
INSERT INTO NotasAlumno VALUES (101, 'PROG1', 3.6, 4.1, 2.9, 3.5);
INSERT INTO NotasAlumno VALUES (101, 'ESTDAT', 4.2, 3.7, 4.5, 4.0);

-- Alumno 102
INSERT INTO NotasAlumno VALUES (102, 'PROG2', 3.9, 2.8, 4.0, 3.5);
INSERT INTO NotasAlumno VALUES (102, 'REDES1', 4.1, 3.6, 3.8, 4.0);
INSERT INTO NotasAlumno VALUES (102, 'MAT101', 2.7, 3.0, 3.5, 3.2);

-- Alumno 103
INSERT INTO NotasAlumno VALUES (103, 'MAT101', 4.0, 4.3, 3.9, 4.5);
INSERT INTO NotasAlumno VALUES (103, 'PROG1', 3.2, 3.7, 4.1, 3.9);

-- Alumno 104
INSERT INTO NotasAlumno VALUES (104, 'ESTDAT', 2.9, 3.5, 3.8, 4.0);
INSERT INTO NotasAlumno VALUES (104, 'REDES1', 3.6, 3.1, 2.7, 3.4);

-- Alumno 105
INSERT INTO NotasAlumno VALUES (105, 'PROG1', 4.8, 4.5, 4.2, 4.7);

-- Alumno 106
INSERT INTO NotasAlumno VALUES (106, 'PROG2', 3.0, 2.5, 3.8, 3.3);

-- Alumno 107
INSERT INTO NotasAlumno VALUES (107, 'MAT101', 4.6, 4.0, 4.2, 4.4);
INSERT INTO NotasAlumno VALUES (107, 'PROG1', 3.8, 3.5, 4.1, 4.0);
INSERT INTO NotasAlumno VALUES (107, 'REDES1', 2.9, 3.2, 3.7, 3.5);

-- Alumno 108 → sin asignaturas

-- Alumno 109 → sin asignaturas

-- Alumno 110
INSERT INTO NotasAlumno VALUES (110, 'ESTDAT', 4.3, 4.0, 3.7, 4.5);
INSERT INTO NotasAlumno VALUES (110, 'PROG2', 3.9, 4.1, 3.5, 4.0);
INSERT INTO NotasAlumno VALUES (110, 'MAT101', 2.8, 3.2, 3.6, 3.1);
