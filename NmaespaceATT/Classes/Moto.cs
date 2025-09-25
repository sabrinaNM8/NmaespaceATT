using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using CarroSenai;
using VeiculoSenai;

namespace MotoSenai
{
    internal class Moto : Veiculo
    {
        public int Ano;
        public string Marca;
        public double Preco;
        public Carro carro;

        public void ExibirMoto()
        {
            Console.WriteLine($" Moto- Marca; {Marca}, Ano: {Ano}, Preço: {Preco} ");
            ExibirVeiculo();
            carro.ExibirCarro();
        }
    }
}
