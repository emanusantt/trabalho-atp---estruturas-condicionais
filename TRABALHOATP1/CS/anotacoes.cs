/*
## Calcule o valor final de uma compra aplicando regras de desconto, utilizando estruturas condicionais. 

# variáveis
double valorTotal;
string formaPagamento, tipoCliente;

# entradas
a) valor total da compra;
b) forma de pagamento (“D” para dinheiro ou “C” para cartão);
c) tipo de cliente (“N” para cliente normal ou “F” para cliente fidelidade).	

# descontos (if, else if, else)

a) se a forma do pagamento for dinheiro:

  a.a) até R$ 100,00: 5% de desconto;
  a.b) acima de R$ 100: 10% de desconto.

b)  se a forma de pagamento for cartão:

 b.a) até R$ 100: sem desconto;
 b.b) compra entre R$ 100 e R$ 300: 5% de desconto;
 b.c) acima de R$ 300: 10% de desconto.


## regras adicionais

a) benefício adicional (tipo de cliente):

 a.a) cliente fidelidade (F) recebe 5% de desconto adicional, se a compra for acima de R$ 200;
 a.b) cliente normal (N) não recebe desconto adicional;
 b) se o cliente for fidelidade e pagar em dinheiro: ganha mais 2% de desconto extra (acumulativo);
 c) limite m´aximo de desconto: o desconto total n˜ao pode ultrapassar 15%


## o programa deve exibir:
a) valor original da compra;
b) percentual de desconto aplicado;
c) valor do desconto;
d) valor final a pagar.


### códigos adicionais que usei e o porquê
. toUpper:
foi usado pois caso o usuário colocasse a letra de forma minúscula, o programa não iria rodar, por conta
do c# trabalhar com sensibilidade a maiúsculas e minúsculas, que no caso é case-sensitive. basicamente garante que o
programa funcione independente de como o usuário digitar.

. double percentualDesconto = 0:
porque se não colocasse esse valor inicial o C# não iria rodar o programa, caso o usuário colocasse valores nulos. 
o c# trabalha com a pior hipótese sempre.

. math.round:
para arredondar o percentual de desconto acumulativo, pois quando adicionei 0.05 + 0.02 ele me trouxe um valor final 
certo, mas ficou com muitas casas decimais, sendo assim, limitei as casas decimais para o usuário compreender de uma
forma mais clara.
