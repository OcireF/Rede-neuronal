using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaciocinioAutomatico.Ambientes.Obj
{
    public class Pessoa
    {
        public int id;
        public Dictionary<int, int> amizades = new Dictionary<int, int>(); //id da pessoa e o valor da amizade
        public string sexo;
        public Random r = new Random();
        public Pessoa(int id, int numPessoas)
        {
            this.id = id;
            if (r.NextDouble() > 0.5) //50/50 o sexo
                sexo = "M";
            else
                sexo = "F";

            for(int i = 0; i < numPessoas; i++) //para todas as pessoas no bus
            {
                if(i != id)
                {
                    amizades.Add(i, r.Next(-3, 4)); //valor da amizade entre -3 e 3
                }
            }
        }

        public int AvaliarCompanhia(List<Pessoa> companhia)
        {
            int felicidade = 0;
            foreach(Pessoa pessoa in companhia)
            {
                felicidade += amizades[pessoa.id];
            }
            return felicidade;
        }
    }
}
