namespace indovina_la_parola;

public class GeneratoreParola
{
    public static string CreaParolaCasuale()
    {
        string[] lines = File.ReadAllLines("C:\\Users\\leona\\RiderProjects\\anidride\\indovina la parola\\parole_6_lettere.txt");
        Random rnd = new Random();
        int index = rnd.Next(lines.Length); // genera un numero tra 0 e lines.Length - 1

        return lines[index].ToUpper();
    }
}