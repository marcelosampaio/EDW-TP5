# Events Digital Wallet (EDW)

## MDM v0.1 — Minimum Demonstrable Model

O Events Digital Wallet (EDW) é uma proposta de plataforma B2B para gerenciamento de carteiras digitais utilizadas em eventos.

O sistema permite que participantes utilizem um saldo em reais, associado a uma carteira identificada por QR Code, em diferentes pontos de venda de um mesmo evento.

O EDW não é uma plataforma de pagamentos. O pagamento é recebido externamente pelo operador de caixa, que registra o saldo correspondente na carteira digital.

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

## Fluxo demonstrável

1. O operador de caixa cria uma carteira digital e registra o saldo inicial.
2. O sistema gera um QR Code exclusivo para a carteira.
3. O primeiro vendedor identifica a carteira e registra o consumo.
4. O saldo é atualizado automaticamente.
5. Um segundo vendedor, em outro ponto de venda, identifica a mesma carteira.
6. O sistema apresenta o saldo atualizado e permite novo consumo, conforme o saldo disponível.
7. Caso o saldo seja insuficiente, o consumo é bloqueado e nenhum débito é realizado.

## Cenário de demonstração

Evento: Dezembro Junino

Pontos de venda:
- Barraca do Cachorro Quente
- Barraca de Bebidas

Produtos:
- Cachorro-quente — R$ 10,00
- Refrigerante — R$ 8,00
- Água — R$ 6,00
- Cerveja — R$ 8,00

Cenário financeiro:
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

## Persistência de dados

O sistema utiliza SQLite para persistência dos dados, com acesso e gerenciamento realizados por meio do Entity Framework Core.

## Escopo do MDM

Esta versão tem como objetivo demonstrar o fluxo essencial do Events Digital Wallet: criação de carteira digital, identificação por QR Code, utilização compartilhada do saldo entre diferentes pontos de venda e validação de saldo disponível.

Trata-se de um modelo demonstrável para validação do conceito, não de uma plataforma pronta para produção.
