int num1, num2;

Console.WriteLine("Inserisci il primo numero\n"); // \n a capo nel terminale
num1 =  Convert.ToInt32(Console.ReadLine()); // cosole.readline ritorna stringhe quindi io converto in int con toint32

Console.WriteLine("Inserisci il simbolo\n");
char simbolo = Console.ReadLine()[0];

Console.WriteLine("Inserisci il secondo numero");
num2 = Convert.ToInt32(Console.ReadLine());
Console.Write("Risultato: ");
if (simbolo == '+') {
    //Console.WriteLine(num1 + "+" + num2 + "=" + (num1 + num2) ); 
    Console.WriteLine($"{num1} + {num2} = {num1 + num2}");  // ;a { la uso su quello che voglio che faccia loperaizone 
}
if (simbolo == '-'){
    Console.WriteLine(num1 - num2);
}
if (simbolo == '*'){
    Console.WriteLine(num1 * num2);
}
if (simbolo == '/' & num2 != 0){
    Console.WriteLine(num1 / num2);
}

string parola1, parola2;
Console.WriteLine("Inserisci la prima parola\n");
parola1 = Console.ReadLine();
Console.WriteLine("Inserisci la seconda parola\n");
parola2 = Console.ReadLine();
Console.WriteLine("\n\n\n\n risultato"+"\n" + parola1 + parola2);

