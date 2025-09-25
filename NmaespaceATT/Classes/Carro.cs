using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NmaespaceATT;

using VeiculoSenai;

namespace CarroSenai
{
    public class Carro : Veiculo 
    {
        public int Ano;
        public string Marca;
        public double Preco;

        public void ExibirCarro()
        {
            Console.WriteLine($" Carro - Marca: {Marca} // Ano: {Ano} // Preço: {Preco} ");
            ExibirVeiculo();
        }
    }
}
