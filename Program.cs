
// Počáteční kapitál hráče
int balance = 1000;

// Nastavení barvy nadpisu
Console.ForegroundColor = ConsoleColor.Yellow;

Console.WriteLine("================================");
Console.WriteLine("         VIRTUAL CASINO");
Console.WriteLine("================================");

Console.ResetColor();

Console.WriteLine();
Console.WriteLine("Vítej ve virtuálním kasinu!");

Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine($"Tvůj zůstatek: {balance} kreditů");
Console.ResetColor();

Console.WriteLine();
Console.WriteLine("========== VÝBĚR HER ==========");

Console.WriteLine("1 - Ruleta");
Console.WriteLine("2 - Blackjack");
Console.WriteLine("3 - Výherní automat");
Console.WriteLine("4 - Kostky");
Console.WriteLine("5 - Mince");

Console.WriteLine();
Console.WriteLine("======== DALŠÍ MOŽNOSTI ========");

Console.WriteLine("6 - Historie her");
Console.WriteLine("7 - Statistiky");
Console.WriteLine("8 - Nová simulace");

Console.WriteLine();
Console.WriteLine("0 - Ukončit program");
Console.WriteLine("================================");
