-- Base de datos: `inventariobodega`

CREATE TABLE `productos` (
  `Id` int(11) NOT NULL,
  `Nombre` varchar(256) NOT NULL,
  `Descripcion` varchar(256) NOT NULL,
  `Cantidad` int(11) NOT NULL,
  `Precio` decimal(12,2) NOT NULL,
  `Categoria` varchar(256) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

INSERT INTO `productos` (`Id`, `Nombre`, `Descripcion`, `Cantidad`, `Precio`, `Categoria`) VALUES
(1, 'Iphone 17 Pro Max', 'Celular de alta gama 2025', 1, 1220.00, 'Electrónicos'),
(2, 'Iphone 17 Pro', 'Celular de alta gama 2025', 1, 1100.00, 'Electrónicos'),
(3, 'Samsung Galaxy S25', 'Celular de alta gama 2025', 1, 1400.00, 'Electrónicos'),
(4, 'Iphone 16 Pro Max', 'Celular de alta gama 2024', 1, 950.00, 'Electrónicos'),
(5, 'Iphone 16 Pro', 'Celular de alta gama 2024', 1, 1000.00, 'Electrónicos'),
(6, 'Samsung Galaxy S24', 'Celular de alta gama 2024', 1, 1000.00, 'Electrónicos'),
(7, 'Lapiz', 'Lapiz bic caja con 24', 1, 80.00, 'Utiles'),
(8, 'Pluma', 'Pluma bic punta fina caja 12', 1, 60.00, 'Utiles');

CREATE TABLE `usuarios` (
  `Id` int(11) NOT NULL,
  `Nombre` varchar(100) NOT NULL,
  `Email` varchar(150) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `Rol` varchar(50) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

INSERT INTO `usuarios` (`Id`, `Nombre`, `Email`, `PasswordHash`, `Rol`) VALUES
(1, 'Administrador', 'admin@bodega.com', '$2a$11$WeP3COhVo9xRytXVps8EheD4lhh47p1Ny/u3VWA/x/ZGnA71le3p2', 'Admin');

ALTER TABLE `productos`
  ADD PRIMARY KEY (`Id`);

ALTER TABLE `usuarios`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `Email` (`Email`);

ALTER TABLE `productos`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=9;

ALTER TABLE `usuarios`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;
COMMIT;
