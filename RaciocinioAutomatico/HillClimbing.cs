using RaciocinioAutomatico.Interfaces;

namespace RaciocinioAutomatico
{
    public class HillClimbing : IAlgoritmoHill
    {
        protected double[] estado;
        protected double valorEstado;
        protected bool completed = false;
        protected IProblema problema;
        public string algoritmoName = "Hill Climbing";
        protected int passos = 0;

        public bool suprimirPrints = false;

        public HillClimbing(IProblema problema)
        {
            estado = problema.estado_inicial(); // estado inicial
            valorEstado = double.MinValue; // - infinito
            this.problema = problema; //problema
        }

        //exemplo do codigo do prof
        /*public double[] NormalHillClimbing(IProblema problema)
        {
            estado = problema.estado_inicial(); // estado inicial
            valorEstado = double.MinValue; // - infinito

            while (true)
            {
                List<double[]> sucessores = problema.sucessores(estado);
                double[] novoEstado = Max(sucessores, problema.avaliar());
                double valorNovoEstado = problema.avaliar(novoEstado);

                if (novoEstado == null || valorNovoEstado <= valorEstado) //região plana/topo local ou não existem mais estados
                {
                    break;
                }
                else
                {
                    estado = novoEstado;
                    valorEstado = valorNovoEstado;
                }
            }
            return estado;
        }*/

        public virtual void FaserPasso()
        {
            passos++;
            if (completed) //hillClibing completo
            {
                return;
            }

            //List<double[]> sucessores = problema.sucessores(estado);    
            double[] novoEstado = EscolherSucessor(problema.avaliar(),valorEstado);  //vé o maior valor e escolhe o estado seguinte
            double valorNovoEstado = problema.avaliar(novoEstado); //valor deste novo estado

            if (novoEstado == null || valorNovoEstado <= valorEstado) //região plana/maximo local ou não existem mais estados
            {
                completed = true;
                PrintResults();
                return;
            }
            else //uptade o novo estado e valor
            {
                estado = novoEstado;
                valorEstado = valorNovoEstado;
                return;
            }
        }
        public int FaserTudo() 
        {
            while (!completed) //faz passos
            {
                FaserPasso();
            }
            return passos;
        }

        //Max Fuction, retorna o maior valor dos Sucessores
        public virtual double[] EscolherSucessor( Func<double[], double> avaliador, double valorEstadoAtual) // IComparer<double[]> comparador
        {
            List<double[]> sucessores = problema.sucessores(estado); //vé tudo a volta
            if (sucessores.Count == 0) //lista vasia
            {
                return null;
            }

            double[] sucessorEscolhido = null;
            double valorDoEscolhido = valorEstadoAtual;

            foreach (double[] sucessor in sucessores)
            {
                double valorSucessor = avaliador.Invoke(sucessor);
                if (valorSucessor - valorDoEscolhido > 0) //se o valor for maior é o novo sucessor escolhido
                {
                    sucessorEscolhido = sucessor;
                    valorDoEscolhido = valorSucessor;
                }
            }
            return sucessorEscolhido;
        }

        //renicia o hillClimbing, voltando ao estado inicial e valor minimo
        public void Restart()
        {
            estado = problema.estado_inicial(); // estado inicial
            valorEstado = double.MinValue;      // - infinito
            completed = false;
            passos = 0;                         //reset passos
        }

        //estado atual do hillClimbing
        public double[] GetEstado()
        {
            return estado;
        }

        public double GetValue()
        {
            return valorEstado;
        }

        public bool IsCompleted()
        {
            return completed;
        }

        public virtual void PrintResults()
        {
            if (!suprimirPrints)
            {
                Console.WriteLine(
                "\nAlgoritmo : " + algoritmoName +
                "\n Passos feitos = " + passos +
                "\n Valor do Estado = " + valorEstado +
                "\n Estado = [" + string.Join(", ", estado) + "]"
                );
            }
        }
        public void SuprimirPrints()
        {
            suprimirPrints = true;
        }

    }
}
