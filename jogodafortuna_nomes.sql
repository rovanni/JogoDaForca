-- Criação do banco de dados com configuração explícita para MariaDB
CREATE DATABASE IF NOT EXISTS `jogodafortuna`
  CHARACTER SET utf8mb4
  COLLATE utf8mb4_unicode_ci;

USE `jogodafortuna`;

-- Criação da tabela
CREATE TABLE IF NOT EXISTS `palavras` (
  `id` INT(11) NOT NULL AUTO_INCREMENT,
  `palavra` VARCHAR(50) NOT NULL,
  PRIMARY KEY (`id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Inserção de nomes comuns no Brasil (apenas primeiro nome)
INSERT INTO `palavras` (`palavra`) VALUES
('MARIA'),
('JOÃO'),
('PEDRO'),
('ANA'),
('LUIZA'),
('GABRIEL'),
('FERNANDA'),
('RAFAEL'),
('JULIANA'),
('BRUNO'),
('CAROLINA'),
('DANIEL'),
('ISABELA'),
('LUCAS'),
('MARIANA'),
('THIAGO'),
('PATRÍCIA'),
('GUSTAVO'),
('AMANDA'),
('FELIPE'),
('RENATA'),
('LEONARDO'),
('VITÓRIA'),
('MATEUS'),
('CLARA'),
('NICOLAS'),
('HELENA'),
('ARTHUR'),
('LAURA'),
('ENZO');
