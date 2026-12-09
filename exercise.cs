

     class Exercise
    {
        public string Name { get; }
        public int Sets { get; }
        public int Reps { get; }
        public double Weight { get; }

       public Exercise(string name, int sets, int reps, double weight)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Navnet kan ikke være tomt.");
        }

        if (sets <= 0)
        {
            throw new ArgumentException("Antall sett må være over 0.");
        }

        if (reps <= 0)
        {
            throw new ArgumentException("Antall reps må være over 0.");
        }

        if (weight < 0)
        {
            throw new ArgumentException("Vekt må være 0 eller høyere.");
        }

        Name = name;
        Sets = sets;
        Reps = reps;
        Weight = weight;
    }
}

