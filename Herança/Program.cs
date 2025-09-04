using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herança
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro carro = new Carro { QtdPorta = 4, Volante = true, QtdVidro = 4, AnoFrab = 2023, Comb = "Gasolina", Preco = 400000, Cor = "Black", Modelo = "Supra", Marca = "*****" };
            carro.Exibir();
        }
        public class Veiculo
        {
            public int QtdRoda;
            public double PtcMotor;

            public void Funcao()
            {
                Console.WriteLine("O veiculo pode se mover"); 
            }
        }
        public class Carro
        {
            public int QtdPorta;
            public bool Volante;
            public int QtdVidro;
            public int AnoFrab;
            public string Comb;
            public double Preco;
            public string Cor;
            public string Modelo;
            public string Marca;

            public void Acelerar()
            {
                Console.WriteLine("O veiculo pode acelerar");
            }
            public void Fear()
            {
                Console.WriteLine("O veiculo pode friar");
            }
            public void Exibir()
            {
                Console.WriteLine($"Carro\nQuantidade de Porta:{QtdPorta}\nVolante:{Volante}\nQuantidade de Vidros:{QtdVidro}\nAno de Fabricação:{AnoFrab}\nTipo da Combustivel:{Comb}Preço:{Preco}\nCor:{Cor}\nModelo:{Modelo}\nMarca:{Marca}");
            }
        }
    }
}
