using System;

namespace CoffeeOrderingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "CoffeeOrderingSystem - Interaktywny Decorator";

            while (true) // Pętla główna aplikacji (nowe zamówienia)
            {
                Console.Clear();
                Console.WriteLine("=== SYSTEM ZAMAWIANIA KAWY ===");
                Console.WriteLine("Rozpoczynamy nowe zamówienie (Baza: Kawa standardowa - 5.00 PLN)");

                // 1. Inicjalizacja podstawowego komponentu
                ICoffee myCoffee = new SimpleCoffee();

                bool orderingAddons = true;

                // 2. Pętla dodawania dekoratorów
                while (orderingAddons)
                {
                    Console.WriteLine("\n--- Aktualne zamówienie ---");
                    Console.WriteLine($"Opis: {myCoffee.GetDescription()}");
                    Console.WriteLine($"Koszt: {myCoffee.GetCost():0.00} PLN");
                    Console.WriteLine("---------------------------");

                    Console.WriteLine("Wybierz dodatek:");
                    Console.WriteLine("1. Mleko (+1.50 PLN)");
                    Console.WriteLine("2. Karmel (+2.00 PLN)");
                    Console.WriteLine("3. ZAKOŃCZ zamówienie");
                    Console.Write("> ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            // Dekorowanie obiektu: myCoffee staje się myCoffee opakowanym w Mleko
                            myCoffee = new Milk(myCoffee);
                            Console.WriteLine("-> Dodano Mleko.");
                            break;
                        case "2":
                            // Dekorowanie obiektu: myCoffee staje się myCoffee opakowanym w Karmel
                            myCoffee = new Caramel(myCoffee);
                            Console.WriteLine("-> Dodano Karmel.");
                            break;
                        case "3":
                            orderingAddons = false;
                            break;
                        default:
                            Console.WriteLine("Nieznana opcja, spróbuj ponownie.");
                            break;
                    }
                }

                // 3. Finalizacja
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n=== PODSUMOWANIE ZAMÓWIENIA ===");
                Console.WriteLine($"Produkt: {myCoffee.GetDescription()}");
                Console.WriteLine($"Do zapłaty: {myCoffee.GetCost():0.00} PLN");
                Console.ResetColor();

                Console.WriteLine("\nNaciśnij 'n' aby złożyć nowe zamówienie lub inny klawisz aby wyjść...");
                if (Console.ReadKey().KeyChar != 'n') break;
            }
        }
    }
}