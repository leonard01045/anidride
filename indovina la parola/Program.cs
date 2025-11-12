/*- variabile per la parola da indovinare
    se ad esempio la parola è "ALBERO" e provando ad indovinare il giocatore scrive "TROTTO" il giocatore ottiene:
VERDE:  1
GIALLO: 1
ROSSO:  4  


string parola0 = "ALBERO";                     //string parola="albero"             io sto identificando la parola
Console.WriteLine(parola[2]);                //(parola[1])         quel 1 tra parentesi sta per la 1 lettera della parola cioe' l
string parola2 = "TROTTO";                     //                  se fosse stato 0 la prima lettera quindi a 
if (parola[0] == parola2[0]) {
    Console.WriteLine("le due parola hanno la stessa iniziale");
}
*/

using indovina_la_parola;

string parola1 = GeneratoreParola.CreaParolaCasuale();


int verdi = 0;
while (verdi != 6)
{
    Console.WriteLine("\nindovina la parola SOLO MAIUSCOLE NO SPAZZI\n");  // "AAAAAA"
    string parola2 = Console.ReadLine();                                   // "BBBBBA"

    verdi = 0;
    for (int i = 0; i < 6; i++)
    {

        if (parola1[i] == parola2[i])
        {
            verdi++; // oppure verdi = verdi +1   se la voglio contratta += 1 senza scerivere verdi 2 volte oppure specificatamente verdi ++ che aumenta di 1 
        }

        if (verdi == 6) Console.WriteLine("hai vinto");
    }
    Console .WriteLine("verdi"+verdi);
}




