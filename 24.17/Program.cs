// See https://aka.ms/new-console-template for more information
using _24._17;
string nome, cognome, classe, materia;
Console.WriteLine("digitare quanti studenti/insegnanti ci sono totale");
if(!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
{
    Console.WriteLine("Input non valido. Inserire un numero intero positivo.");
    return;
}
Persona[] P = new Persona[n];
Console.WriteLine("inserisci 1 se vuoi aggiungere uno studente oppure inserisci 2 per un insegnante");
for(int i = 0; i < n; i++)
{
    int scelta = int.Parse(Console.ReadLine());
    switch(scelta)
    {
        case 1:
            Console.WriteLine("inserisci il nome");
            nome = Console.ReadLine();
            Console.WriteLine("inserisci il cognome");
            cognome = Console.ReadLine();
            Console.WriteLine("inserisci la classe");
            classe = Console.ReadLine();
            P[i] = new Studente(nome, cognome, classe);
            break;
        case 2: 
            Console.WriteLine("inserisci il nome");
            nome = Console.ReadLine();
            Console.WriteLine("inserisci il cognome");
            cognome = Console.ReadLine();
            Console.WriteLine("inserisci la materia");
            materia = Console.ReadLine();
            P[i] = new Insegante(nome, cognome, materia);
            break;
        default:
            Console.WriteLine("inserire una scelta giusta");
            i--;
            break;
    }
    Console.WriteLine("inserisci 1 se vuoi aggiungere uno studente oppure inserisci 2 per un insegnante");
}
foreach (var persona in P)
{
    if (persona is Studente studente)
    {
        studente.StampaStudente();
    }
    else if (persona is Insegante insegante)
    {
        insegante.StampaInsegnante();
    }
}