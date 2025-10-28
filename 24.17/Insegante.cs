using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _24._17
{
    internal class Insegante : Persona
    {
        public string materia;
        public Insegante(string nome, string cognome, string materia) : base(nome, cognome)
        {
            this.materia = materia;
        }
        public void StampaInsegnante()
        {
            Console.WriteLine($"Insegnante: {nome} {cognome}, Materia: {materia}");
        }
    }
}
