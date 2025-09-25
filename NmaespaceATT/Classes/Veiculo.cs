using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VeiculoSenai
{
    public class Veiculo
    {
        public int QntdPneu;
        public int Potencia;

        public void ExibirVeiculo()
        {
            Console.WriteLine($" quantos pneus tem: {QntdPneu}, Potencia: {Potencia} ");
        }
    }
}
