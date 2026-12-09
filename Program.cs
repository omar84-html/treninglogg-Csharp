var workout = new Workout();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1 - Legg til øvelse");
    Console.WriteLine("2 - Vis økt");
    Console.WriteLine("3 - Slett øvelse");
    Console.WriteLine("4 - Avslutt");

    string valg = Console.ReadLine();

    if (valg == "1")
    {
        Console.WriteLine("Navn på øvelse:");
        string name = Console.ReadLine();

        Console.WriteLine("Antall sett:");
        int sets = int.Parse(Console.ReadLine());

        Console.WriteLine("Antall reps:");
        int reps = int.Parse(Console.ReadLine());

        Console.WriteLine("Vekt i kg:");
        double weight = double.Parse(Console.ReadLine());

        try
        {
            workout.Add(name, sets, reps, weight);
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

        Console.WriteLine("Nummer på øvelsen du vil slette:");
        int nummer = int.Parse(Console.ReadLine());

        if (workout.Remove(nummer))
        {
            Console.WriteLine("Slettet. Øvelser igjen: " + workout.Count);
        }
        else
        {
            Console.WriteLine("Det finnes ingen øvelse med det nummeret.");
        }
    }
    else if (valg == "4")
    {
        break;
    }
}






