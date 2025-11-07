# API de Produtos
Uma api construida apenas para o teste do meli, onde voce pode criar, listar, atualizar e até mesmo deletar produtos

- **Api construida .NET 8.0**

## Como voce pode executar

### Pré-requisitos
- .NET 8.0 SDK instalado

### Seguir os passos

1. **baixe o projeto**
2. **Navegue até a pasta do projeto:**
3. **Restaure as dependências:**
4. **Execute a aplicação:**


## Endpoint dispnivel na api

GET: `/api/products/{id}`
GET: `/api/products`
GET: `/api/products/category/{categoryId}`
POST: `/api/products`
PUT: `/api/products/{id}`
DELETE:`/api/products/{id}`

## os id são gerados como GUID, portanto na hora de buscar precisa usar os id que estao no arquivo produto.json

## o controller e apenas inserir produtos e não categorias ou vendedores


