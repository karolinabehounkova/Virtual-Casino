
using System;
using System.Threading;

// Společný kapitál hráče
int balance = 1000;

// Generátor náhodných čísel
Random random = new Random();

// Pole červených čísel rulety
int[] redNumbers = { 1, 3, 5, 7, 9, 12, 14, 16, 18,
                     19, 21, 23, 25, 27, 30, 32, 34, 36 };

// Pořadí čísel evropské rulety
int[] wheel = { 0, 32, 15, 19, 4, 21, 2, 25, 17,
                34, 6, 27, 13, 36, 11, 30, 8, 23,
                10, 5, 24, 16, 33, 1, 20, 14, 31,
                9, 22, 18, 29, 7, 28, 12, 35, 3, 26 };

// Spuštění hlavního menu
MainMenu();

// ======================================
// HLAVNÍ MENU
// ======================================

void MainMenu()
{
    int choice;

    do
    {
        Console.Clear();

        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============ HLAVNÍ MENU =============");
        Console.ResetColor();

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(" 1 - Ruleta");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(" 2 - Blackjack (připravujeme)");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(" 3 - Výherní automat");
        Console.WriteLine(" 4 - Kostky");
        Console.WriteLine(" 5 - Mince");

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(" 6 - Historie her (připravujeme)");
        Console.WriteLine(" 7 - Statistiky (připravujeme)");
        Console.WriteLine(" 8 - Nová simulace (připravujeme)");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(" 0 - Ukončit program");
        Console.ResetColor();

        Console.WriteLine();

        choice = ReadInt("Vyber možnost: ", 0, 8);

        // Vyhodnocení výběru z menu
        switch (choice)
        {
            case 1:
                if (balance > 0)
                {
                    Roulette();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Nemáš dostatek kreditů.");
                    Console.ResetColor();

                    WaitForEnter();
                }
                break;

            case 3:
                if (balance > 0)
                {
                    SlotMachine();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Nemáš dostatek kreditů.");
                    Console.ResetColor();

                    WaitForEnter();
                }
                break;

            case 4:
                if (balance > 0)
                {
                    Dice();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Nemáš dostatek kreditů.");
                    Console.ResetColor();

                    WaitForEnter();
                }
                break;

            case 5:
                if (balance > 0)
                {
                    CoinFlip();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Nemáš dostatek kreditů.");
                    Console.ResetColor();

                    WaitForEnter();
                }
                break;

            case 0:
                break;

            default:
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Tuto funkci zatím připravujeme.");
                Console.ResetColor();

                WaitForEnter();
                break;
        }

    } while (choice != 0);

    // Ukončení programu
    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("======================================");
    Console.WriteLine("       DĚKUJEME ZA NÁVŠTĚVU!");
    Console.WriteLine("           VIRTUAL CASINO");
    Console.WriteLine("======================================");
    Console.ResetColor();
}

// ======================================
// SPOLEČNÁ ÚVODNÍ OBRAZOVKA
// ======================================

void ShowHeader()
{
    Console.ForegroundColor = ConsoleColor.Yellow;

    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║          ♠ VIRTUAL CASINO ♠          ║");
    Console.WriteLine("╚══════════════════════════════════════╝");

    Console.ResetColor();
    Console.WriteLine();

    // Zobrazení aktuálního kapitálu
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Tvůj zůstatek: {balance} kreditů");
    Console.ResetColor();

    Console.WriteLine();
}

// ======================================
// KONTROLA ČÍSELNÝCH VSTUPŮ
// ======================================

int ReadInt(string message, int min, int max)
{
    int value;

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write(message);
    Console.ResetColor();

    // Kontrola platnosti vstupu
    while (!int.TryParse(Console.ReadLine(), out value)
           || value < min || value > max)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Neplatný vstup!");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write($"Zadej číslo od {min} do {max}: ");
        Console.ResetColor();
    }

    return value;
}

// ======================================
// ČEKÁNÍ NA ENTER
// ======================================

void WaitForEnter()
{
    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("Stiskni Enter pro pokračování...");
    Console.ResetColor();

    Console.ReadLine();
}

// ======================================
// EVROPSKÁ RULETA
// ======================================

void Roulette()
{
    string again = "a";

    // Hlavní cyklus rulety
    while (again == "a" && balance > 0)
    {
        Console.Clear();

        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("========== EVROPSKÁ RULETA ==========");
        Console.ResetColor();

        Console.WriteLine();

        // Zadání výše sázky
        int bet = ReadInt("Zadej výši sázky: ", 1, balance);

        Console.WriteLine();

        // Nabídka barev
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("========== VÝBĚR BARVY ==========");
        Console.ResetColor();

        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" 1 - ČERVENÁ ");
        Console.ResetColor();
        Console.WriteLine();

        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" 2 - ČERNÁ   ");
        Console.ResetColor();
        Console.WriteLine();

        Console.WriteLine();

        int choice = ReadInt("Vyber barvu: ", 1, 2);

        Console.WriteLine();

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

        int animationTop = Console.CursorTop - 4;

        // Animace otáčení rulety
        for (int step = 0; step < 40; step++)
        {
            position = (position + 1) % wheel.Length;

            Console.SetCursorPosition(0, animationTop);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                 ▼");
            Console.ResetColor();

            // Zobrazení sedmi políček
            for (int j = -3; j <= 3; j++)
            {
                int index = (position + j + wheel.Length)
                            % wheel.Length;

                int currentNumber = wheel[index];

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

                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($" {currentNumber,2} ");
                Console.ResetColor();

                Console.Write(" ");
            }

            Console.WriteLine();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                 ▲");
            Console.ResetColor();

            // Postupné zpomalování
            Thread.Sleep(40 + step * 4);
        }

        // Výsledné číslo
        int number = wheel[position];

        Console.WriteLine();

        // 0 = zelená, 1 = červená, 2 = černá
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

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== VÝSLEDEK ==============");
        Console.ResetColor();

        Console.WriteLine();

        // Zobrazení výsledné barvy
        if (color == 0)
        {
            Console.BackgroundColor = ConsoleColor.DarkGreen;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($" Padlo číslo {number} - ZELENÁ ");
        }
        else if (color == 1)
        {
            Console.BackgroundColor = ConsoleColor.DarkRed;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($" Padlo číslo {number} - ČERVENÁ ");
        }
        else
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write($" Padlo číslo {number} - ČERNÁ ");
        }

        Console.ResetColor();
        Console.WriteLine();
        Console.WriteLine();

        // Vyhodnocení výsledku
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

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Nový zůstatek: {balance} kreditů");
        Console.ResetColor();

        Console.WriteLine();

        // Kontrola zbývajícího kapitálu
        if (balance == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nemáš žádné další kredity.");
            Console.ResetColor();

            WaitForEnter();
            break;
        }

        // Opakování hry
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Chceš hrát znovu? (a/n): ");
        Console.ResetColor();

        again = (Console.ReadLine() ?? "n").Trim().ToLower();

        while (again != "a" && again != "n")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Neplatná odpověď!");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Zadej a nebo n: ");
            Console.ResetColor();

            again = (Console.ReadLine() ?? "n").Trim().ToLower();
        }
    }
}

// ======================================
// VÝHERNÍ AUTOMAT
// ======================================

void SlotMachine()
{
    // Pole dostupných symbolů
    string[] symbols = { "7", "A", "B", "C" };

    string again = "a";

    while (again == "a" && balance > 0)
    {
        Console.Clear();

        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("========== VÝHERNÍ AUTOMAT ==========");
        Console.ResetColor();

        Console.WriteLine();

        Console.WriteLine("3 stejné symboly - trojnásobek sázky");
        Console.WriteLine("2 stejné symboly - vrácení sázky");
        Console.WriteLine("3 rozdílné symboly - prohra");

        Console.WriteLine();

        int bet = ReadInt("Zadej výši sázky: ", 1, balance);

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Automat se roztáčí...");
        Console.ResetColor();

        Console.WriteLine();

        string first = "";
        string second = "";
        string third = "";

        // Rezervování prostoru pro animaci
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        int animationTop = Console.CursorTop - 3;

        // Animace výherního automatu
        for (int i = 0; i < 20; i++)
        {
            first = symbols[random.Next(symbols.Length)];
            second = symbols[random.Next(symbols.Length)];
            third = symbols[random.Next(symbols.Length)];

            Console.SetCursorPosition(0, animationTop);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("     ╔═════╦═════╦═════╗");

            Console.Write("     ║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  {first}  ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("║");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  {second}  ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("║");

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  {third}  ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("║");

            Console.WriteLine("     ╚═════╩═════╩═════╝");
            Console.ResetColor();

            Thread.Sleep(60 + i * 8);
        }

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== VÝSLEDEK ==============");
        Console.ResetColor();

        Console.WriteLine();

        // Tři stejné symboly
        if (first == second && second == third)
        {
            int win = bet * 3;
            balance += win;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("**************************************");
            Console.WriteLine("         TŘI STEJNÉ SYMBOLY!");
            Console.WriteLine($"       VÝHRA +{win} kreditů!");
            Console.WriteLine("**************************************");
        }

        // Dva stejné symboly
        else if (first == second || first == third
                 || second == third)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("**************************************");
            Console.WriteLine("         DVA STEJNÉ SYMBOLY!");
            Console.WriteLine("          Sázka se vrací.");
            Console.WriteLine("**************************************");
        }

        // Tři rozdílné symboly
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

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Nový zůstatek: {balance} kreditů");
        Console.ResetColor();

        Console.WriteLine();

        if (balance == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nemáš žádné další kredity.");
            Console.ResetColor();

            WaitForEnter();
            break;
        }

        // Opakování hry
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Chceš hrát znovu? (a/n): ");
        Console.ResetColor();

        again = (Console.ReadLine() ?? "n").Trim().ToLower();

        while (again != "a" && again != "n")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Neplatná odpověď!");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Zadej a nebo n: ");
            Console.ResetColor();

            again = (Console.ReadLine() ?? "n").Trim().ToLower();
        }
    }
}

// ======================================
// KOSTKY
// ======================================

void Dice()
{
    string again = "a";

    while (again == "a" && balance > 0)
    {
        Console.Clear();

        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=============== KOSTKY ===============");
        Console.ResetColor();

        Console.WriteLine();

        Console.WriteLine("Hráč i počítač hodí jednou kostkou.");
        Console.WriteLine("Vyšší číslo vyhrává.");
        Console.WriteLine("Při remíze se kapitál nemění.");

        Console.WriteLine();

        int bet = ReadInt("Zadej výši sázky: ", 1, balance);

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Kostky se házejí...");
        Console.ResetColor();

        Console.WriteLine();

        int playerDice = 0;
        int computerDice = 0;

        // Rezervování prostoru pro animaci
        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine();
        }

        int animationTop = Console.CursorTop - 6;

        // Animace házení kostek
        for (int i = 0; i < 20; i++)
        {
            playerDice = random.Next(1, 7);
            computerDice = random.Next(1, 7);

            Console.SetCursorPosition(0, animationTop);

            DrawDice(playerDice, computerDice);

            Thread.Sleep(60 + i * 8);
        }

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== VÝSLEDEK ==============");
        Console.ResetColor();

        Console.WriteLine();

        Console.WriteLine($"Hráč hodil: {playerDice}");
        Console.WriteLine($"Počítač hodil: {computerDice}");

        Console.WriteLine();

        // Výhra
        if (playerDice > computerDice)
        {
            balance += bet;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("**************************************");
            Console.WriteLine($"       VÝHRA +{bet} kreditů!");
            Console.WriteLine("**************************************");
        }

        // Prohra
        else if (playerDice < computerDice)
        {
            balance -= bet;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("**************************************");
            Console.WriteLine($"       PROHRA -{bet} kreditů!");
            Console.WriteLine("**************************************");
        }

        // Remíza
        else
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("**************************************");
            Console.WriteLine("              REMÍZA!");
            Console.WriteLine("          Sázka se vrací.");
            Console.WriteLine("**************************************");
        }

        Console.ResetColor();
        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Nový zůstatek: {balance} kreditů");
        Console.ResetColor();

        Console.WriteLine();

        if (balance == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nemáš žádné další kredity.");
            Console.ResetColor();

            WaitForEnter();
            break;
        }

        // Opakování hry
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Chceš hrát znovu? (a/n): ");
        Console.ResetColor();

        again = (Console.ReadLine() ?? "n").Trim().ToLower();

        while (again != "a" && again != "n")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Neplatná odpověď!");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Zadej a nebo n: ");
            Console.ResetColor();

            again = (Console.ReadLine() ?? "n").Trim().ToLower();
        }
    }
}

// ======================================
// GRAFICKÉ ZOBRAZENÍ KOSTEK
// ======================================

void DrawDice(int playerDice, int computerDice)
{
    // Dvourozměrné pole vzhledů kostek
    string[,] faces =
    {
        { "     ", "  ●  ", "     " },
        { "●    ", "     ", "    ●" },
        { "●    ", "  ●  ", "    ●" },
        { "●   ●", "     ", "●   ●" },
        { "●   ●", "  ●  ", "●   ●" },
        { "●   ●", "●   ●", "●   ●" }
    };

    Console.ForegroundColor = ConsoleColor.Yellow;

    Console.WriteLine("     HRÁČ       POČÍTAČ");
    Console.WriteLine("   ╔═══════╗   ╔═══════╗");

    // Vykreslení tří řádků každé kostky
    for (int i = 0; i < 3; i++)
    {
        Console.WriteLine(
            $"   ║ {faces[playerDice - 1, i]} ║   " +
            $"║ {faces[computerDice - 1, i]} ║");
    }

    Console.WriteLine("   ╚═══════╝   ╚═══════╝");

    Console.ResetColor();
}

// ======================================
// HOD MINCÍ
// ======================================

void CoinFlip()
{
    string again = "a";

    // Hlavní cyklus hry
    while (again == "a" && balance > 0)
    {
        Console.Clear();

        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== HOD MINCÍ ==============");
        Console.ResetColor();

        Console.WriteLine();

        // Pravidla hry
        Console.WriteLine("Vyber jednu stranu mince.");
        Console.WriteLine("Pokud ji správně uhodneš, vyhráváš.");

        Console.WriteLine();

        // Zadání a kontrola sázky
        int bet = ReadInt("Zadej výši sázky: ", 1, balance);

        Console.WriteLine();

        // Výběr strany mince
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(" 1 - PANNA");
        Console.WriteLine(" 2 - OREL");
        Console.ResetColor();

        Console.WriteLine();

        int choice = ReadInt("Vyber stranu mince: ", 1, 2);

        Console.WriteLine();

        // Zobrazení výběru hráče
        if (choice == 1)
        {
            Console.WriteLine("Tvoje volba: PANNA");
        }
        else
        {
            Console.WriteLine("Tvoje volba: OREL");
        }

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Mince se otáčí...");
        Console.ResetColor();

        Console.WriteLine();

        // Náhodný výsledek hodu
        // 1 = panna, 2 = orel
        int result = random.Next(1, 3);

        // Rezervování prostoru pro animaci
        for (int i = 0; i < 7; i++)
        {
            Console.WriteLine();
        }

        int animationTop = Console.CursorTop - 7;

        // Animace otáčení mince
        for (int i = 0; i < 16; i++)
        {
            Console.SetCursorPosition(0, animationTop);

            // Střídání strany mince
            if (i % 2 == 0)
            {
                DrawCoin(1);
            }
            else
            {
                DrawCoin(2);
            }

            // Postupné zpomalování animace
            Thread.Sleep(60 + i * 10);
        }

        // Zobrazení skutečného výsledku
        Console.SetCursorPosition(0, animationTop);
        DrawCoin(result);

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== VÝSLEDEK ==============");
        Console.ResetColor();

        Console.WriteLine();

        // Výpis výsledné strany mince
        if (result == 1)
        {
            Console.WriteLine("Padla PANNA.");
        }
        else
        {
            Console.WriteLine("Padl OREL.");
        }

        Console.WriteLine();

        // Porovnání tipu hráče s výsledkem
        if (choice == result)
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
            Console.ResetColor();

            WaitForEnter();
            break;
        }

        // Opakování hry
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.Write("Chceš hrát znovu? (a/n): ");
        Console.ResetColor();

        again = (Console.ReadLine() ?? "n").Trim().ToLower();

        // Kontrola odpovědi
        while (again != "a" && again != "n")
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Neplatná odpověď!");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write("Zadej a nebo n: ");
            Console.ResetColor();

            again = (Console.ReadLine() ?? "n").Trim().ToLower();
        }
    }
}

// ======================================
// GRAFICKÉ ZOBRAZENÍ MINCE
// ======================================

void DrawCoin(int side)
{
    Console.ForegroundColor = ConsoleColor.Yellow;

    // Horní část mince
    Console.WriteLine("         ╭─────────╮");
    Console.WriteLine("       ╭─╯         ╰─╮");
    Console.WriteLine("       │             │");

    // Zobrazení strany mince
    if (side == 1)
    {
        Console.WriteLine("       │      P      │");
        Console.WriteLine("       │    PANNA    │");
    }
    else
    {
        Console.WriteLine("       │      O      │");
        Console.WriteLine("       │    OREL     │");
    }

    // Dolní část mince
    Console.WriteLine("       ╰─╮         ╭─╯");
    Console.WriteLine("         ╰─────────╯");

    Console.ResetColor();
}
