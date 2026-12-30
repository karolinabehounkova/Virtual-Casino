
// Počáteční kapitál hráče
int balance = 1000;

// Generátor náhodných čísel
Random random = new Random();

// Pole červených čísel rulety
int[] redNumbers = { 1, 3, 5, 7, 9, 12, 14, 16, 18,
                     19, 21, 23, 25, 27, 30, 32, 34, 36 };

// Pořadí čísel na evropské ruletě
int[] wheel = { 0, 32, 15, 19, 4, 21, 2, 25, 17,
                34, 6, 27, 13, 36, 11, 30, 8, 23,
                10, 5, 24, 16, 33, 1, 20, 14, 31,
                9, 22, 18, 29, 7, 28, 12, 35, 3, 26 };

// Proměnná pro opakování hry
string again = "a";

// Hlavní cyklus hry
while (again == "a" && balance > 0)
{
    Console.Clear();

    // Zlatý nadpis kasina
    Console.ForegroundColor = ConsoleColor.Yellow;

    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║          ♠ VIRTUAL CASINO ♠          ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.WriteLine();
    Console.WriteLine("========== EVROPSKÁ RULETA ==========");

    Console.ResetColor();
    Console.WriteLine();

    // Zobrazení aktuálního kapitálu
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Tvůj zůstatek: {balance} kreditů");
    Console.ResetColor();

    Console.WriteLine();

    // Zadání výše sázky
    int bet;

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("Zadej výši sázky: ");
    Console.ResetColor();

    // Kontrola platnosti sázky
    while (!int.TryParse(Console.ReadLine(), out bet)
           || bet < 1 || bet > balance)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Neplatná sázka!");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"Zadej částku od 1 do {balance}: ");
        Console.ResetColor();
    }

    Console.WriteLine();

    // Nabídka barev
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("========== VÝBĚR BARVY ==========");
    Console.ResetColor();

    Console.BackgroundColor = ConsoleColor.DarkRed;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine(" 1 - ČERVENÁ ");
    Console.ResetColor();

    Console.BackgroundColor = ConsoleColor.Black;
    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine(" 2 - ČERNÁ   ");
    Console.ResetColor();

    Console.WriteLine();

    // Zadání barvy
    int choice;

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("Vyber barvu: ");
    Console.ResetColor();

    // Kontrola platnosti výběru
    while (!int.TryParse(Console.ReadLine(), out choice)
           || choice < 1 || choice > 2)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Neplatná volba!");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Zadej 1 nebo 2: ");
        Console.ResetColor();
    }

    Console.WriteLine();

    // Zobrazení informací o sázce
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("======================================");
    Console.ResetColor();

    Console.WriteLine($"Tvoje sázka: {bet} kreditů");

    if (choice == 1)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Zvolená barva: ČERVENÁ");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine("Zvolená barva: ČERNÁ");
    }

    Console.ResetColor();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("======================================");
    Console.ResetColor();

    Console.WriteLine();

    // Náhodná počáteční pozice rulety
    int position = random.Next(0, wheel.Length);

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("Ruleta se roztáčí...");
    Console.ResetColor();

    Console.WriteLine();

    // Rezervování prostoru pro animaci
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();
    Console.WriteLine();

    // Uložení pozice kurzoru
    int animationTop = Console.CursorTop - 4;

    // Animace otáčení rulety
    for (int step = 0; step < 40; step++)
    {
        // Posunutí rulety o jedno políčko
        position = (position + 1) % wheel.Length;

        // Návrat kurzoru na začátek animace
        Console.SetCursorPosition(0, animationTop);

        // Horní zlatý ukazatel
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("                 ▼");
        Console.ResetColor();

        // Zobrazení sedmi políček rulety
        for (int j = -3; j <= 3; j++)
        {
            int index = (position + j + wheel.Length)
                        % wheel.Length;

            int currentNumber = wheel[index];

            // Nastavení barvy políčka
            if (currentNumber == 0)
            {
                Console.BackgroundColor = ConsoleColor.DarkGreen;
            }
            else if (Array.IndexOf(redNumbers, currentNumber) >= 0)
            {
                Console.BackgroundColor = ConsoleColor.DarkRed;
            }
            else
            {
                Console.BackgroundColor = ConsoleColor.Black;
            }

            // Bílé číslo na barevném pozadí
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($" {currentNumber,2} ");
            Console.ResetColor();

            Console.Write(" ");
        }

        Console.WriteLine();

        // Dolní zlatý ukazatel
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("                 ▲");
        Console.ResetColor();

        // Postupné zpomalování animace
        System.Threading.Thread.Sleep(40 + step * 4);
    }

    // Výsledné číslo uprostřed rulety
    int number = wheel[position];

    Console.WriteLine();

    // Určení barvy výsledného čísla
    int color = 2;

    if (number == 0)
    {
        color = 0;
    }
    else
    {
        for (int i = 0; i < redNumbers.Length; i++)
        {
            if (number == redNumbers[i])
            {
                color = 1;
            }
        }
    }

    // Zobrazení výsledku rulety
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("============== VÝSLEDEK ==============");
    Console.ResetColor();

    Console.WriteLine();

    if (color == 0)
    {
        Console.BackgroundColor = ConsoleColor.DarkGreen;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($" Padlo číslo {number} - ZELENÁ ");
    }
    else if (color == 1)
    {
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($" Padlo číslo {number} - ČERVENÁ ");
    }
    else
    {
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($" Padlo číslo {number} - ČERNÁ ");
    }

    Console.ResetColor();
    Console.WriteLine();

    // Vyhodnocení výhry nebo prohry
    if (choice == color)
    {
        balance += bet;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("**************************************");
        Console.WriteLine($"       VÝHRA +{bet} kreditů!");
        Console.WriteLine("**************************************");
    }
    else
    {
        balance -= bet;

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("**************************************");
        Console.WriteLine($"       PROHRA -{bet} kreditů!");
        Console.WriteLine("**************************************");
    }

    Console.ResetColor();
    Console.WriteLine();

    // Zobrazení nového zůstatku
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Nový zůstatek: {balance} kreditů");
    Console.ResetColor();

    Console.WriteLine();

    // Kontrola zbývajícího kapitálu
    if (balance == 0)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Nemáš žádné další kredity.");
        Console.WriteLine("Konec hry!");
        Console.ResetColor();

        break;
    }

    // Opakování hry
    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write("Chceš hrát znovu? (a/n): ");
    Console.ResetColor();

    again = Console.ReadLine() ?? "n";
    again = again.ToLower();

    // Kontrola odpovědi
    while (again != "a" && again != "n")
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Neplatná odpověď!");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Zadej a nebo n: ");
        Console.ResetColor();

        again = Console.ReadLine() ?? "n";
        again = again.ToLower();
    }
}

// Ukončení programu
Console.WriteLine();

Console.ForegroundColor = ConsoleColor.Yellow;
Console.WriteLine("======================================");
Console.WriteLine("       DĚKUJEME ZA NÁVŠTĚVU!");
Console.WriteLine("           VIRTUAL CASINO");
Console.WriteLine("======================================");
Console.ResetColor();
