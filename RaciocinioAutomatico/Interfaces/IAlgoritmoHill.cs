using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RaciocinioAutomatico.Interfaces
{
    public interface IAlgoritmoHill
    {
        public void FaserPasso(); //fazer um passo
        public int FaserTudo(); //faz os passos todos de uma vez e retorna o numero de passos feitos
        public double[] GetEstado(); //get estado atual
        public double GetValue(); //get valor do estado
        public void Restart(); //restart algorimo
        public void PrintResults(); //print os resultados
        public void SuprimirPrints(); //Suprimir as prints
    }
}
