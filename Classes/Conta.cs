using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Projeto_banco
{
    // Classe Conta
    public class Conta
    {
        private tipoConta TipoConta {get; set;}

        private double Saldo {get; set;}

        private double Credito {get; set;}

        private string Nome {get; set;}

        //Método Construtor
        public Conta(tipoConta tipoConta, double saldo, double  credito, string nome)//recebe esses parâmetros
        {
            this.TipoConta = tipoConta;
            this.Saldo = saldo;
            this.Credito = credito;
            this.Nome = nome;
        }

        //Método Sacar
        public bool Sacar(double valorSaque)
        {
            if(this.Saldo - valorSaque < this.Credito * -1)
            {
                Console.WriteLine("Saldo insuficiente!");
                return false;
            }
            this.Saldo -= valorSaque;
            Console.WriteLine("O saldo atual da conta de {0} é {1}", this.Nome, this.Saldo);
            return true;
        }

        //Método Depositar
        public void Depositar(double valorDeposito)
        {
            this.Saldo += valorDeposito;
            Console.WriteLine("Saldo atual da conta de {0} é {1}", this.Nome, this.Saldo);
        }

        //Método Transferir

        public void Transferir(double valorTransferencia, Conta contaDestino)
        {
            if(this.Sacar(valorTransferencia))
            {
                contaDestino.Depositar(valorTransferencia);
            }
        }

         //Sobrescreve o método ToString para exibir as informações da conta

        public override string ToString()
        {
            string retorno = "";
            retorno += "TipoConta: " + this.TipoConta + " | ";
            retorno += "Nome" + this.Nome + " | ";
            retorno += "Saldo" + this.Saldo + " | ";
            retorno += "Crédito" + this.Credito;
            return retorno;
        }
    }
}