using RaciocinioAutomatico.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaciocinioAutomatico
{
    public class HillClimbingEstocasticoUnicoSucessor : HillClimbing
    {
        private Random r = new Random();
        private int maxLoops; //maxLoopsTentandoEncontrarSucessor

        public HillClimbingEstocasticoUnicoSucessor(IProblema problema, int maxLoops = 30) : base(problema)
        {
            algoritmoName = "Hill Climbing Estocastico 1 sucessor";
            this.maxLoops = maxLoops;
        }

        //Override escolha aleatoria, escolhe o primeiro sucessor que tiver maior valor que o atual
        public override double[] EscolherSucessor( Func<double[], double> avaliador, double valorEstadoAtual) // IComparer<double[]> comparador
        {
            //fica a dar loop até encontrar um sucessor escolhido ou chegar no maximo numero de procuras
            //fase estocastica com um sucessor random
            for (int i = 0; i < maxLoops; i++) 
            {
                double[] sucessorEscolhido = problema.randomSucessor(estado);
                if(sucessorEscolhido == null)
                {
                    return null; //gerador de sucessores não conseguio gerar nada
                }
                else if (avaliador.Invoke(sucessorEscolhido) - valorEstadoAtual > 0) //se o valor for maior é o novo sucessor escolhido
                {
                    return sucessorEscolhido;
                }
            }

            //fase Exastiva (hillClimber estocastico) caso os randons não encontrarem um estado melhor
            var sucessores = problema.sucessores(estado);

            List<double[]> sucessoresEscolhidos = new List<double[]>();
            double valorDoEscolhido = valorEstadoAtual;

            foreach (double[] sucessor in sucessores) //verifica todos os sucessores
            {
                if (avaliador.Invoke(sucessor) - valorDoEscolhido > 0) //se o valor for maior é um sucessor escolhido
                {
                    sucessoresEscolhidos.Add(sucessor);
                }
            }

            //escolha de um sucessor estocastico exastivo
            if (sucessoresEscolhidos.Count > 0) //se existirem sucessores escolhidos, escolhe aleatoriamente entre eles
            {
                return sucessoresEscolhidos[r.Next(0, sucessoresEscolhidos.Count)]; //sucessor aleatorio
            }
            else
            {
                return null;
            }

        }
    }
}
