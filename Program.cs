var exercises = new List<Exercise>();

while (true)
{
    Console.WriteLine("navn på øvelse(eller slutt);");
    string name = Console.ReadLine();

    if (name == "slutt")
    {
        break;
    }

    Console.WriteLine("Antall sett:");
    int sets = int .Parse(Console.ReadLine());

    Console.WriteLine("Antall reps:");
    int reps = int .Parse(Console.ReadLine());

    Console.WriteLine("vekt i kg");
    double weight = int .Parse(Console.ReadLine());

    var exercise = new Exercise();
    exercise.Name = name;
    exercise.Sets = sets;
    exercise.Reps = reps;
    exercise.Weight = weight;

    exercises.Add(exercise);

    Console.WriteLine();
}

Console.WriteLine("treningsøkt:");

foreach (var exercise in exercises)
{
    Console.WriteLine(exercise.Name + ": " + exercise.Sets + "x" + exercise.Reps + " " + exercise.Weight + " kg");
}

Console.WriteLine("Hvilken øvelse vil du slette?");

for (int i = 0; i < exercises.Count; i++)
{
    Console.WriteLine((i + 1) + ". " + exercises[i].Name);
}

int nummer = int.Parse(Console.ReadLine());

exercises.RemoveAt(nummer - 1);


Console.WriteLine("slettet. øvelser igjen: " + exercises.Count);






