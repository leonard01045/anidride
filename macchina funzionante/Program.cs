double caffe=1.00, cappuccio=1.50 , cioccolata= 2.00 ;
double num1;
Console.WriteLine("\nInserisci il tuo denaro "); 
num1= Convert.ToDouble(Console.ReadLine());

Console.WriteLine("\n cosa vuoi? caffe , cappuccio , cioccolata");
string parola1 = Console.ReadLine();

if (parola1 == "caffe")
{
    if (num1 >= caffe)
    {
        Console.WriteLine("hai ottenuto caffe");
        Console.WriteLine("il tuo resto e' di" +(num1 - caffe));
    }
    else Console.WriteLine("non hai abbastanza credito");
    
}
else if (parola1 == "cappuccio")
{
    if (num1 >= cappuccio)
    {
        Console.WriteLine("hai ottenuto cappuccio");
        Console.WriteLine("il tuo resto e' di" +(num1 - cappuccio));
    }
    else Console.WriteLine("non hai abbastanza credito");
}
else if (parola1 == "cioccolata") 
{
    if (num1 >= cioccolata)
    {
        Console.WriteLine("hai ottenuto cioccolata");
        Console.WriteLine("il tuo resto e' di" +(num1 - cioccolata));
    }
    else Console.WriteLine("non hai abbastanza credito");
}
else
{
    Console.WriteLine("scegli le cose nella lista ricchione");
}


    
