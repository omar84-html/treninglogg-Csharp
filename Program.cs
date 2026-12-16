var workout = new Workout();
workout.Load();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Legg til øvelse");
    Console.WriteLine("2 - Vis økt");
    Console.WriteLine("3 - Slett øvelse");
    Console.WriteLine("4 - Endre øvelse");
    Console.WriteLine("5 - Avslutt");

    string valg = Console.ReadLine();

    if (valg == "1")
    {
        Console.WriteLine("Navn på øvelse:");
        string name = Console.ReadLine();

        int sets = LesTall("Antall sett:");

        int reps = LesTall("Antall reps:");

        double weight = LesDesimaltall("Vekt:");

        try
        {
            workout.Add(name, sets, reps, weight);
            Console.WriteLine("Øvelse lagt til.");
        }
        catch (ArgumentException feil)
        {
            Console.WriteLine("Kunne ikke legge til: " + feil.Message);
        }
    }
    else if (valg == "2")
    {
        workout.Show();
    }
    else if (valg == "3")
    {
        workout.Show();

        int nummer = LesTall("Hvilket nummer vil du slette?");

        if (workout.Remove(nummer))
        {
            Console.WriteLine("Øvelsen er slettet.");
        }
        else
        {
            Console.WriteLine("Fant ingen øvelse med det nummeret.");
        }
    }
    else if (valg == "4")
    {
        workout.Show();

        int endreNummer = LesTall("Hvilket nummer vil du endre?");

        Console.WriteLine("Nytt navn:");
        string nyttNavn = Console.ReadLine();

        int nyeSett = LesTall("Antall sett:");
        int nyeReps = LesTall("Antall reps:");
        double nyVekt = LesDesimaltall("Vekt:");

        try
        {
            if (workout.Edit(endreNummer, nyttNavn, nyeSett, nyeReps, nyVekt))
            {
                Console.WriteLine("Øvelsen er endret.");
            }
            else
            {
                Console.WriteLine("Fant ingen øvelse med det nummeret.");
            }
        }
        catch (ArgumentException feil)
        {
            Console.WriteLine("Kunne ikke endre: " + feil.Message);
        }
    }
    else if (valg == "5")
    {
        break;
    }
    else
    {
        Console.WriteLine("Ugyldig valg.");
    }

    workout.Save();
}

int LesTall(string spørsmål)
{
    while (true)
    {
        Console.WriteLine(spørsmål);

        int tall;

        if (int.TryParse(Console.ReadLine(), out tall))
        {
            return tall;
        }

        Console.WriteLine("Du må skrive et tall.");
    }
}

double LesDesimaltall(string spørsmål)
{
    while (true)
    {
        Console.WriteLine(spørsmål);

        double tall;

        if (double.TryParse(Console.ReadLine(), out tall))
        {
            return tall;
        }

        Console.WriteLine("Du må skrive et tall.");
    }
}