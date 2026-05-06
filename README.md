# Projeto Banco — API

## 1. Identificação

| Nome | RM |
|------|----|
| Carlos Henrique Alves | RM558003 |
| João Hoffmann | RM550763 |
| Maurício Alves | RM556214 |

## 2. Produto bancário escolhido e justificativa

**Produtos implementados (trio):** Empréstimo Pessoal + Máquina de Cartão

- **Empréstimo Pessoal:** o sistema calcula a taxa de juros mensal com base no score de crédito informado (0–1000). Score alto resulta em taxa menor, incentivando bom histórico financeiro. Score abaixo de 200 reprova automaticamente a contratação.
- **Máquina de Cartão:** a taxa MDR (Merchant Discount Rate) é variável conforme o volume mensal estimado de vendas. Maior volume = menor taxa, refletindo negociação por escala.

**Regra de negócio extra (trio):** Score de crédito determina a faixa de taxa de juros do empréstimo:

| Score | Taxa Mensal |
|-------|-------------|
| >= 800 | 0,89% a.m. |
| >= 600 | 1,49% a.m. |
| >= 400 | 2,49% a.m. |
| >= 200 | 3,99% a.m. |
| < 200  | Reprovado  |

**Taxa MDR por volume:**

| Volume Mensal | Taxa MDR |
|---------------|----------|
| >= R$ 100.000 | 1,49% |
| >= R$ 30.000  | 1,99% |
| >= R$ 10.000  | 2,49% |
| < R$ 10.000   | 2,99% |

## 3. Stack

| Camada | Tecnologia |
|--------|-----------|
| Runtime | .NET 8.0 |
| API | ASP.NET Core Web API |
| ORM | Entity Framework Core 8 |
| Banco | Oracle (oracle.fiap.com.br:1521/ORCL) |

## 4. Diagrama de Classes

![Diagrama de Classes](docs/diagrama-classes.puml)

> O arquivo `.puml` está em `docs/diagrama-classes.puml`. Abrir com PlantUML para renderizar.

## 5. Como executar

```bash
# Restaurar dependências
cd ProjetoBanco.API
dotnet restore

# Aplicar migrations
dotnet-ef database update

# Rodar a API
dotnet run --urls "http://localhost:5000"

# Swagger disponível em:
# http://localhost:5000/swagger
```

## 6. Endpoints disponíveis

### Agências

#### POST /api/agencias
Cadastra uma nova agência.

**Request:**
```json
{
  "nome": "Agencia Centro",
  "numero": "0001",
  "cidade": "Sao Paulo"
}
```
**Response 201:**
```json
{
  "id": 1,
  "nome": "Agencia Centro",
  "numero": "0001",
  "cidade": "Sao Paulo"
}
```

#### GET /api/agencias/{id}
Busca agência por ID. Retorna `404` se não encontrada.

---

### Clientes

#### POST /api/clientes/pf
Cadastra pessoa física.

**Request:**
```json
{
  "nome": "Carlos Silva",
  "email": "carlos@email.com",
  "telefone": "11999990001",
  "agenciaId": 1,
  "cpf": "12345678901",
  "dataNascimento": "1990-05-10"
}
```
**Response 201:**
```json
{
  "id": 1,
  "tipo": "PF",
  "nome": "Carlos Silva",
  "email": "carlos@email.com",
  "telefone": "11999990001",
  "agenciaId": 1,
  "cpf": "12345678901",
  "dataNascimento": "1990-05-10T00:00:00",
  "cnpj": null,
  "razaoSocial": null
}
```
- `409 Conflict` se CPF já cadastrado
- `404 Not Found` se agência não existe

#### POST /api/clientes/pj
Cadastra pessoa jurídica.

**Request:**
```json
{
  "nome": "Tech Corp",
  "email": "contato@techcorp.com",
  "telefone": "1130000001",
  "agenciaId": 1,
  "cnpj": "12345678000199",
  "razaoSocial": "Tech Corp Ltda"
}
```
**Response 201:** (igual ao PF, com `tipo: "PJ"`, `cnpj` e `razaoSocial` preenchidos)

- `409 Conflict` se CNPJ já cadastrado
- `404 Not Found` se agência não existe

#### GET /api/clientes/{id}
Busca cliente por ID. Retorna `404` se não encontrado.

---

### Contratações

#### POST /api/contratacoes
Solicita uma contratação. O processamento é síncrono — status retorna imediatamente como `Aprovada` ou `Reprovada`.

**Request — Empréstimo:**
```json
{
  "clienteId": 1,
  "produtoId": 1,
  "scoreCreditoInformado": 750,
  "valorSolicitado": 10000,
  "prazoMeses": 24
}
```
**Response 201 — Aprovado:**
```json
{
  "id": 1,
  "clienteId": 1,
  "produtoId": 1,
  "status": "Aprovada",
  "dataSolicitacao": "2026-05-06T01:06:09Z",
  "dataProcessamento": "2026-05-06T01:06:09Z",
  "observacao": "Emprestimo aprovado. Taxa: 1.49% a.m. Score: 750.",
  "taxaJurosAplicada": 1.49,
  "taxaMdrAplicada": null
}
```

**Request — Máquina de Cartão:**
```json
{
  "clienteId": 2,
  "produtoId": 2,
  "volumeMensalEstimado": 50000
}
```
**Response 201 — Aprovado:**
```json
{
  "id": 3,
  "clienteId": 2,
  "produtoId": 2,
  "status": "Aprovada",
  "dataSolicitacao": "2026-05-06T01:06:09Z",
  "dataProcessamento": "2026-05-06T01:06:09Z",
  "observacao": "Maquina de cartao aprovada. Taxa MDR: 1.99%. Volume estimado: 50000,00.",
  "taxaJurosAplicada": null,
  "taxaMdrAplicada": 1.99
}
```

- `404 Not Found` se cliente ou produto não existir

#### GET /api/contratacoes/{id}
Consulta status de uma contratação.

---

### Produtos (auxiliar)

#### POST /api/produtos/seed
Popula os produtos padrão (Emprestimo, MaquinaDeCartao, ReceberSalario). Chamar apenas uma vez.

#### GET /api/produtos
Lista todos os produtos cadastrados.

## 7. Como executar os testes

Este projeto não possui testes unitários (escopo individual ajustado).

## 8. Print do painel RabbitMQ

Não utilizado neste projeto (processamento síncrono).

## 9. Print do Swagger

Acesse `http://localhost:5000/swagger` após executar a API para ver todos os endpoints documentados.
