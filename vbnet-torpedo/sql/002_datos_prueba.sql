/* ============================================================================
   Torpedo VB.NET - Datos de prueba (idempotente)
   ----------------------------------------------------------------------------
   Se puede ejecutar varias veces: borra y vuelve a cargar.
   Los IDs son explicitos (1..14) para que el resultado sea reproducible.
   Las fechas son relativas a GETDATE(), asi la grilla siempre tiene datos
   recientes para demostrar los filtros por rango.
   ============================================================================ */

USE TorpedoVB;
GO

DELETE FROM dbo.Cliente;
DELETE FROM dbo.Estado;
GO

INSERT INTO dbo.Estado (IdEstado, Codigo, Descripcion) VALUES
    (1, 'VIG', 'Vigente'),
    (2, 'SUS', 'Suspendido'),
    (3, 'BLO', 'Bloqueado');
GO

SET IDENTITY_INSERT dbo.Cliente ON;

INSERT INTO dbo.Cliente
    (IdCliente, Rut, Nombre, Email, Telefono, IdEstado, FechaIngreso, MontoCredito, Activo)
VALUES
    (1,  '11.111.111-1', 'Ana Maria Perez Soto',      'ana.perez@correo.cl',      '+56 9 1111 1111', 1, DATEADD(DAY, -120, CAST(GETDATE() AS DATE)), 1500000.00, 1),
    (2,  '12.222.222-2', 'Bruno Diaz Contreras',      'bruno.diaz@correo.cl',     '+56 9 2222 2222', 1, DATEADD(DAY, -110, CAST(GETDATE() AS DATE)),  980000.00, 1),
    (3,  '13.333.333-3', 'Carla Fuentes Rojas',       'carla.fuentes@correo.cl',  '+56 9 3333 3333', 2, DATEADD(DAY,  -95, CAST(GETDATE() AS DATE)),  450000.00, 0),
    (4,  '14.444.444-4', 'Diego Gonzalez Lara',       'diego.gonzalez@correo.cl', '+56 9 4444 4444', 1, DATEADD(DAY,  -80, CAST(GETDATE() AS DATE)), 2300000.00, 1),
    (5,  '15.555.555-5', 'Elena Herrera Munoz',       'elena.herrera@correo.cl',  '+56 9 5555 5555', 3, DATEADD(DAY,  -60, CAST(GETDATE() AS DATE)),  320000.00, 0),
    (6,  '16.666.666-6', 'Felipe Ibarra Vega',        'felipe.ibarra@correo.cl',  '+56 9 6666 6666', 1, DATEADD(DAY,  -45, CAST(GETDATE() AS DATE)), 1750000.00, 1),
    (7,  '17.777.777-7', 'Gabriela Jara Morales',     'gabriela.jara@correo.cl',  '+56 9 7777 7777', 2, DATEADD(DAY,  -30, CAST(GETDATE() AS DATE)),  640000.00, 1),
    (8,  '18.888.888-8', 'Hector Lagos Nunez',        'hector.lagos@correo.cl',   '+56 9 8888 8888', 1, DATEADD(DAY,  -20, CAST(GETDATE() AS DATE)), 3100000.00, 1),
    (9,  '19.999.999-9', 'Isidora Mena Ortiz',        'isidora.mena@correo.cl',   '+56 9 9999 9999', 3, DATEADD(DAY,  -12, CAST(GETDATE() AS DATE)),  275000.00, 0),
    (10, '20.101.010-0', 'Joaquin Navarrete Pino',    'joaquin.nav@correo.cl',    '+56 9 1010 1010', 1, DATEADD(DAY,   -7, CAST(GETDATE() AS DATE)), 1250000.00, 1),
    (11, '21.202.020-1', 'Karen Olivares Quiroz',     'karen.olivares@correo.cl', '+56 9 2020 2020', 2, DATEADD(DAY,   -3, CAST(GETDATE() AS DATE)),  510000.00, 1),
    (12, '22.303.030-2', 'Luis Paredes Salas',        'luis.paredes@correo.cl',   '+56 9 3030 3030', 1, CAST(GETDATE() AS DATE),                    4200000.00, 1),
    (13, '23.404.040-3', 'Monica Rivas Torres',       'monica.rivas@correo.cl',   NULL,              1, DATEADD(DAY,   -1, CAST(GETDATE() AS DATE)),  890000.00, 1),
    (14, '24.505.050-4', 'Nicolas Sepulveda Aguirre', NULL,                       '+56 9 5050 5050', 3, DATEADD(DAY, -200, CAST(GETDATE() AS DATE)),  150000.00, 0);

SET IDENTITY_INSERT dbo.Cliente OFF;
GO

/* Deja el contador listo para que el proximo INSERT reciba el ID 15. */
DBCC CHECKIDENT ('dbo.Cliente', RESEED, 14) WITH NO_INFOMSGS;
GO
