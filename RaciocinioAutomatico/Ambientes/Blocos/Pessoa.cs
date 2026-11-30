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
        public Random r = new Random();
        public Pessoa(int id, int numPessoas)
        {
            this.id = id;
            for(int i = 0; i < numPessoas; i++)
            {
                if(i != id)
                {
                    amizades[i] = r.Next(-3, 4); //valor da amizade entre -3 e 3
                }
            }
        }
    }
}
