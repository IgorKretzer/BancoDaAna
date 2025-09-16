# BankMore - Sistema Bancário

Sistema bancário desenvolvido em .NET 8 com arquitetura de microsserviços para operações de conta corrente, transferências e aplicação automática de tarifas.

## Como funciona

O sistema tem três APIs que trabalham juntas:

- Conta Corrente (porta 5001): Gerencia contas, login e movimentações
- Transferência (porta 5002): Processa transferências entre contas
- Tarifas (porta 5003): Aplica tarifas automaticamente via eventos

## Estrutura do projeto

```
BankMore/
 src/
    API/                    # APIs dos microsserviços
    Domain/                 # Regras de negócio
    Infrastructure/         # Acesso a dados
    BankMore.Shared/        # Classes compartilhadas
tests/                      # Testes
SQL/                        # Scripts do banco
 docker-compose.yml         # Para subir tudo
```

## Tecnologias

.NET 8, Dapper, SQLite, JWT, MediatR, Kafka, Docker, xUnit

## Como executar

Com Docker (recomendado)
```bash
docker-compose up --build
```

Local
```bash
cd src/API/ContaCorrente
ASPNETCORE_URLS=http://localhost:5001 dotnet run

cd src/API/Transferencia
ASPNETCORE_URLS=http://localhost:5002 dotnet run

cd src/API/Tarifas
ASPNETCORE_URLS=http://localhost:5003 dotnet run
```

## Principais endpoints

Conta Corrente (5001)
- POST /api/ContaCorrente/cadastrar - Criar conta
- POST /api/ContaCorrente/login - Fazer login
- GET /api/ContaCorrente/saldo - Ver saldo
- POST /api/ContaCorrente/movimentar - Depositar/sacar

Transferência (5002)
- POST /api/Transferencia/efetuar - Transferir dinheiro

Tarifas (5003)
- GET /api/Tarifas/consultar - Ver tarifas aplicadas

## Exemplo de uso

1. Cadastre uma conta:
```bash
curl -X POST http://localhost:5001/api/ContaCorrente/cadastrar \
  -H "Content-Type: application/json" \
  -d '{"cpf": "12345678901", "nome": "João Silva", "senha": "123456"}'
```

2. Faça login:
```bash
curl -X POST http://localhost:5001/api/ContaCorrente/login \
  -H "Content-Type: application/json" \
  -d '{"identificacao": "12345678901", "senha": "123456"}'
```

3. Consulte o saldo (use o token retornado):
```bash
curl -X GET http://localhost:5001/api/ContaCorrente/saldo \
  -H "Authorization: Bearer SEU_TOKEN"
```

## Documentação

Cada API tem Swagger disponível:
- Conta Corrente: http://localhost:5001/swagger
- Transferência: http://localhost:5002/swagger
- Tarifas: http://localhost:5003/swagger

## Testes

```bash
dotnet test
```

## O que foi implementado

Cadastro e autenticação de contas
Movimentações (depósito/saque)
Transferências entre contas
Aplicação automática de tarifas via Kafka
Sistema de idempotência
Validação de CPF
JWT para autenticação
Arquitetura DDD com CQRS

## Scripts do banco

Os scripts SQL estão na pasta SQL/ e criam as tabelas necessárias para o funcionamento do sistema.