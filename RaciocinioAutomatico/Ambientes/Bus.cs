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
        public int numpessoas;
        public List<Pessoa> pessoas = new List<Pessoa>();

        public Random r = new Random();

        public Bus(int filas, int numCadeirasLaterais)
        {
            numpessoas = (filas - 1) * (2* numCadeirasLaterais) //todas as filas menos a ultima
                + (2 * numCadeirasLaterais) + 1; //ultima fila

            for(int i = 0; i < numpessoas; i++)
            {
                pessoas.Add(new Pessoa(i));
            }
        }

        public Func<double[], double> avaliar()
        {
            return (double[] estado) => avaliar(estado);
        }

        public double avaliar(double[] estado)
        {
            throw new NotImplementedException();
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
                for (int j = i + 1; j < estado.Length - 1; j++)
                {
                    var novoEstado = (double[])estado.Clone();
                    //swap cidades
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
            int cidade1 = r.Next(0, numpessoas); //get randomCidade
            int cidade2 = r.Next(0, numpessoas);

            if (cidade1 == cidade2) //se forem a mesma cidade dá +1 na cidade2
            {
                cidade2 = (cidade2 + 1) % numpessoas;
            }

            var novoEstado = (double[])estado.Clone();
            //swap cidades
            double temp = novoEstado[cidade1];
            novoEstado[cidade1] = novoEstado[cidade2];
            novoEstado[cidade2] = temp;

            return novoEstado;
        }


    }
}
