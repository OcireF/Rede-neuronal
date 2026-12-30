using RaciocinioAutomatico.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaciocinioAutomatico.Ambients
{
    public class RotaCidades : IProblema
    {
        private (int x, int y) size;
        private Dictionary<int, (int x, int y) > cidades = new Dictionary<int, (int x, int y)>();
        private int numCidades;
        private Random r = new Random();
        public RotaCidades((int x, int y) size, int numCitys) 
        {
            if (numCitys > size.x * size.y)
                throw new ArgumentException("Há mais cidades do que posições disponíveis no mapa");

            this.size = size;
            numCidades = numCitys;

            HashSet<(int x, int y)> usadas = new HashSet<(int x, int y)>();

            for (int i = 0; i < numCitys ;i++) //init cidades
            {
                (int x, int y) cidade = (r.Next(0, size.x), r.Next(0, size.y));
                if (usadas.Contains(cidade)) //se já existir tenta mudar o x e y para ser valida
                {
                    cidade = EncontrarCidadeValida(usadas, cidade);
                }

                cidades.Add(i, (cidade.x, cidade.y));
                usadas.Add(cidade); //cidade ja usada
            }
        }

        public (int x ,int y) EncontrarCidadeValida(HashSet<(int x, int y)> usadas, (int x, int y) cidade)
        {
            //loop para a frente
            /*for (int x = cidade.x; x < size.x; x++)
            {
                for (int y = cidade.y; y < size.y; y++)
                {
                    if (!usadas.Contains((x,y)))
                    {
                        return (x, y);
                    }
                }
            }
            //loop para traz
            for (int x = cidade.x; x > 0; x--)
            {
                for (int y = cidade.y; y > 0; y--)
                {
                    if (!usadas.Contains((x, y)))
                    {
                        return (x, y);
                    }
                }
            }*/
            int maxIndex = size.x * size.y;
            int cidadeIndex = cidade.x * size.y + cidade.y; // tranforma o double index uma linha
            
            //procura a frente
            for (int i = cidadeIndex + 1; i < maxIndex; i++)
            {
                (int x, int y) newCidade = (i / size.y, i % size.y);
                if (!usadas.Contains(newCidade))
                {
                    return newCidade;
                }
            }

            //procura para traz
            for (int i = cidadeIndex - 1; i >= 0; i--)
            {
                (int x, int y) newCidade = (i / size.y, i % size.y);
                if (!usadas.Contains(newCidade))
                {
                    return newCidade;
                }
            }

            throw new InvalidOperationException("Não existem cidades livres");//não existe casa possivel fica em cima mesmo
        }

        public Func<double[], double> avaliar()
        {
            return (double[] estado) => avaliar(estado);
        }

        public double avaliar(double[] estado)
        {
            if(estado == null)
            {
                return double.MinValue;
            }
            double distancia = 0.0;
            for (int i = 0; i < estado.Length - 1; i++) //o -1 é para parar 1 cidade antes.
            {
                distancia += DistanciaEntreCidades((int) estado[i], (int) estado[i + 1]);
            }
            distancia += DistanciaEntreCidades((int) estado[estado.Length - 1], (int)estado[0]); //distancia entre a ultima e a primeira

            return -distancia;//hill clibber sobe por isso fazemos com valores negativos internamente
        }

        public double DistanciaEntreCidades(int cidade1, int cidade2)
        {
            var c1 = cidades[cidade1];
            var c2 = cidades[cidade2];
            double dx = c1.x - c2.x;
            double dy = c1.y - c2.y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public double[] estado_inicial()//ordem inicalaleatoria de cidades
        {
            double[] estadoInicial = Enumerable.Range(0, cidades.Count).Select(x => (double)x).ToArray();
            r.Shuffle(estadoInicial);
            return estadoInicial;
        }

        public void NewCitys()
        {
            cidades.Clear();
            var usadas = new HashSet<(int x, int y)>();

            for (int i = 0; i < numCidades; i++)
            {
                (int x, int y) cidade = (r.Next(0, size.x), r.Next(0, size.y));
                if (usadas.Contains(cidade))
                {
                    cidade = EncontrarCidadeValida(usadas, cidade);
                }
                usadas.Add(cidade);
                cidades.Add(i, cidade);
            }
        }

        public List<double[]> sucessores(double[] estado)
        {

            /*for(int i = 0; i < estado.Length - 1; i++)
            {
                var novoEstado = (double[])estado.Clone();
                //swap cidades
                double temp = novoEstado[i];
                novoEstado[i] = novoEstado[i + 1];
                novoEstado[i + 1] = temp;
                sucessores.Add(novoEstado);
            }

            var ultimaTroca = (double[])estado.Clone();
            //swap ultima cidade com a primeira
            double temp2 = ultimaTroca[estado.Length - 1];
            ultimaTroca[estado.Length - 1] = ultimaTroca[0];
            ultimaTroca[0] = temp2;

            sucessores.Add(ultimaTroca);*/

            //verifica todas as combinações de cidades para trocar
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
            int cidade1 = r.Next(0, numCidades); //get randomCidade
            int cidade2 = (cidade1 + r.Next(1, numCidades)) % numCidades;

            /*if(cidade1 == cidade2) //se forem a mesma cidade dá +1 na cidade2
            {
                cidade2 = (cidade2 + 1) % numCidades;
            }*/

            var novoEstado = (double[])estado.Clone();
            //swap cidades
            double temp = novoEstado[cidade1];
            novoEstado[cidade1] = novoEstado[cidade2];
            novoEstado[cidade2] = temp;

            return novoEstado;
        }

        public Dictionary<int, (int x, int y)> getCidades()
        {
            return cidades;
        }
    }
}
