CREATE DATABASE Chapter
GO

USE Chapter
GO

CREATE TABLE Livros (
    Id INT PRIMARY KEY IDENTITY,
    Titulo VARCHAR(150) NOT NULL,
    QuantidadePaginas INT,
    Disponivel BIT
)
GO

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
VALUES ('Titulo A', 120, 1)
GO

INSERT INTO Livros (Titulo, QuantidadePaginas, Disponivel)
VALUES ('Titulo B', 220, 0)
GO

SELECT Id, Titulo, QuantidadePaginas, Disponivel FROM Livros
GO

-- A coluna Senha guarda o HASH da senha (PBKDF2), nunca o texto puro.
-- A coluna Tipo define o perfil de acesso: 'Administrador' ou 'Comum'.
CREATE TABLE Usuarios (
    Id INT PRIMARY KEY IDENTITY,
    Email VARCHAR(255) NOT NULL UNIQUE,
    Senha VARCHAR(120) NOT NULL,
    Tipo VARCHAR(20) NOT NULL DEFAULT 'Comum'
)
GO

-- Usuário administrador de teste:  email@sp.br  /  senha: Admin@123
INSERT INTO Usuarios (Email, Senha, Tipo)
VALUES ('email@sp.br', 'AQIDBAUGBwgJCgsMDQ4PEO4EA2jWw9kyfU7/1N8/qDjsPm8lwkabzqFeRG4zK3Nc', 'Administrador')
GO

SELECT Id, Email, Tipo FROM Usuarios
GO
