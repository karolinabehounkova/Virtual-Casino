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

// Historie odehraných her
string[] history = new string[100];
int historyCount = 0;

// Statistiky hráče
int wins = 0;
int losses = 0;
int draws = 0;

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
        Console.WriteLine(" 2 - Tajemné truhly");
        Console.WriteLine(" 3 - Výherní automat");
        Console.WriteLine(" 4 - Kostky");
        Console.WriteLine(" 5 - Mince");
        Console.WriteLine(" 6 - Historie her");
        Console.WriteLine(" 7 - Statistiky");
        Console.WriteLine(" 8 - Nová simulace");

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(" 0 - Ukončit program");
        Console.ResetColor();

        Console.WriteLine();

        choice = ReadInt("Vyber možnost: ", 0, 8);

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

            case 2:
                if (balance > 0)
                {
                    TreasureChests();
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

            case 6:
                ShowHistory();
                break;

            case 7:
                ShowStatistics();
                break;

            case 8:
                NewSimulation();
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

    Console.Clear();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("======================================");
    Console.WriteLine("       DĚKUJEME ZA NÁVŠTĚVU!");
    Console.WriteLine("           VIRTUAL CASINO");
    Console.WriteLine("======================================");
    Console.ResetColor();
}

// ======================================
// HLAVIČKA PROGRAMU
// ======================================

void ShowHeader()
{
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║          ♠ VIRTUAL CASINO ♠          ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.ResetColor();

    Console.WriteLine();

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Tvůj zůstatek: {balance} kreditů");
    Console.ResetColor();

    Console.WriteLine();
}

// ======================================
// KONTROLA ČÍSELNÉHO VSTUPU
// ======================================

int ReadInt(string message, int min, int max)
{
    int value;

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.Write(message);
    Console.ResetColor();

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
// RULETA
// ======================================

void Roulette()
{
    string again = "a";

    while (again == "a" && balance > 0)
    {
        Console.Clear();
        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("========== EVROPSKÁ RULETA ==========");
        Console.ResetColor();

        Console.WriteLine();

        int bet = ReadInt("Zadej výši sázky: ", 1, balance);

        // Uložení kapitálu před hrou
        int oldBalance = balance;

        Console.WriteLine();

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

        int position = random.Next(0, wheel.Length);

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Ruleta se roztáčí...");
        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        int animationTop = Console.CursorTop - 4;

        // Animace rulety
        for (int step = 0; step < 40; step++)
        {
            position = (position + 1) % wheel.Length;

            Console.SetCursorPosition(0, animationTop);

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                 ▼");
            Console.ResetColor();

            for (int j = -3; j <= 3; j++)
            {
                int index = (position + j + wheel.Length) % wheel.Length;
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

            Thread.Sleep(40 + step * 4);
        }

        int number = wheel[position];

        Console.WriteLine();

        // Určení výsledné barvy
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

        // Uložení výsledku do historie
        SaveHistory("Ruleta", bet, balance - oldBalance);

        Console.WriteLine();

        if (balance == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nemáš žádné další kredity.");
            Console.ResetColor();

            WaitForEnter();
            break;
        }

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

        // Uložení kapitálu před hrou
        int oldBalance = balance;

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Automat se roztáčí...");
        Console.ResetColor();

        Console.WriteLine();

        string first = "";
        string second = "";
        string third = "";

        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine();

        int animationTop = Console.CursorTop - 3;

        // Animace automatu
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
        else if (first == second || first == third || second == third)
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

        // Uložení výsledku do historie
        SaveHistory("Výherní automat", bet, balance - oldBalance);

        Console.WriteLine();

        if (balance == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nemáš žádné další kredity.");
            Console.ResetColor();

            WaitForEnter();
            break;
        }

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

        // Uložení kapitálu před hrou
        int oldBalance = balance;

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Kostky se házejí...");
        Console.ResetColor();

        Console.WriteLine();

        int playerDice = 0;
        int computerDice = 0;

        for (int i = 0; i < 6; i++)
        {
            Console.WriteLine();
        }

        int animationTop = Console.CursorTop - 6;

        // Animace hodu kostkami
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

        if (playerDice > computerDice)
        {
            balance += bet;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("**************************************");
            Console.WriteLine($"       VÝHRA +{bet} kreditů!");
            Console.WriteLine("**************************************");
        }
        else if (playerDice < computerDice)
        {
            balance -= bet;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("**************************************");
            Console.WriteLine($"       PROHRA -{bet} kreditů!");
            Console.WriteLine("**************************************");
        }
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

        // Uložení výsledku do historie
        SaveHistory("Kostky", bet, balance - oldBalance);

        Console.WriteLine();

        if (balance == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nemáš žádné další kredity.");
            Console.ResetColor();

            WaitForEnter();
            break;
        }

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
// VYKRESLENÍ KOSTEK
// ======================================

void DrawDice(int playerDice, int computerDice)
{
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

    while (again == "a" && balance > 0)
    {
        Console.Clear();
        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== HOD MINCÍ ==============");
        Console.ResetColor();

        Console.WriteLine();

        Console.WriteLine("Vyber jednu stranu mince.");
        Console.WriteLine("Pokud ji správně uhodneš, vyhráváš.");

        Console.WriteLine();

        int bet = ReadInt("Zadej výši sázky: ", 1, balance);

        // Uložení kapitálu před hrou
        int oldBalance = balance;

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(" 1 - PANNA");
        Console.WriteLine(" 2 - OREL");
        Console.ResetColor();

        Console.WriteLine();

        int choice = ReadInt("Vyber stranu mince: ", 1, 2);

        Console.WriteLine();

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

        // 1 = panna, 2 = orel
        int result = random.Next(1, 3);

        for (int i = 0; i < 7; i++)
        {
            Console.WriteLine();
        }

        int animationTop = Console.CursorTop - 7;

        // Animace mince
        for (int i = 0; i < 16; i++)
        {
            Console.SetCursorPosition(0, animationTop);

            if (i % 2 == 0)
            {
                DrawCoin(1);
            }
            else
            {
                DrawCoin(2);
            }

            Thread.Sleep(60 + i * 10);
        }

        Console.SetCursorPosition(0, animationTop);
        DrawCoin(result);

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== VÝSLEDEK ==============");
        Console.ResetColor();

        Console.WriteLine();

        if (result == 1)
        {
            Console.WriteLine("Padla PANNA.");
        }
        else
        {
            Console.WriteLine("Padl OREL.");
        }

        Console.WriteLine();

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

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Nový zůstatek: {balance} kreditů");
        Console.ResetColor();

        // Uložení výsledku do historie
        SaveHistory("Mince", bet, balance - oldBalance);

        Console.WriteLine();

        if (balance == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nemáš žádné další kredity.");
            Console.ResetColor();

            WaitForEnter();
            break;
        }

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
// VYKRESLENÍ MINCE
// ======================================

void DrawCoin(int side)
{
    Console.ForegroundColor = ConsoleColor.Yellow;

    Console.WriteLine("         ╭─────────╮");
    Console.WriteLine("       ╭─╯         ╰─╮");
    Console.WriteLine("       │             │");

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

    Console.WriteLine("       ╰─╮         ╭─╯");
    Console.WriteLine("         ╰─────────╯");

    Console.ResetColor();
}

// ======================================
// TAJEMNÉ TRUHLY
// ======================================

void TreasureChests()
{
    string again = "a";

    while (again == "a" && balance > 0)
    {
        Console.Clear();
        ShowHeader();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("========== TAJEMNÉ TRUHLY ===========");
        Console.ResetColor();

        Console.WriteLine();

        Console.WriteLine("Vyber jednu ze tří tajemných truhel.");
        Console.WriteLine();
        Console.WriteLine("Poklad - dvojnásobek sázky.");
        Console.WriteLine("Mince - vrácení sázky.");
        Console.WriteLine("Prázdná truhla - prohra.");

        Console.WriteLine();

        int bet = ReadInt("Zadej výši sázky: ", 1, balance);

        // Uložení kapitálu před hrou
        int oldBalance = balance;

        Console.WriteLine();

        // Obsah truhel:
        // 0 = prázdná truhla
        // 1 = vrácení sázky
        // 2 = poklad
        int[] chests = { 0, 1, 2 };

        // Náhodné zamíchání obsahu truhel
        for (int i = chests.Length - 1; i > 0; i--)
        {
            int index = random.Next(0, i + 1);

            int temp = chests[i];
            chests[i] = chests[index];
            chests[index] = temp;
        }

        // Zobrazení zavřených truhel
        DrawChests();

        Console.WriteLine();

        int choice = ReadInt("Vyber truhlu: ", 1, 3);

        Console.WriteLine();

        Console.WriteLine($"Tvoje volba: truhla číslo {choice}");

        Console.WriteLine();

        // Animace otevírání
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Truhla se otevírá");

        for (int i = 0; i < 5; i++)
        {
            Thread.Sleep(350);
            Console.Write(".");
        }

        Console.ResetColor();

        Console.WriteLine();
        Console.WriteLine();

        // Zobrazení obsahu všech truhel
        DrawOpenChests(chests);

        Console.WriteLine();

        // Získání výsledku vybrané truhly
        int result = chests[choice - 1];

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("============== VÝSLEDEK ==============");
        Console.ResetColor();

        Console.WriteLine();

        // Hráč našel poklad
        if (result == 2)
        {
            int win = bet * 2;
            balance += win;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("**************************************");
            Console.WriteLine("           NAŠLA JSI POKLAD!");
            Console.WriteLine($"       VÝHRA +{win} kreditů!");
            Console.WriteLine("**************************************");
        }

        // Hráč našel mince
        else if (result == 1)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("**************************************");
            Console.WriteLine("           NAŠLA JSI MINCE!");
            Console.WriteLine("          Sázka se vrací.");
            Console.WriteLine("**************************************");
        }

        // Hráč vybral prázdnou truhlu
        else
        {
            balance -= bet;

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("**************************************");
            Console.WriteLine("           PRÁZDNÁ TRUHLA!");
            Console.WriteLine($"       PROHRA -{bet} kreditů!");
            Console.WriteLine("**************************************");
        }

        Console.ResetColor();

        Console.WriteLine();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Nový zůstatek: {balance} kreditů");
        Console.ResetColor();

        // Uložení výsledku do historie
        SaveHistory("Tajemné truhly", bet, balance - oldBalance);

        Console.WriteLine();

        if (balance == 0)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Nemáš žádné další kredity.");
            Console.ResetColor();

            WaitForEnter();
            break;
        }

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
// VYKRESLENÍ ZAVŘENÝCH TRUHEL
// ======================================

void DrawChests()
{
    Console.ForegroundColor = ConsoleColor.Yellow;

    Console.WriteLine("  ╭───────╮   ╭───────╮   ╭───────╮");
    Console.WriteLine(" ╭╯       ╰╮ ╭╯       ╰╮ ╭╯       ╰╮");
    Console.WriteLine(" ╠═══╦═╦═══╣ ╠═══╦═╦═══╣ ╠═══╦═╦═══╣");
    Console.WriteLine(" ║   ╚═╝   ║ ║   ╚═╝   ║ ║   ╚═╝   ║");
    Console.WriteLine(" ╚═════════╝ ╚═════════╝ ╚═════════╝");

    Console.ResetColor();

    Console.ForegroundColor = ConsoleColor.Cyan;
    Console.WriteLine("      1           2           3");
    Console.ResetColor();
}

// ======================================
// VYKRESLENÍ OTEVŘENÝCH TRUHEL
// ======================================

void DrawOpenChests(int[] chests)
{
    Console.ForegroundColor = ConsoleColor.Yellow;

    Console.WriteLine(" ╔═════════╗ ╔═════════╗ ╔═════════╗");
    Console.WriteLine(" ║         ║ ║         ║ ║         ║");
    Console.WriteLine(" ╠═════════╣ ╠═════════╣ ╠═════════╣");

    // Zobrazení obsahu každé truhly
    for (int i = 0; i < chests.Length; i++)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(" ║");

        if (chests[i] == 2)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("   ★★★   ");
        }
        else if (chests[i] == 1)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("   ●●●   ");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("    X    ");
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("║");
    }

    Console.WriteLine();

    Console.WriteLine(" ╚═════════╝ ╚═════════╝ ╚═════════╝");

    // Textový popis obsahu jednotlivých truhel
    for (int i = 0; i < chests.Length; i++)
    {
        if (chests[i] == 2)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("   POKLAD   ");
        }
        else if (chests[i] == 1)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("   MINCE    ");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.Write("  PRÁZDNÁ   ");
        }
    }

    Console.ResetColor();
    Console.WriteLine();
}

// ======================================
// ULOŽENÍ VÝSLEDKU DO HISTORIE
// ======================================

void SaveHistory(string game, int bet, int change)
{
    // Počítání výher, proher a vrácených sázek
    if (change > 0)
    {
        wins++;
    }
    else if (change < 0)
    {
        losses++;
    }
    else
    {
        draws++;
    }

    // Kontrola volného místa v poli
    if (historyCount < history.Length)
    {
        history[historyCount] =
            $"{game} | Sázka: {bet} | Změna: {change} | Zůstatek: {balance}";

        historyCount++;
    }
}

// ======================================
// ZOBRAZENÍ HISTORIE HER
// ======================================

void ShowHistory()
{
    Console.Clear();
    ShowHeader();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("============ HISTORIE HER ============");
    Console.ResetColor();

    Console.WriteLine();

    // Kontrola prázdné historie
    if (historyCount == 0)
    {
        Console.WriteLine("Zatím nebyla odehrána žádná hra.");
    }
    else
    {
        // Výpis uložených výsledků
        for (int i = 0; i < historyCount; i++)
        {
            Console.WriteLine($"{i + 1}. {history[i]}");
        }
    }

    Console.WriteLine();

    Console.WriteLine($"Počet záznamů: {historyCount}");

    WaitForEnter();
}

// ======================================
// STATISTIKY HRÁČE
// ======================================

void ShowStatistics()
{
    Console.Clear();
    ShowHeader();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("============== STATISTIKY ==============");
    Console.ResetColor();

    Console.WriteLine();

    // Výpočet celkového počtu odehraných kol
    int totalGames = wins + losses + draws;

    Console.WriteLine($"Odehraná kola: {totalGames}");

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"Výhry: {wins}");

    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"Prohry: {losses}");

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"Vrácené sázky: {draws}");

    Console.ResetColor();

    WaitForEnter();
}

// ======================================
// NOVÁ SIMULACE
// ======================================

void NewSimulation()
{
    Console.Clear();
    ShowHeader();

    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine("=========== NOVÁ SIMULACE ===========");
    Console.ResetColor();

    Console.WriteLine();
    Console.WriteLine("Historie a statistiky budou vymazány.");
    Console.WriteLine();

    Console.Write("Chceš začít znovu? (a/n): ");

    string answer = (Console.ReadLine() ?? "n").Trim().ToLower();

    // Kontrola odpovědi
    while (answer != "a" && answer != "n")
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine("Neplatná odpověď!");
        Console.ResetColor();

        Console.Write("Zadej a nebo n: ");
        answer = (Console.ReadLine() ?? "n").Trim().ToLower();
    }

    if (answer == "a")
    {
        // Obnovení počátečního kapitálu
        balance = 1000;

        // Vymazání historie
        Array.Clear(history);
        historyCount = 0;

        // Vynulování statistik
        wins = 0;
        losses = 0;
        draws = 0;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("Nová simulace byla zahájena!");
        Console.WriteLine($"Tvůj zůstatek: {balance} kreditů");
    }
    else
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Nová simulace byla zrušena.");
    }

    Console.ResetColor();

    WaitForEnter();
}