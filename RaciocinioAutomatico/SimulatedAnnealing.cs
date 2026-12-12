using RaciocinioAutomatico.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaciocinioAutomatico
{
    public class SimulatedAnnealing : IAlgoritmoHill
    {
        private double[] estadoAtual;
        private double valorEstadoAtual;
        private double[] melhorEstado;
        private double valor_melhor_estado = double.MinValue;
        private bool completed = false;
        private IProblema problema;
        private double valorAlvo;
        private double temperaturaInicial;
        private double temperaturaCongelamento;
        private double temperaturaAtual;
        private Func<double, double> Arrefecedor;
        private Random r = new Random();
        public int passos = 0;
        private bool suprimirPrints = false;

        public SimulatedAnnealing(IProblema problema, double valorAlvo, double temperaturaInicial, double temperaturaCongelamento, Func<double, double> Arrefecedor) 
        {
            this.problema = problema;
            this.valorAlvo = valorAlvo;
            this.temperaturaInicial = temperaturaInicial;
            this.temperaturaCongelamento = temperaturaCongelamento;
            this.Arrefecedor = Arrefecedor;

            estadoAtual = problema.estado_inicial();        // estado inicial
            valorEstadoAtual = problema.avaliar(estadoAtual); // valor do estado
            melhorEstado = (double[])estadoAtual.Clone();   // <- repor
            valor_melhor_estado = valorEstadoAtual;         // <- repor

            temperaturaAtual = temperaturaInicial;          //temperatura inicial
        }

        public void FaserPasso()
        {
            passos++;
            if (completed) //o algoritmo ja completou
            {
                return;
            }

            temperaturaAtual = Arrefecedor.Invoke(temperaturaAtual); //arrefe a temperatura atual

            if(temperaturaAtual <= temperaturaCongelamento) //congelou
            {
                completed = true;
                PrintResults();
                return;
            }

            //List<double[]> sucessores = problema.sucessores(estadoAtual); //sucessores = problema.sucessores(estado)
            //double[] sucessor = RandomChoice(sucessores);                 
            double[] sucessor = problema.randomSucessor(estadoAtual);   //sucessor escolhido randomicamente
            double valorSucessor = problema.avaliar(sucessor);          //valor do sucessor

            if (valorSucessor > valor_melhor_estado) //guarda o estado melhor encontrado
            {
                melhorEstado = (double[]) sucessor.Clone();
                valor_melhor_estado = valorSucessor;
            }

            if (valorSucessor >= valorAlvo) //encontrou o valorAlvo
            {
                estadoAtual = sucessor;
                valorEstadoAtual = valorSucessor;
                completed = true;
                PrintResults();
                return;
            }

            double varicaoEnergia = valorSucessor - valorEstadoAtual;

            //varicao positiva ou quanto maior a temperatura mais provavel de escolher a escolha aleatoria
            if (varicaoEnergia > 0 || r.NextDouble() < Math.Exp(varicaoEnergia / temperaturaAtual)) 
            {   //update o estado atual
                estadoAtual = sucessor;
                valorEstadoAtual = valorSucessor;
            }
        }
        public int FaserTudo()
        {
            while(!completed) //faz passos
            {
                FaserPasso();
            }
            return passos;
        }

        public double[] GetEstado()
        {
            if (completed) //caso completou retorna o melhor estado encontrado
            {
                return melhorEstado;
            }
            else        //caso nao retorna o estado atual
            {
                return estadoAtual;
            }
        }

        public double GetValue()
        {
            if (completed) //caso completou retorna o valor do melhor estado encontrado
            {
                return valor_melhor_estado;
            }
            else //caso não retorna o valor estado atual
            {
                return valorEstadoAtual;
            }
        }

        public double GetMelhorValor()
        {
            return valor_melhor_estado;
        }

        public void Restart()
        {
            temperaturaAtual = temperaturaInicial;
            completed = false;
            estadoAtual = problema.estado_inicial();        // estado inicial
            valorEstadoAtual = problema.avaliar(estadoAtual); // valor do estado
            melhorEstado = (double[])estadoAtual.Clone();   // <- repor 
            valor_melhor_estado = valorEstadoAtual;         // <- repor
            passos = 0;
        }

        public void PrintResults()
        {
            if (!suprimirPrints) {
                Console.WriteLine(
                    "\nAlgoritmo : Simulated Annealing" +
                    "\n Passos feitos = " + passos +
                    "\n Temperatura = " + temperaturaAtual +
                    "\n Valor do melhor estado = " + valor_melhor_estado +
                    "\n Melhor Estado = [" + string.Join(", ", melhorEstado) + "]");
            }
        }

        public void SuprimirPrints()
        {
            suprimirPrints = true;
        }
    }
}
