using System;

class Program
{
    static void Main()
    {
        // Variabler som håller reda på spelets tillstånd
        bool spelar = true;
        bool harSladen = false;

        // Presentera spelets berättelse
        Console.WriteLine("=== JAKTEN PÅ TOMTENS FÖRSVUNNA SLÄDE ===");
        Console.WriteLine("En mystisk skurk har stulit tomtens släde!");
        Console.WriteLine("Ditt uppdrag är att hitta den och rädda julen.");

        Console.Write("Vad heter din tomtenisse? ");
        string namn = Console.ReadLine() ?? "";

        Console.WriteLine("Lycka till, " + namn + "!");

        // Spelets huvudloop körs tills spelaren avslutar
        // spelet eller hittar tomtens släde.
        while (spelar && !harSladen)
        {
            Console.WriteLine("\nVart vill du gå?");
            Console.WriteLine("1. Tomtebyn");
            Console.WriteLine("2. Pepparkakshuset");

            // Lägg till fler platser här

            Console.WriteLine("0. Avsluta spelet");

            string val = Console.ReadLine() ?? "";

            // Anropa olika metoder beroende på spelarens val
            switch (val)
            {
                case "1":
                    Tomtebyn();
                    break;

                case "2":
                    Pepparkakshuset();
                    break;

                case "0":
                    spelar = false;
                    break;

                default:
                    Console.WriteLine("Ogiltigt val!");
                    break;
            }

        }

        // Undersök hur spelet avslutades
        if (harSladen)
        {
            Console.WriteLine("Grattis! Du har räddat julen!");
        }
        else
        {
            Console.WriteLine("Spelet är avslutat.");
        }
    }
    static Random random = new Random();
    static void Tomtedialog()
    {
        Console.WriteLine("'Ho ho ho, finns det några snälla barn här?'");
        Console.WriteLine(
           "Vad vill du säga till tomten:\n" +
            "1. Sitta i hans knä\n 2. Säg #Censured#");
        string val = Console.ReadLine();
        if (val == "2")
        {
            int num = random.Next(1, 11);

            if(num < 10)
            {
                Console.WriteLine("Nu blir du halshuggen för att du sa det.");
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("Tomten: #Censured#");
                Console.WriteLine("Döda Tomten? 1. Ja .2 Nej.");

                string val2 = Console.ReadLine();
                if (val2 == "1")
                {
                    Console.WriteLine("Du Dödar Tomten");
                }
                else if (val2 ==  "2")
                {
                    Console.WriteLine("Tomten Får en hjärtattack och brinner up");
                }

            }
        }
    }

    // Metod som hanterar besöket i Tomtebyn
    static void Tomtebyn()
    {
        Console.WriteLine("\nDu befinner dig i Tomtebyn.");
        Console.WriteLine("Tomten går oroligt fram och tillbaka.");

        Console.WriteLine("1. Gå fram till tomten\n2. Gå tillbaka");
        string val = Console.ReadLine() ?? "";
        switch (val)
        {
            case "1":
                
                Tomtedialog();
                break;
            case "2":

                return;
            
        }
        Console.ReadKey(true);
        // TODO: Lägg till dialoger, ledtrådar och val.
    }

    // Metod som hanterar besöket i Pepparkakshuset
    static void Pepparkakshuset()

    {
        Console.WriteLine("\nDu går in i Pepparkakshuset.");
        Console.WriteLine("En mystisk doft av kanel fyller rummet.");
        Console.WriteLine("1. äta pepparkakor\n2. ät pepparkaksgubbarna");
        string val = Console.ReadLine() ?? "";
        switch(val)
        {
            case "1":
                Console.WriteLine("Du äter pepparkakshuset.");
                break;
            case "2":
                Console.WriteLine("Du är mätt, ditt monster...");
                Console.WriteLine("Tomten kommer");
                break;
        }


        // TODO: Skapa en gåta som spelaren måste lösa.
        // TODO: Ge spelaren en belöning vid rätt svar.
    }

    // Skapa fler statiska metoder för spelets olika platser.
}