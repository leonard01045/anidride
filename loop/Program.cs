// loop a numero definito   condizione iniziale , valore , a quanto deve arrivare , e a che passo aumenta 

for (int i = 0; i < 10;i = i + 1 ) {
    Console.WriteLine($"ciao {i+1} volte");
}

/*
bool isRunning = true;
while (isRunning) {
    Console.WriteLine("indovina quanti peli ho nel culo\n");
    int numeroPeli = int.Parse(Console.ReadLine());
    if(numeroPeli == 8973) {
        Console.WriteLine($"bravo hai indovinato!");
        isRunning = false;
    } else {
        Console.WriteLine("hai sbagliatooo!");
    }
}

bool isRunning2 = true;
do {
    Console.WriteLine("indovina quanti peli ho nel culo\n");
    int numeroPeli = int.Parse(Console.ReadLine());
    if(numeroPeli == 8973) {
        Console.WriteLine($"bravo hai indovinato!");
        isRunning2 = false;
    } else {
        Console.WriteLine("hai sbagliatooo!");
    }
} while (isRunning2);

/*int staAndando = 1;
while (staAndando == 1) {
    Console.WriteLine("indovina quanti peli ho nel culo\n");
    int numeroPeli = int.Parse(Console.ReadLine());
    if(numeroPeli == 8973) {
        Console.WriteLine($"bravo hai indovinato!");
        staAndando = 0;
    } else {
        Console.WriteLine("hai sbagliatooo!");
    }
}
*/