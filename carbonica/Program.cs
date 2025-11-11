/*
bool var1 = false, var2 = true;    // bool 2 stati = vero o falso 
if (var2){
    Console.WriteLine("testo1");
}

if (var1) { 
    Console.WriteLine("testo2");
}

Console.WriteLine("testo3");

*/

int num = Convert.ToInt32(Console.ReadLine());

if(num % 2 == 0) {    // % prende il resto 
    Console.WriteLine($"{num} è pari");
} else {
    Console.WriteLine($"{num} è dispari");
}

if(num == 0) {
    Console.WriteLine("il numero è 0");
} else if(num < 0) {                          // else if e' un secondo caso da controllare
    Console.WriteLine($"{num} è minore");
} else {                                     // else e' lultima possibilita se non combacia con niente
    Console.WriteLine($"{num} è positivo");
}

//num = 4
if(num < 10) {
    Console.WriteLine($"{num} è minore di 10");
} else if(num < 5) {
    Console.WriteLine($"{num} è minore di 5");
} else {
    Console.WriteLine($"{num} è maggiore o uguale a 10");
}
//....


//num = 4
if(num < 10) {
    Console.WriteLine($"{num} è minore di 10");
}
if(num < 5) {
    Console.WriteLine($"{num} è minore di 5");
} else {
    Console.WriteLine($"{num} è maggiore o uguale a 10");
}
