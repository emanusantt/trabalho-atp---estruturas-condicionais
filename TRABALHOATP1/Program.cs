//definir variáveis
double valorTotal, valorDesconto, valorFinal;
string formaPagamento, tipoCliente;
double percentualDesconto = 0; //colocado valor inicial de 0, pois caso não tenha valor inicial pode ser que nenhum if seja executado

//entrada de Dados
Console.Write("Informe o valor total da compra: R$ ");
valorTotal = double.Parse (Console.ReadLine());
Console.Write("Qual vai ser a forma de pagamento? Dinheiro ou Cartão? (D para dinheiro ou C para cartão): ");
//to.Upper adicionado para se caso o usário coloque uma letra minúscula o resultado ainda saia normalmente
formaPagamento = (Console.ReadLine() .ToUpper());
Console.Write("Tipo de cliente? (N para normal ou F para fidelidade): ");
tipoCliente = (Console.ReadLine() .ToUpper());


//percentual de desconto aplicado caso ==dinheiro
if (formaPagamento == "D" && valorTotal <=100)
	{
		percentualDesconto = 0.05;
	}
else if (formaPagamento == "D" && valorTotal >100)
    {
        percentualDesconto = 0.10;
    }


//percentual de desconto aplicado caso ==cartao
if (formaPagamento == "C" && valorTotal <=100)
	{
		percentualDesconto = 0.00;
	}
else if (formaPagamento == "C" && valorTotal > 100 && valorTotal <= 300)
    {
        percentualDesconto = 0.05;
    }
else if (formaPagamento == "C" && valorTotal > 300)
    {
        percentualDesconto = 0.10;
    }


//cliente fidelidade
if (tipoCliente == "F" && valorTotal > 200)
    {
        percentualDesconto =  percentualDesconto + 0.05;
    }

//se o cliente for fidelidade e pagar em dinheiro: ganha mais 2% de desconto extra (acumulativo);
 if (tipoCliente == "F" && formaPagamento == "D")
    {
        percentualDesconto = percentualDesconto + 0.02;
    }    

// se ultrapassar o limite máximo de desconto
if (percentualDesconto >0.15)
    {
        percentualDesconto = 0.15;
    }

// valores finais
// math.round adicionado para arredondar o percentual de desconto acumulativo em 2 casas decimais apenas
valorDesconto = Math.Round(valorTotal * percentualDesconto, 2);
valorFinal = Math.Round(valorTotal - valorDesconto, 2);

Console.WriteLine("Valor original da compra: R$" + valorTotal);

//math.round adicionado para arredondar o percentual de desconto
Console.WriteLine("Percentual de desconto aplicado: " + Math.Round(percentualDesconto * 100, 2) + "%");  

Console.WriteLine("Valor do desconto: R$"  + valorDesconto);  

Console.WriteLine("Valor final a ser pago: R$"  + valorFinal);  