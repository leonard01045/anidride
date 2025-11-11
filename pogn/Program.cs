using System;
using System.Threading;

class Program
{
    const int W = 70;          // larghezza campo
    const int H = 22;          // altezza campo
    const int PAD_H = 4;       // altezza racchette
    const int LEFT_X = 2;
    const int RIGHT_X = W - 3;

    static int leftY = H/2 - PAD_H/2;
    static int rightY = H/2 - PAD_H/2;

    static double bx = W/2, by = H/2; // palla
    static double vx = 0.6, vy = 0.35;

    static int scoreL = 0, scoreR = 0;

    static void Main()
    {
        Console.CursorVisible = false;
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        DateTime last = DateTime.UtcNow;

        while (true)
        {
            // INPUT
            while (Console.KeyAvailable)
            {
                var k = Console.ReadKey(true).Key;
                if (k == ConsoleKey.W) leftY -= 1;
                else if (k == ConsoleKey.S) leftY += 1;
                else if (k == ConsoleKey.UpArrow) rightY -= 1;
                else if (k == ConsoleKey.DownArrow) rightY += 1;
                else if (k == ConsoleKey.Escape) { Cleanup(); return; }
            }

            // Clamp racchette (solo if/else)
            if (leftY < 1) leftY = 1;
            else if (leftY > H - PAD_H - 1) leftY = H - PAD_H - 1;

            if (rightY < 1) rightY = 1;
            else if (rightY > H - PAD_H - 1) rightY = H - PAD_H - 1;

            // TIMING semplice
            var now = DateTime.UtcNow;
            double dt = (now - last).TotalSeconds;
            if (dt < 0.016) { Thread.Sleep(1); continue; } // ~60 FPS
            last = now;

            // AGGIORNA PALLA
            bx += vx; by += vy;

            // Collisioni con bordo superiore/inferiore
            if (by < 1)
            {
                by = 1; vy = -vy;
            }
            else if (by > H - 2)
            {
                by = H - 2; vy = -vy;
            }

            int ibx = (int)Math.Round(bx);
            int iby = (int)Math.Round(by);

            // Collisione con racchetta sinistra
            if (ibx <= LEFT_X + 1)
            {
                if (iby >= leftY && iby < leftY + PAD_H)
                {
                    ibx = LEFT_X + 2; bx = ibx;
                    vx = -vx;
                    // Effetto angolo: varia vy in base al punto d'impatto (solo if/else)
                    int hit = iby - leftY;
                    if (hit < PAD_H/2) vy -= 0.10;
                    else if (hit > PAD_H/2) vy += 0.10;
                    else vy += 0.0;
                }
            }

            // Collisione con racchetta destra
            if (ibx >= RIGHT_X - 1)
            {
                if (iby >= rightY && iby < rightY + PAD_H)
                {
                    ibx = RIGHT_X - 2; bx = ibx;
                    vx = -vx;
                    int hit = iby - rightY;
                    if (hit < PAD_H/2) vy -= 0.10;
                    else if (hit > PAD_H/2) vy += 0.10;
                    else vy += 0.0;
                }
            }

            // Punto segnato (sinistra o destra)
            if (ibx < 0)
            {
                scoreR += 1; ResetBall(directionRight:true);
            }
            else if (ibx > W - 1)
            {
                scoreL += 1; ResetBall(directionRight:false);
            }

            // DISEGNO
            Draw(ibx, iby);

            // piccola pausa CPU-friendly
            Thread.Sleep(1);
            Console.Clear();
        }
    }

    static void ResetBall(bool directionRight)
    {
        bx = W/2; by = H/2;
        if (directionRight) vx = 0.6; else vx = -0.6;
        vy = 0.25;
    }

    static void Draw(int ibx, int iby)
    {
        Console.SetCursorPosition(0, 0);

        // bordo superiore
        Line('╔', '═', '╗');

        // righe campo
        for (int y = 1; y < H-1; y++)
        {
            Console.Write('║');

            for (int x = 0; x < W-2; x++)
            {
                // rete centrale
                if (x == (W-2)/2 && y % 2 == 0) Console.Write('│');
                else
                {
                    // palla
                    if (x == ibx && y == iby) Console.Write('●');
                    else
                    {
                        // racchetta sinistra
                        if (x == LEFT_X && y >= leftY && y < leftY + PAD_H) Console.Write('█');
                        else
                        {
                            // racchetta destra
                            if (x == RIGHT_X && y >= rightY && y < rightY + PAD_H) Console.Write('█');
                            else Console.Write(' ');
                        }
                    }
                }
            }

            Console.Write('║');

            // HUD laterale
            if (y == 2) Console.Write("   Punteggio");
            else if (y == 3) Console.Write($"   L:{scoreL}  R:{scoreR}");
            else if (y == 5) Console.Write("   W/S  ↑/↓");
            else if (y == 6) Console.Write("   ESC esci");

            Console.WriteLine();
        }

        // bordo inferiore
        Line('╚', '═', '╝');
    }

    static void Line(char l, char mid, char r)
    {
        Console.Write(l);
        int n = W-2;
        while (n > 0) { Console.Write(mid); n--; }
        Console.WriteLine(r);
    }

    static void Cleanup()
    {
        Console.CursorVisible = true;
        Console.SetCursorPosition(0, H + 1);
    }
}
