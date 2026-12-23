#region Exercise 1

class Program
{
    static void Main()
    {
        List<int> grades = new List<int>
        {
            85, 92, 78, 95, 88, 70, 100, 65
        };

        Console.WriteLine("Grades:");
        grades.ForEach(g => Console.WriteLine(g));

        Console.WriteLine("Count: " + grades.Count);
        Console.WriteLine("First: " + grades.First());
        Console.WriteLine("Last: " + grades.Last());

        grades.Sort();

        Console.WriteLine("\nSorted Grades:");
        grades.ForEach(g => Console.WriteLine(g));

       
        Console.WriteLine("\nFirst above 90: " +
            grades.First(g => g > 90));

        List<int> failingGrades = grades
            .Where(g => g < 75).ToList();

        Console.WriteLine("\nFailing Grades:");
        failingGrades.ForEach(g => Console.WriteLine(g));

       
        grades.RemoveAll(g => g < 75);

        Console.WriteLine("\nAfter Removing Failing Grades:");
        grades.ForEach(g => Console.WriteLine(g));

       
        Console.WriteLine("\nHas 100? " +
            grades.Any(g => g == 100));

        List<string> gradeStrings = grades
            .Select(g => "Grade: " + g).ToList();

        Console.WriteLine("\nGrade Strings:");
        gradeStrings.ForEach(g => Console.WriteLine(g));
    }
}



#endregion