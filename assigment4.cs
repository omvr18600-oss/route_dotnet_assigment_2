
using System;

class Program
{
    // Q3
    static void PrintWelcomeMessage()
    {
        Console.WriteLine("Welcome to the Library!");
    }

    // Q4
    static void PrintBookTitle(string title)
    {
        Console.WriteLine("Book title: " + title);
    }

    // Q5
    static void AddBonusPages(int pages)
    {
        pages += 50;
    }

    // Q6
    static void ApplyDiscount(double[] prices)
    {
        prices[0] -= 5;
    }

    // Q7
    static void AddBonusPagesByRef(ref int pages)
    {
        pages += 50;
    }

    // Q8
    static void ReplaceArray(ref double[] prices)
    {
        prices = new double[] { 10.0, 12.5, 15.0 };
    }

    // Q9
    static bool TryGetPrice(string title, out double price)
    {
        if (title == "Clean Code")
        {
            price = 25.5;
            return true;
        }
        price = 0;
        return false;
    }

    // Q10
    static void PrintBookInfo(string title, int pages = 300)
    {
        Console.WriteLine($"Title: {title}, Pages: {pages}");
    }

    // Q12
    static void PrintAllTitles(params string[] titles)
    {
        foreach (string t in titles)
            Console.WriteLine(t);
    }

    static void Main()
    {
        // Q1
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);                 // 40

        // Q2
        int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
        Console.WriteLine(shelfCopies[1, 0]);         // 1

        // Q3
        PrintWelcomeMessage();

        // Q4
        PrintBookTitle("Clean Code");

        // Q5
        int pages = 400;
        AddBonusPages(pages);
        Console.WriteLine(pages);                     // 400

        // Q6
        double[] p = { 25.5, 40.0 };
        ApplyDiscount(p);
        Console.WriteLine(p[0]);                      // 20.5

        // Q7
        int pages2 = 400;
        AddBonusPagesByRef(ref pages2);
        Console.WriteLine(pages2);                    // 450

        // Q8
        ReplaceArray(ref prices);
        Console.WriteLine(prices.Length);             // 3

        // Q9
        if (TryGetPrice("Clean Code", out double price))
            Console.WriteLine(price);                 // 25.5

        // Q10
        PrintBookInfo("Clean Code");                  // pages = 300
        PrintBookInfo("Clean Code", 450);

        // Q11 (named arguments, pages before title)
        PrintBookInfo(pages: 500, title: "Clean Code");

        // Q12
        PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
    }
}