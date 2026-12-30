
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

        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine(" 5 - Mince (připravujeme)");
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

        // Červená možnost
        Console.BackgroundColor = ConsoleColor.DarkRed;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" 1 - ČERVENÁ ");
        Console.ResetColor();
        Console.WriteLine();

        // Černá možnost
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(" 2 - ČERNÁ   ");
        Console.ResetColor();
        Console.WriteLine();

        Console.WriteLine();

        // Výběr barvy
        int choice = ReadInt("Vyber barvu: ", 1, 2);

        Console.WriteLine();

        // Informace o sázce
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
            // Posunutí o jedno políčko
            position = (position + 1) % wheel.Length;

            // Návrat kurzoru na začátek animace
            Console.SetCursorPosition(0, animationTop);

            // Horní zlatý ukazatel
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                 ▼");
            Console.ResetColor();

            // Zobrazení sedmi políček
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
            Thread.Sleep(40 + step * 4);
        }

        // Výsledné číslo uprostřed rulety
        int number = wheel[position];

        Console.WriteLine();

        // Určení výsledné barvy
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

        // Zobrazení výsledku rulety
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== VÝSLEDEK ==============");
        Console.ResetColor();

        Console.WriteLine();

        // Barevné pozadí pouze pod textem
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

        // Reset barvy před přechodem na nový řádek
        Console.ResetColor();
        Console.WriteLine();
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
            Console.ResetColor();

            WaitForEnter();
            break;
        }

        // Opakování hry nebo návrat do menu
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
// VÝHERNÍ AUTOMAT
// ======================================

void SlotMachine()
{
    // Pole dostupných symbolů
    string[] symbols = { "7", "A", "B", "C" };

    string again = "a";

    // Hlavní cyklus výherního automatu
    while (again == "a" && balance > 0)
    {
        Console.Clear();

        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("========== VÝHERNÍ AUTOMAT ==========");
        Console.ResetColor();

        Console.WriteLine();

        // Zobrazení pravidel hry
        Console.WriteLine("3 stejné symboly - trojnásobek sázky");
        Console.WriteLine("2 stejné symboly - vrácení sázky");
        Console.WriteLine("3 rozdílné symboly - prohra");

        Console.WriteLine();

        // Zadání a kontrola výše sázky
        int bet = ReadInt("Zadej výši sázky: ", 1, balance);

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Automat se roztáčí...");
        Console.ResetColor();

        Console.WriteLine();

        // Proměnné pro jednotlivé válce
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
            // Náhodný výběr tří symbolů
            first = symbols[random.Next(symbols.Length)];
            second = symbols[random.Next(symbols.Length)];
            third = symbols[random.Next(symbols.Length)];

            // Překreslení automatu na stejném místě
            Console.SetCursorPosition(0, animationTop);

            // Horní zlatý rámeček
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("     ╔═════╦═════╦═════╗");

            // První symbol
            Console.Write("     ║");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  {first}  ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("║");

            // Druhý symbol
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  {second}  ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("║");

            // Třetí symbol
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.Write($"  {third}  ");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("║");

            // Dolní zlatý rámeček
            Console.WriteLine("     ╚═════╩═════╩═════╝");
            Console.ResetColor();

            // Postupné zpomalování animace
            Thread.Sleep(60 + i * 8);
        }

        Console.WriteLine();

        // Zobrazení výsledku
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== VÝSLEDEK ==============");
        Console.ResetColor();

        Console.WriteLine();

        // Tři stejné symboly - výhra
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

        // Dva stejné symboly - vrácení sázky
        else if (first == second || first == third
                 || second == third)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("**************************************");
            Console.WriteLine("         DVA STEJNÉ SYMBOLY!");
            Console.WriteLine("          Sázka se vrací.");
            Console.WriteLine("**************************************");
        }

        // Tři rozdílné symboly - prohra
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

        // Opakování hry nebo návrat do menu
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
// KOSTKY
// ======================================

void Dice()
{
    string again = "a";

    // Hlavní cyklus hry
    while (again == "a" && balance > 0)
    {
        Console.Clear();

        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("=============== KOSTKY ===============");
        Console.ResetColor();

        Console.WriteLine();

        // Pravidla hry
        Console.WriteLine("Hráč i počítač hodí jednou kostkou.");
        Console.WriteLine("Vyšší číslo vyhrává.");
        Console.WriteLine("Při remíze se kapitál nemění.");

        Console.WriteLine();

        // Zadání výše sázky
        int bet = ReadInt("Zadej výši sázky: ", 1, balance);

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Kostky se házejí...");
        Console.ResetColor();

        Console.WriteLine();

        // Proměnné pro hodnoty kostek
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
            // Náhodné hodnoty od 1 do 6
            playerDice = random.Next(1, 7);
            computerDice = random.Next(1, 7);

            // Překreslení kostek
            Console.SetCursorPosition(0, animationTop);

            DrawDice(playerDice, computerDice);

            // Postupné zpomalování animace
            Thread.Sleep(60 + i * 8);
        }

        Console.WriteLine();

        // Zobrazení výsledku
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== VÝSLEDEK ==============");
        Console.ResetColor();

        Console.WriteLine();

        Console.WriteLine($"Hráč hodil: {playerDice}");
        Console.WriteLine($"Počítač hodil: {computerDice}");

        Console.WriteLine();

        // Výhra hráče
        if (playerDice > computerDice)
        {
            balance += bet;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("**************************************");
            Console.WriteLine($"       VÝHRA +{bet} kreditů!");
            Console.WriteLine("**************************************");
        }

        // Prohra hráče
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

        // Opakování hry nebo návrat do menu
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

    // Nadpisy a horní rámečky
    Console.WriteLine("     HRÁČ       POČÍTAČ");
    Console.WriteLine("   ╔═══════╗   ╔═══════╗");

    // Vykreslení tří řádků každé kostky
    for (int i = 0; i < 3; i++)
    {
        Console.WriteLine(
            $"   ║ {faces[playerDice - 1, i]} ║   " +
            $"║ {faces[computerDice - 1, i]} ║");
    }

    // Dolní rámečky
    Console.WriteLine("   ╚═══════╝   ╚═══════╝");

    Console.ResetColor();
}
