/*
 *  discorso tra commerciante e cliente
 *  il commerciante si presenta al cliente e gli chiede il nome
 *  il commerciante propone la sua merce
 *  il cliente risponde con cosa vuole acquistare
 *      se il cliente non risponde correttamente il commerciante ripropone la domanda
 *          finchè non ottiene una risposta valida (il cliente può dire "ciao" per terminare la conversazione)
 *  il commerciante saluta ilcliente e gli offre la merce selezionata
*/


Console.WriteLine("Salve avvenutiriero io sono historias, \n tu come ti chiami ?");
Console.WriteLine("mi chiamo... \n"); 
string nome = Console.ReadLine();
while (nome == "suca"){
    Console.WriteLine("ma come ti permetti dimmi vero nome ");
    nome = Console.ReadLine();
}
Console.WriteLine("vuoi vedere la merce? " + nome);                      // quello tra virgolette e' un literal , stringhe liteal e nome e' la variabile stirnga
string risposta = Console.ReadLine();
while (risposta != "si")
{
    Console.WriteLine("dai fai il serio ");
    risposta = Console.ReadLine();
}

string merce1 = "spada", merce2 = "dildo", merce3 = "cuore di vittorio massia";
Console.WriteLine("questi sono i miei tesori: "+merce1 + ", " + merce2 +" e in fine "+ merce3); // concatenazione + ... +

string risposta1= Console.ReadLine();
while (risposta1 !=merce1 &                                      //!= diverso , confronta le 2 opzioni se sono diverse true se sono uguali folse ,
       risposta1 !=merce2 &                                      // == identiche 
        risposta1 != merce3 &
        risposta1 != "ciao") {                                      // da capire perche' il ciao fa uscire , studia di piu
    Console.WriteLine("non e' disponibile al momento");
    risposta1= Console.ReadLine();
 
}
Console.WriteLine ("grazie di essere passato , torna presto !!"+nome);