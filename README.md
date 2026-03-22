# 🛒 Calculadora de Desconto em C#

> Trabalho Prático 1 - Algoritmos e Técnicas de Programação 2026/1  

---

## 📋 Sobre o Projeto

Programa em C# que calcula o valor final de uma compra aplicando regras de desconto com base na forma de pagamento e no tipo de cliente, utilizando estruturas condicionais `if / else if`.

---

## ▶️ Como Executar

```bash
dotnet run
```

---

## 📥 Entradas

| Campo | Opções |
|-------|--------|
| Valor total da compra | Número decimal (ex: 150.00) |
| Forma de pagamento | `D` para Dinheiro / `C` para Cartão |
| Tipo de cliente | `N` para Normal / `F` para Fidelidade |

---

## 💰 Regras de Desconto

### Pagamento em Dinheiro
| Valor da Compra | Desconto |
|----------------|----------|
| Até R$ 100 | 5% |
| Acima de R$ 100 | 10% |

### Pagamento em Cartão
| Valor da Compra | Desconto |
|----------------|----------|
| Até R$ 100 | 0% |
| Entre R$ 100 e R$ 300 | 5% |
| Acima de R$ 300 | 10% |

### ➕ Regras Adicionais
- Cliente **Fidelidade** + compra acima de R$ 200 → **+5% extra**
- Cliente **Fidelidade** + pagamento em **Dinheiro** → **+2% extra**
- Desconto total **não pode ultrapassar 15%**

---

## 📤 Exemplo de Saída

```
Valor original da compra: R$250
Percentual de desconto aplicado: 15%
Valor do desconto: R$37,5
Valor final a pagar: R$212,5
```

---

## 🧠 Decisões Técnicas

### `.ToUpper()`
O C# é **case-sensitive**, ou seja, diferencia maiúsculas de minúsculas. Sem o `.ToUpper()`, se o usuário digitasse `d` minúsculo, o `if` que compara com `"D"` seria falso e nenhum desconto seria aplicado. O `.ToUpper()` converte a entrada para maiúsculo antes da comparação, garantindo que o programa funcione independente de como o usuário digitar.

### `double percentualDesconto = 0`
O C# exige que toda variável tenha um valor antes de ser usada. Como o `percentualDesconto` só recebe valor dentro dos `if`, o compilador não garante que algum `if` será executado. Inicializar com `0` garante que, mesmo em entradas inválidas, o programa não quebra.

### `Math.Round(..., 2)`
Números decimais em binário podem gerar resultados como `7,000000000000001`. O `Math.Round` arredonda para 2 casas decimais, deixando os valores monetários legíveis para o usuário.

---

## 🗂️ Estrutura do Código

```
1. Definição de variáveis
2. Entrada de dados
3. Cálculo do desconto base (Dinheiro ou Cartão)
4. Aplicação das regras adicionais (Fidelidade)
5. Limite máximo de 15%
6. Cálculo e exibição dos valores finais
```

