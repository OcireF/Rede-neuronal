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
            for (int i = 0; i < maxLoops; i++) 
            {
                double[] sucessorEscolhido = problema.randomSucessor(estado);
                if(sucessorEscolhido == null)
                {
                    return null;
                }
                if (avaliador.Invoke(sucessorEscolhido) - valorEstadoAtual > 0) //se o valor for maior é o novo sucessor escolhido
                {
                    return sucessorEscolhido;
                }
            }
            return null;
        }
    }
}
