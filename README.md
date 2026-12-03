# Events Digital Wallet (EDW)

## MDM v0.2 — Minimum Demonstrable Model

## Sobre o projeto

O Events Digital Wallet (EDW) é uma proposta de plataforma B2B para gerenciamento de carteiras digitais utilizadas em eventos.

O sistema permite que participantes utilizem um saldo em reais, associado a uma carteira identificada por QR Code, em diferentes pontos de venda de um mesmo evento.

O EDW não é uma plataforma de pagamentos. O pagamento é recebido externamente pelo operador de caixa, que registra o saldo correspondente na carteira digital.

Esta versão implementa um Modelo Demonstrável Mínimo (MDM), com foco na validação do fluxo essencial de criação e utilização de carteiras digitais.

## Funcionalidades demonstradas

- Exibição de eventos cadastrados.
- Exibição de pontos de venda e respectivos produtos.
- Associação de vendedores aos pontos de venda.
- Criação de carteiras digitais pelo operador de caixa.
- Geração de identificador QR Code para cada carteira.
- Registro de saldo inicial em reais.
- Identificação de carteiras pelo vendedor utilizando QR Code.
- Consulta de saldo durante o processo de consumo.
- Seleção de produtos e quantidades disponíveis no ponto de venda.
- Cálculo e registro do consumo.
- Débito automático do saldo da carteira.
- Bloqueio de consumo quando o saldo é insuficiente.
- Preservação do saldo quando uma operação é rejeitada.

## Fluxo demonstrável

1. O operador de caixa cria uma carteira digital e registra o saldo inicial.
2. O sistema gera um QR Code exclusivo para a carteira.
3. O primeiro vendedor identifica a carteira e registra o consumo.
4. O saldo é atualizado automaticamente.
5. Um segundo vendedor, em outro ponto de venda, identifica a mesma carteira.
6. O sistema apresenta o saldo atualizado e permite novo consumo, conforme o saldo disponível.
7. Caso o saldo seja insuficiente, o consumo é bloqueado e nenhum débito é realizado.

## Cenário de demonstração

**Evento:** Dezembro Junino

**Pontos de venda:**
- Barraca do Cachorro Quente
- Barraca de Bebidas

**Produtos:**
- Cachorro-quente — R$ 10,00
- Refrigerante — R$ 8,00
- Água — R$ 6,00
- Cerveja — R$ 8,00

**Cenário financeiro:**
- Saldo inicial: R$ 18,00
- Consumo de um cachorro-quente: R$ 10,00
- Consumo de uma cerveja: R$ 8,00
- Saldo final: R$ 0,00
- Tentativa de consumo adicional: não autorizada.

## Tecnologias utilizadas

- C#
- ASP.NET Core Razor Pages
- Entity Framework Core
- SQLite
- .NET 10
- xUnit

## Estrutura do projeto

A solução está organizada em dois projetos:

- **EDW-TP5:** aplicação web desenvolvida com ASP.NET Core Razor Pages.
- **EDW-TP5.Tests:** projeto de testes automatizados utilizando xUnit e SQLite em memória.

A aplicação contém as páginas responsáveis pela apresentação dos eventos, pontos de venda, operações de caixa e operações dos vendedores.

## Persistência de dados

O sistema utiliza SQLite para persistência dos dados, com acesso e gerenciamento realizados por meio do Entity Framework Core.

O banco de dados da aplicação está localizado em `EDW-TP5/Data/edw.db`.

As migrations do Entity Framework Core são utilizadas para estruturar e atualizar o banco de dados.

Os dados iniciais do cenário demonstrável são previamente cadastrados, incluindo evento, pontos de venda, produtos, funcionários e suas associações.

## Como executar a aplicação

### Pré-requisitos

- .NET 10 SDK
- JetBrains Rider ou outra IDE compatível com projetos .NET
- Terminal com acesso ao comando `dotnet`

### Executar pelo terminal

Na raiz do repositório, execute:

```bash
dotnet restore
dotnet build
dotnet run --project EDW-TP5/EDW-TP5.csproj
```

Após a inicialização, acesse o endereço local informado no terminal pela aplicação.

A aplicação também pode ser executada diretamente pelo JetBrains Rider, abrindo a solução `EDW-TP5.sln` e iniciando o projeto `EDW-TP5`.

## Testes automatizados

Os testes automatizados estão organizados no projeto `EDW-TP5.Tests`, utilizando xUnit.

Os testes verificam os dados iniciais, a criação de carteiras digitais e as principais regras do processo de consumo.

Entre os cenários validados estão:

- Carregamento dos dados iniciais.
- Criação de carteira com saldo válido.
- Rejeição de saldo inicial igual a zero ou negativo.
- Rejeição da criação quando o evento não existe.
- Registro de consumo com saldo suficiente.
- Atualização correta do saldo após o consumo.
- Rejeição de consumo com saldo insuficiente.
- Garantia de que operações rejeitadas não realizam débito.
- Rejeição de quantidades inválidas.
- Rejeição de produtos não associados ao ponto de venda.
- Rejeição de QR Code inexistente.

Os testes utilizam SQLite em memória, com banco isolado para cada cenário. Dessa forma, a execução dos testes não modifica o banco de dados utilizado pela aplicação.

### Executar os testes

Na raiz do repositório, execute:

```bash
dotnet test
```

## Escopo e limitações do MDM

Esta versão tem como objetivo demonstrar o fluxo essencial do Events Digital Wallet: criação de carteira digital, identificação por QR Code, utilização compartilhada do saldo entre diferentes pontos de venda e validação de saldo disponível.

Para manter o foco no Modelo Demonstrável Mínimo, algumas funcionalidades não fazem parte desta entrega:

- Cadastro e gerenciamento completo de clientes corporativos.
- Cadastro, edição e exclusão de eventos.
- Cadastro, edição e exclusão de produtos.
- Gerenciamento completo de funcionários e operadores.
- Autenticação e controle de acesso por usuário.
- Integração com meios de pagamento.
- Aplicativo ou interface própria para participantes.
- Histórico completo de operações com interface de consulta.
- Funcionalidades administrativas avançadas.

Os dados utilizados na demonstração são previamente cadastrados. A identificação do vendedor é realizada por seleção na interface, sem autenticação individual.

Essas limitações representam decisões de escopo para a validação do conceito e não impedem a demonstração do fluxo principal proposto.

O MDM não representa uma plataforma pronta para produção, mas uma implementação funcional do fluxo essencial do Events Digital Wallet.