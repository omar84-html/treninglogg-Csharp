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
            Console.WriteLine("du har ingen øvelser.");
            return;
        }

        for (int i = 0; i < exercises.Count; i++)
        {
            var exercise = exercises[i];
            Console.WriteLine((i + 1) + ". " + exercise.Name + ": " + exercise.Sets + "x" + exercise.Reps + " " + exercise.Weight + " kg");
        }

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

    


}