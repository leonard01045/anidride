
string nome;
nome = "*";
Console.WriteLine("#");
for (int i = 0; i < 5; i = i + 1) {
    
    if (i == 3) {
        Console.WriteLine("*44");
    }
    else {
        Console.WriteLine(nome + (i +1));
    }
}

Console.WriteLine("#");


/*
#
*1
*2
*3
*44
*5
#
*/