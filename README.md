# ProjetoCalculadora

[![CI](https://github.com/Fonsecax/ProjetoCalculadora/actions/workflows/ci.yml/badge.svg)](https://github.com/Fonsecax/ProjetoCalculadora/actions/workflows/ci.yml)

Calculadora de linha de comando em C#/.NET 8, com operações básicas, histórico das últimas operações e testes unitários com xUnit.

## Funcionalidades

- Soma, subtração, multiplicação e divisão de inteiros.
- Histórico com as três últimas operações.
- Tratamento de divisão por zero.
- Dois modos de uso: argumentos de linha de comando e modo interativo.

## Estrutura

```text
ProjetoCalculadora/
├── Calculadora/
│   ├── Program.cs              # CLI (argumentos + modo interativo)
│   └── Services/CalculadoraImp.cs  # Regras de cálculo e histórico
├── CalculadoraTests/
│   └── CalculadoraTests.cs     # Testes unitários (xUnit)
└── ProjetoCalculadora.sln
```

## Como rodar

Pré-requisito: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
dotnet run --project Calculadora -- 2 + 3
# 5

dotnet run --project Calculadora
# modo interativo
```

No modo interativo, digite operações no formato `2 + 3` (operadores aceitos: `+`, `-`, `*`, `/`) ou `sair`.

## Testes

```bash
dotnet test
```

Os testes cobrem as quatro operações, divisão por zero e o limite do histórico.

## CI

O workflow em `.github/workflows/ci.yml` roda `dotnet restore`, `dotnet build` e `dotnet test` a cada push na `main` e em pull requests.
