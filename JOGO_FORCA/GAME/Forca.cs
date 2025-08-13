using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GAME
{
    public class Forca
    {
        public List<string> Palavras { get; set; }
        public List<string> Dicas { get; set; }
        public int Pos { get; set; }

        public Forca(List<string> Palavras, List<string> Dicas)
        {
            this.Dicas = Dicas;
            this.Palavras = Palavras;
            this.Pos = 0;
        }
        public void Sortear()
        {
            Random sorteio = new Random();
            Pos=sorteio.Next(0,Palavras.Count());
        }

    }
}
