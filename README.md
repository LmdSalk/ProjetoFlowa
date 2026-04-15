# Desafio Técnico Flowa

## Visão geral

Este projeto implementa duas aplicações em C# que se comunicam usando o protocolo FIX 4.4 com QuickFIX/n:

- **OrderGenerator**: aplicação com backend em ASP.NET Core e frontend em React para criação de ordens.
- **OrderAccumulator**: aplicação console em C# responsável por receber as ordens via FIX 4.4 e calcular a exposição financeira por símbolo.

O objetivo foi seguir o enunciado da forma mais simples possível, sem incrementos além do que foi pedido.

---

## Funcionalidades entregues

### OrderGenerator

Disponibiliza uma página web com formulário para criação de uma nova ordem (`NewOrderSingle`) com os seguintes campos:

- **Símbolo**: `PETR4`, `VALE3` ou `VIIA4`
- **Lado**: `Compra` ou `Venda`
- **Quantidade**: inteiro positivo menor que `100000`
- **Preço**: decimal positivo, múltiplo de `0,01` e menor que `1000`

Ao enviar o formulário:

1. o frontend chama a API HTTP do `OrderGenerator.Api`
2. a API valida os dados
3. a API monta uma mensagem FIX `NewOrderSingle`
4. a ordem é enviada ao `OrderAccumulator`
5. o `OrderAccumulator` processa a ordem e responde via FIX
6. a resposta é devolvida para a tela e exibida ao usuário

### OrderAccumulator

Recebe ordens via FIX 4.4 e calcula a exposição financeira por símbolo usando a fórmula do enunciado:

**Exposição financeira = somatório de (preço x quantidade) das compras - somatório de (preço x quantidade) das vendas**

---

## Tecnologias utilizadas

### Backend

- .NET 8
- ASP.NET Core Web API
- QuickFIX/n
- QuickFIXn.FIX44
- Swashbuckle.AspNetCore

### Frontend

- React
- Vite
- JavaScript
- CSS

---

## Estrutura da solução

```text
DesafioFlowa/
  src/
    OrderAccumulator/
    OrderGenerator.Api/
    ordergenerator-web/
```

### Estrutura do OrderAccumulator

```text
OrderAccumulator/
├── Config/
│   └── quickfix.acceptor.cfg
├── Fix/
│   └── OrderAccumulatorFixApp.cs
├── Models/
│   └── ExposureStore.cs
└── Program.cs
```

### Estrutura do OrderGenerator.Api

```text
OrderGenerator.Api/
├── Config/
│   └── quickfix.initiator.cfg
├── Controllers/
│   └── OrdersController.cs
├── Dtos/
│   ├── CreateOrderRequest.cs
│   └── CreateOrderResponse.cs
├── Fix/
│   ├── FixSessionManager.cs
│   └── OrderGeneratorFixApp.cs
├── Services/
│   └── OrderService.cs
└── Program.cs
```

### Estrutura do frontend React

```text
ordergenerator-web/
└── src/
    ├── App.jsx
    ├── index.css
    └── main.jsx
```

---

## Como rodar a aplicação

## Pré-requisitos

Antes de executar a solução, garanta que você possui instalado:

- **Visual Studio 2022** com suporte a .NET
- **.NET 8 SDK**
- **Node.js**
- **npm**

---

## 1. Restaurar dependências do backend

Abra a solução no Visual Studio e restaure os pacotes NuGet.

Pacotes esperados nos projetos C#:

### OrderAccumulator

- `QuickFixn.Core`
- `QuickFixn.FIX44`

### OrderGenerator.Api

- `QuickFixn.Core`
- `QuickFixn.FIX44`
- `Swashbuckle.AspNetCore`

---

## 2. Restaurar dependências do frontend

No terminal, entre na pasta do frontend:

```bash
cd src/ordergenerator-web
npm install
```

---

## 3. Conferir os arquivos de configuração FIX

### `OrderAccumulator/Config/quickfix.acceptor.cfg`

Esse arquivo deve configurar o lado servidor FIX, com `acceptor`, porta `5001` e `UseDataDictionary=N`.

### `OrderGenerator.Api/Config/quickfix.initiator.cfg`

Esse arquivo deve configurar o lado cliente FIX, com `initiator`, host `127.0.0.1`, porta `5001` e `UseDataDictionary=N`.

---

## 4. Rodar backend e accumulator

A aplicação precisa subir nesta ordem lógica:

1. `OrderAccumulator`
2. `OrderGenerator.Api`
3. `ordergenerator-web`

No Visual Studio, a forma mais prática é configurar a solução para iniciar múltiplos projetos:

- `OrderAccumulator` = **Start**
- `OrderGenerator.Api` = **Start**

Depois rode a solução com:

```text
Ctrl + F5
```

### Resultado esperado

#### No console do `OrderAccumulator`

Deve aparecer algo parecido com:

```text
Iniciando OrderAccumulator...
[OnCreate] Sessão criada: FIX.4.4:ORDERACCUMULATOR->ORDERGENERATOR
OrderAccumulator em execução.
Aguardando conexão FIX na porta 5001...
[OnLogon] Logon realizado: FIX.4.4:ORDERACCUMULATOR->ORDERGENERATOR
```

#### No console do `OrderGenerator.Api`

Deve aparecer algo parecido com:

```text
[OnCreate] Sessão criada: FIX.4.4:ORDERGENERATOR->ORDERACCUMULATOR
[OnLogon] Logon realizado: FIX.4.4:ORDERGENERATOR->ORDERACCUMULATOR
Now listening on: https://localhost:7213
Now listening on: http://localhost:5024
```

Isso confirma que a sessão FIX está ativa entre as duas aplicações.

---

## 5. Rodar o frontend React

No terminal, dentro da pasta do frontend:

```bash
cd src/ordergenerator-web
npm run dev
```

O Vite exibirá uma URL local, por exemplo:

```text
http://localhost:5173/
```

Abra essa URL no navegador.

---

## 6. Testar a aplicação pela interface web

Na tela do React:

1. escolha o símbolo
2. escolha compra ou venda
3. informe a quantidade
4. informe o preço
5. clique em **Enviar Ordem**

### Exemplo de teste

- Símbolo: `PETR4`
- Lado: `Compra`
- Quantidade: `10`
- Preço: `20.50`

### Resultado esperado

A tela deve exibir a resposta da requisição, incluindo:

- sucesso
- mensagem
- `ClOrdId`
- símbolo
- lado
- quantidade
- preço

---

## 7. Testar a API pelo Swagger

A API também pode ser testada diretamente pelo Swagger.

Use uma das URLs exibidas no console do `OrderGenerator.Api`, por exemplo:

```text
http://localhost:5024/swagger
```

Teste o endpoint:

```text
POST /api/orders
```

Com um body como este:

```json
{
  "symbol": "PETR4",
  "side": "Compra",
  "quantity": 10,
  "price": 20.50
}
```

---

## Validações implementadas

As validações seguem o enunciado:

### Símbolo

Aceita apenas:

- `PETR4`
- `VALE3`
- `VIIA4`

### Lado

Aceita apenas:

- `Compra`
- `Venda`

### Quantidade

- deve ser inteira
- deve ser positiva
- deve ser menor que `100000`

### Preço

- deve ser positivo
- deve ser menor que `1000`
- deve ser múltiplo de `0,01`

As validações estão no backend e o frontend possui restrições HTML básicas para melhorar a experiência do usuário.

---

## Fórmula da exposição financeira

O `OrderAccumulator` calcula a exposição por símbolo conforme o enunciado:

- ordens de **compra** aumentam a exposição
- ordens de **venda** diminuem a exposição

Exemplo:

- compra de `10` unidades de `PETR4` a `20,50` = `+205,00`
- venda de `5` unidades de `PETR4` a `20,50` = `-102,50`
- exposição final = `102,50`

---

## Fluxo da ordem

```text
Usuário preenche formulário React
-> React envia HTTP POST para OrderGenerator.Api
-> OrderGenerator.Api valida os dados
-> OrderGenerator.Api monta um NewOrderSingle FIX 4.4
-> OrderGenerator.Api envia a mensagem ao OrderAccumulator
-> OrderAccumulator recebe a ordem
-> OrderAccumulator calcula a exposição financeira
-> OrderAccumulator responde com ExecutionReport
-> OrderGenerator.Api devolve JSON ao frontend
-> React exibe o resultado na tela
```

---

## Decisões de implementação

As principais decisões adotadas para manter a solução simples e fiel ao enunciado foram:

- uso de **React** no frontend, por preferência do usuário
- uso de **ASP.NET Core Web API** no backend do OrderGenerator
- uso de **QuickFIX/n** para FIX 4.4
- `OrderAccumulator` implementado como **FIX Acceptor**
- `OrderGenerator.Api` implementado como **FIX Initiator**
- armazenamento da exposição **em memória**, sem banco de dados
- ausência de autenticação, filas, persistência ou recursos extras
- frontend concentrado em um único componente principal para simplicidade
- URL da API configurada diretamente no frontend para reduzir complexidade
- `UseDataDictionary=N` para simplificar a configuração local do QuickFIX/n

---

## Possíveis problemas e conferências rápidas

## A API não conecta ao FIX

Verifique:

- se o `OrderAccumulator` está rodando
- se a porta `5001` está configurada nos dois `.cfg`
- se `SenderCompID` e `TargetCompID` estão invertidos corretamente entre os projetos

## O frontend não consegue chamar a API

Verifique:

- se o `OrderGenerator.Api` está rodando
- se a porta usada no `fetch` do React está correta
- se o CORS está habilitado no `Program.cs` da API

## Erro de validação ao enviar a ordem

Confira se os dados obedecem às regras de:

- símbolo
- lado
- quantidade
- preço

---

## Encerramento

A solução foi implementada para atender exatamente ao enunciado, priorizando simplicidade, clareza e execução local fácil.

