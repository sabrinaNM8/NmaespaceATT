using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using VeiculoSenai;
using MotoSenai;
using CarroSenai;

namespace NmaespaceATT
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro  carro = new Carro();
            carro.Marca = " Toyota ";
            carro.Ano = 2000;
            carro.Preco = 1.000;
            carro.QntdPneu = 4;
            carro.Potencia = 600;
            carro.ExibirCarro();

            Moto mt = new Moto();
            mt.Marca = " Bis ";
            mt.Ano = 1999;
            mt.Preco = 7.000;
            mt.QntdPneu = 2;
            mt.Potencia = 450;
            mt.ExibirMoto();

            Veiculo vcl = new Veiculo();    


        }
    }
}
