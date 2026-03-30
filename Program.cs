using System;

namespace SistemaBancario
{

    public class ContaBancaria
    {
        public string Titular { get; }
        private string Senha { get; }
        public decimal Saldo { get; private set; }

        public ContaBancaria(string titular, string senha, decimal saldoInicial)
        {
            Titular = titular;
            Senha = senha;
            Saldo = saldoInicial;
        }

        public bool ValidarAcesso(string senhaDigitada) 
        {
            return Senha == senhaDigitada;
        }


        public bool Sacar(decimal valor)
        {
            if (valor > 0 && valor <= Saldo)
            {
                Saldo -= valor;
                return true;
            }
            return false;
        }
    }


    class Program
    {
        static void Main()
        {
            ContaBancaria minhaConta = new ContaBancaria("Leandro", "123", 2000.00m);
            bool rodando = true;

            Console.WriteLine("======= CAIXA ELETRÔNICO =======");

            while (rodando)
            {
                Console.WriteLine("\n--- LOGIN DO CLIENTE ---");
                Console.Write("Digite seu nome: ");
                string nomeInput = Console.ReadLine();

                Console.Write("Digite sua senha: ");
                string senhaInput = Console.ReadLine();

                
                if (minhaConta.Titular.Equals(nomeInput, StringComparison.OrdinalIgnoreCase) && minhaConta.ValidarAcesso(senhaInput))
                {
                    Console.WriteLine($"\nAcesso liberado! Olá, {minhaConta.Titular}.");
                    Console.WriteLine($"Saldo disponível: {minhaConta.Saldo:C2}");

                    Console.Write("Quanto você deseja sacar? ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal valorSaque))
                    {
                        if (minhaConta.Sacar(valorSaque))
                        {
                            Console.WriteLine("Saque aprovado! Retire as notas.");
                            Console.WriteLine($"Novo saldo: {minhaConta.Saldo:C2}");
                        }
                        else
                        {
                            Console.WriteLine("Erro: Saldo insuficiente ou valor inválido.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Valor inválido. Use apenas números.");
                    }
                }
                else
                {
                    Console.WriteLine("Erro: Nome ou senha incorretos.");
                }

               
                Console.Write("\nDeseja realizar outra operação? (S/N): ");
                string resposta = Console.ReadLine().ToUpper();
                
                if (resposta != "S")
                {
                    rodando = false;
                }
            }

            Console.WriteLine("\nObrigado por utilizar nossos serviços. Até logo!");
        }
    }
}
