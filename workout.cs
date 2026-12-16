class Workout
{
    private List<Exercise> exercises = new List<Exercise>();

    public int Count
    {
        get { return exercises.Count; }
    }

    public void Add(string name, int sets, int reps, double weight)
    {
        exercises.Add(new Exercise(name, sets, reps, weight));
    }

    public double TotalWeight()
    {
        double total = 0;

        foreach (var exercise in exercises)
        {
            total = total + exercise.Sets * exercise.Reps * exercise.Weight;
        }

        return total;
    }

    public void Show()
    {
        if (exercises.Count == 0)
        {
            Console.WriteLine("Du har ikke noen øvelser.");
            return;
        }

        DateTime forrigeDato = DateTime.MinValue;
        double øktTotal = 0;

        for (int i = 0; i < exercises.Count; i++)
        {
            Exercise exercise = exercises[i];

            if (exercise.Date != forrigeDato)
            {
                if (forrigeDato != DateTime.MinValue)
                {
                    Console.WriteLine("  Totalt denne økta: " + øktTotal + " kg");
                }

                Console.WriteLine();
                Console.WriteLine(exercise.Date.ToString("yyyy-MM-dd"));

                forrigeDato = exercise.Date;
                øktTotal = 0;
            }

            Console.WriteLine("  " + (i + 1) + ". " + exercise.Name + ": " + exercise.Sets + "x" + exercise.Reps + " " + exercise.Weight + " kg");

            øktTotal = øktTotal + exercise.Sets * exercise.Reps * exercise.Weight;
        }

        Console.WriteLine("  Totalt denne økta: " + øktTotal + " kg");

        Console.WriteLine();
        Console.WriteLine("Totalt løftet: " + TotalWeight() + " kg");
    }



    public bool Remove(int nummer)
    {
        if (nummer < 1 || nummer > exercises.Count)
        {
            return false;
        }

        exercises.RemoveAt(nummer - 1);
        return true;
    }

    public void Save()
    {
        var lines = new List<string>();

        foreach (var exercise in exercises)
        {
            lines.Add(exercise.Name + ";" + exercise.Sets + ";" + exercise.Reps + ";" + exercise.Weight + ";" + exercise.Date.ToString("yyyy-MM-dd"));
        }

        File.WriteAllLines("treningslogg.txt", lines);
    }

    public void Load()
    {
        if (File.Exists("treningslogg.txt") == false)
        {
            return;
        }

        string[] lines = File.ReadAllLines("treningslogg.txt");

        foreach (string line in lines)
        {
            string[] parts = line.Split(';');

            string name = parts[0];
            int sets = int.Parse(parts[1]);
            int reps = int.Parse(parts[2]);
            double weight = double.Parse(parts[3]);
            DateTime date = DateTime.Parse(parts[4]);

            exercises.Add(new Exercise(name, sets, reps, weight, date));
        }
    }

    public bool Edit(int nummer, string name, int sets, int reps, double weight)
    {
        if (nummer < 1 || nummer > exercises.Count)
        {
            return false;
        }

        DateTime gammelDato = exercises[nummer - 1].Date;

        exercises[nummer - 1] = new Exercise(name, sets, reps, weight, gammelDato);

        return true;
    }
}