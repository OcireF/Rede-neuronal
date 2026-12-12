using RaciocinioAutomatico.Ambientes.Obj;
using RaciocinioAutomatico.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaciocinioAutomatico.Ambientes
{
    public class Bus : IProblema
    {
        public int cadeirasLaterais;
        public int cadeiraDeTras;
        public int filas;
        public int numpessoas;
        public Dictionary<int, Pessoa> pessoas = new Dictionary<int, Pessoa>();

        private Random r = new Random();

        public Bus(int filas, int numCadeirasLaterais)
        {
            cadeirasLaterais = numCadeirasLaterais;
            cadeiraDeTras = (2 * numCadeirasLaterais) + 1;
            this.filas = filas;
            numpessoas = (filas - 1) * (2 * numCadeirasLaterais) //todas as filas menos a ultima
                + cadeiraDeTras; //ultima fila
            
            for (int i = 0; i < numpessoas; i++)
            {
                pessoas.Add(i,new Pessoa(i,numpessoas));
            }
        }

        public Func<double[], double> avaliar()
        {
            return (double[] estado) => avaliar(estado);
        }

        public double avaliar(double[] estado)
        {
            /*
            int felicidadeGlobal = 0;

            //dividir as cadeiras
            double[][] divisor = estado.Chunk(cadeirasLaterais).ToArray();

            //capturar a ultima fila ((2 * numCadeirasLaterais) + 1) ou seja 3 grupos
            double[] ultimaFila = divisor.Skip(divisor.Length - 3).SelectMany(x => x).ToArray();

            //agora divide bem os grupos
            double[][] grupos = divisor.Take(divisor.Length - 3).Append(ultimaFila).ToArray();

            foreach (double[] grupo in grupos)
            {
                //ponta esquerda
                Pessoa naEsquerda;
                Pessoa pessoa = pessoas[(int)grupo[0]];
                Pessoa naDireita = pessoas[(int)grupo[1]];
                felicidadeGlobal += pessoa.AvaliarCompanhia(new List<Pessoa> { naDireita });

                //meio
                for (int i = 1; i < grupo.Length -1; i++) 
                {
                    naEsquerda  = pessoas[(int)grupo[i - 1]];
                    pessoa      = pessoas[(int)grupo[i]];
                    naDireita   = pessoas[(int)grupo[i + 1]];
                    felicidadeGlobal += pessoa.AvaliarCompanhia(new List<Pessoa> { naEsquerda, naDireita });
                }

                //ponta direita
                naEsquerda = pessoas[(int)grupo[grupo.Length-2]];
                pessoa = pessoas[(int)grupo[grupo.Length - 1]];
                felicidadeGlobal += pessoa.AvaliarCompanhia(new List<Pessoa> { naEsquerda });
            }*/
            if (estado == null) //estado null, não existe
            {
                return double.MinValue; //pontuação minima
            }
            int felicidadeGlobal = 0;

            for(int i = 0; i < estado.Length; i++)
            {
                Pessoa pessoa = pessoas[(int)estado[i]]; //capturar a pessoa a avaliar a felicidade
                var pessoasVesinhas = PessoasVesinhas(i, estado); //captura as pessoas vesinhas
                felicidadeGlobal += pessoa.AvaliarCompanhia(pessoasVesinhas);//
            }

            return felicidadeGlobal;
        }

        public double[] estado_inicial()
        {
            /*double[] estadoInicial = new double[numpessoas];
            var pessoasIds = pessoas.Select((p) => (double)p.id).ToList();
            for(int i = 0; i < numpessoas; i++)
            {
                int index = r.Next(0,pessoasIds.Count-i);
                estadoInicial[i] = pessoasIds[index];
                pessoasIds.RemoveAt(index);
            }
            return estadoInicial;*/ //tas a inventar muito ó fred
            double[] estadoInicial = Enumerable.Range(0, numpessoas).Select(x => (double)x).ToArray();
            r.Shuffle(estadoInicial);
            return estadoInicial;
        }
        public List<double[]> sucessores(double[] estado)
        {
            List<double[]> sucessores = new List<double[]>();
            for (int i = 0; i < estado.Length - 1; i++)
            {
                for (int j = i + 1; j < estado.Length; j++)
                {
                    var novoEstado = (double[])estado.Clone();
                    //swap pessoas
                    double temp = novoEstado[i];
                    novoEstado[i] = novoEstado[j];
                    novoEstado[j] = temp;
                    sucessores.Add(novoEstado);
                }
            }

            return sucessores;
        }

        public double[] randomSucessor(double[] estado)
        {
            int cadeira1 = r.Next(0, numpessoas); //get random cadeira
            int cadeira2 = r.Next(0, numpessoas);

            if (cadeira1 == cadeira2) //se forem a mesma dá +1
            {
                cadeira2 = (cadeira2 + 1) % numpessoas;
            }

            var novoEstado = (double[])estado.Clone();
            //swap
            double temp = novoEstado[cadeira1];
            novoEstado[cadeira1] = novoEstado[cadeira2];
            novoEstado[cadeira2] = temp;

            return novoEstado;
        }
        public List<Pessoa> PessoasVesinhas(int cadeiraID, double[] estado)
        {
            var pessoasVesinhas = new List<Pessoa>();
            var cadeiras = CadeirasVesinhas(cadeiraID); //captura os Ids das cadeiras vesinhas
            foreach (var cadeira in cadeiras) //captura as pessoas nessas cadeiras
            {
                pessoasVesinhas.Add(pessoas[(int)estado[cadeira]]);
            }
            return pessoasVesinhas;
        }

        public List<int> CadeirasVesinhas(int cadeiraID)
        {
            var cadeirasVesinhas = new List<int>();
            if (cadeiraID < numpessoas - cadeiraDeTras) //grupos normais
            {
                var cadeiraGrupo = cadeiraID % cadeirasLaterais; //calcula a posição da cadeira no grupo
                if (cadeiraGrupo > 0) //se não for a primeira cadeira do grupo
                {
                    cadeirasVesinhas.Add(cadeiraID - 1); //adiciona a cadeira da esquerda
                }
                if (cadeiraGrupo < cadeirasLaterais-1) //se não for a ultima cadeira do grupo
                {
                    cadeirasVesinhas.Add(cadeiraID + 1); //adiciona a cadeira da direita
                }
            }
            else //ultima fila
            {
                var cadeiraGrupo = cadeiraID - (numpessoas - cadeiraDeTras); //calcula a posição da cadeira na ultima fila
                if (cadeiraGrupo > 0) //se não for a primeira cadeira do grupo
                {
                    cadeirasVesinhas.Add(cadeiraID - 1); //adiciona a cadeira da esquerda
                }
                if (cadeiraGrupo < cadeiraDeTras-1) //se não for a ultima cadeira do grupo
                {
                    cadeirasVesinhas.Add(cadeiraID + 1); //adiciona a cadeira da direita
                }
            }

            return cadeirasVesinhas;
        }


    }
}
