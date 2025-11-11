Console.WriteLine()
semplici o grezzi
tutto quello che non viene specificato essere intero e stringa
int     // da piu infinito  meno numeri interi solo numeri       int nome = numero
string  // alfanumerico  numeri e lettere                        string nome= "valore"
bool   // vero e farlso le identita                              bool nome = true folse
char  // i caratteri  1 carattere alla volta   alfanumerico      char nome = 'Carattere'
float // i numeri con la virgola mobile 
double  // virgola mobile in doppia precisione 

short 
long 
ushort 
ulong 
vint


int variabile; // ho dichiarato una variabile
variabile =8 ;
variabile = 9;
variabile = 10; // qua prende la variabile ultima dato che e' sempre variabile 
// non posso dichiarare una variabile gia data tipo riscirvo int variabile ; 

//dichiarazione e inizializzazione 

int variabile = 8; // gli do sia il numero che dichiaro 


int num1 = 10, num2 = 2; 
int num3= num1 + * / -num2;




bool bool1 = true , bool2 = false;    // operazione tra boleani 

bool bool3 = bool1 & bool2;  //  & servono 2 true per true 
bool bool4 = bool1 | bool2;  //  serve solo 1 true per avere true
bool bool5 = bool1 == bool2; // se i 2 bool sono uguali  + + 
bool bool6 = bool1 != bool2; // se sono diversi e'vero + - 
bool bool7 = !bool1;   //  inverte il valore del operatore , inverte quello che ce dentro 


int num1 = 10, num2 = 2;
if (num1 == num2 ) {
    
    
} // se sta cosa e' vera vai senno skippa



Console.WriteLine(num1);   // per scrivere ti da info 

Console.ReadLine (args)     // per chiedere info 
Convert.ToInt32(Console.ReadLine());  // 


string stringa1 "a"+ "b";  // sara' uguale a "ab" // a e' una stringa perche e' tra virgolette 
string stringa 2 = $" quello che vuoi {num1}"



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

} // i dispari danno resto 1 e pari resto 0 
