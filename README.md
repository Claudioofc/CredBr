# Desafio Técnico CredBr - Integração de Sistemas Fiscais

## Descrição

Solução desenvolvida para leitura, validação e persistência de notas fiscais de serviços (NFS-e) em formato XML.

## Como Testar

### Pré-requisitos

- .NET 8.0 SDK instalado
- SQL Server LocalDB instalado
- Visual Studio 2022 ou VS Code

### 1. Executar a Aplicação


A aplicação iniciará em: `https://localhost:5001` (ou porta similar)

---

### 2. Testar no Swagger

#### 2.1. Processar XMLs

1. Acesse: `https://localhost:5001/swagger`
2. Encontre: `POST /api/Processamento/processar-xmls`
3. Clique em **"Try it out"** → **Execute**

**Resultado esperado:**
```json
{
  "mensagem": "Processamento concluído com sucesso",
  "quantidadeProcessada": 2
}
```

#### 2.2. Ver Notas via API

1. No Swagger, encontre: `GET /notas`
2. Clique em **"Try it out"** → **Execute**

**Resultado esperado:**
```json
[
  {
    "id": 1,
    "numero": "67890",
    "cnpjPrestador": "22345678000177",
    "cnpjTomador": "88765432000166",
    "dataEmissao": "2023-12-05T00:00:00",
    "descricaoServico": "Serviços de manutençao de sistemas",
    "valorTotal": 2400.00,
    "dataCadastro": "2024-12-19T..."
  },
  {
    "id": 2,
    "numero": "34567",
    "cnpjPrestador": "33456789000155",
    "cnpjTomador": "77654321000144",
    "dataEmissao": "2024-01-15T00:00:00",
    "descricaoServico": "Desenvolvimento de aplicaçao web",
    "valorTotal": 5900.00,
    "dataCadastro": "2024-12-19T..."
  }
]
```

---

### 3. Testar no Banco de Dados

#### 3.1. Via Visual Studio (Recomendado)

1. **View** → **SQL Server Object Explorer**
2. Expanda: `(localdb)\mssqllocaldb` → `Databases` → `CredBrDesafio` → `Tables`
3. Clique direito em `dbo.NotasFiscais` → **View Data**

**Resultado esperado:**
```
Id | Numero | CnpjPrestador    | CnpjTomador      | DataEmissao | DescricaoServico                    | ValorTotal
1  | 67890  | 22345678000177   | 88765432000166   | 2023-12-05  | Serviços de manutençao de sistemas  | 2400.00
2  | 34567  | 33456789000155   | 77654321000144   | 2024-01-15  | Desenvolvimento de aplicaçao web     | 5900.00
```

#### 3.2. Via Query SQL

No SQL Server Management Studio ou Visual Studio:

```sql
SELECT * FROM NotasFiscais
```

---

## ✅ Checklist de Validação

- [ ] Aplicação executando sem erros
- [ ] Swagger acessível
- [ ] `POST /api/Processamento/processar-xmls` processa 2 XMLs
- [ ] `GET /notas` retorna 2 notas completas
- [ ] Banco de dados criado automaticamente
- [ ] Tabela `NotasFiscais` com 2 registros
- [ ] Todos os campos preenchidos corretamente
- [ ] Valores corretos: 2400.00 e 5900.00

---

## Estrutura do Projeto

```
CredBr.Desafio/
├── Controllers/          # Endpoints da API
├── Data/                 # DbContext e configurações
├── Models/               # Entidades e DTOs
│   └── DTOs/
├── Services/             # Lógica de negócio
├── Validators/           # Validações reutilizáveis
├── Xml/                  # Arquivos XML de exemplo
└── Program.cs            # Configuração da aplicação
```

---

## Endpoints da API

- **GET /notas** - Retorna todas as notas fiscais
- **GET /notasfiscais/{id}** - Retorna uma nota específica
- **POST /api/Processamento/processar-xmls** - Processa XMLs do diretório

---

## Tecnologias

- .NET 8.0
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Swagger/OpenAPI

---

## Notas Importantes

- O banco de dados é criado automaticamente na primeira execução
- Os arquivos XML estão na pasta `Xml/`
- A aplicação trata erros de forma resiliente
- Validações incluem CNPJ, campos obrigatórios, valores e datas

