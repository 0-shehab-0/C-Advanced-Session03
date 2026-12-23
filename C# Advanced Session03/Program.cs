#region Exercise 1

//class Program
//{
//    static void Main()
//    {
//        List<int> grades = new List<int>
//        {
//            85, 92, 78, 95, 88, 70, 100, 65
//        };

//        Console.WriteLine("Grades:");
//        grades.ForEach(g => Console.WriteLine(g));

//        Console.WriteLine("Count: " + grades.Count);
//        Console.WriteLine("First: " + grades.First());
//        Console.WriteLine("Last: " + grades.Last());

//        grades.Sort();

//        Console.WriteLine("\nSorted Grades:");
//        grades.ForEach(g => Console.WriteLine(g));


//        Console.WriteLine("\nFirst above 90: " +
//            grades.First(g => g > 90));

//        List<int> failingGrades = grades
//            .Where(g => g < 75).ToList();

//        Console.WriteLine("\nFailing Grades:");
//        failingGrades.ForEach(g => Console.WriteLine(g));


//        grades.RemoveAll(g => g < 75);

//        Console.WriteLine("\nAfter Removing Failing Grades:");
//        grades.ForEach(g => Console.WriteLine(g));


//        Console.WriteLine("\nHas 100? " +
//            grades.Any(g => g == 100));

//        List<string> gradeStrings = grades
//            .Select(g => "Grade: " + g).ToList();

//        Console.WriteLine("\nGrade Strings:");
//        gradeStrings.ForEach(g => Console.WriteLine(g));
//    }
//}



#endregion

#region Exercise 2
class Program
{
    static void Main()
    {
        
        SortedDictionary<int, string> leaderboard =
            new SortedDictionary<int, string>();

        leaderboard.Add(500, "Ahmed");
        leaderboard.Add(200, "Sara");
        leaderboard.Add(800, "Ali");
        leaderboard.Add(350, "Mona");

        
        Console.WriteLine("Leaderboard:");

        foreach (var player in leaderboard)
        {
            Console.WriteLine(player.Key + " = " + player.Value);
        }

  
        Console.WriteLine("\nFirst Key: " + leaderboard.Keys.First());
        Console.WriteLine("First Value: " + leaderboard.Values.First());

        
        Console.WriteLine("\nScore 500 Exists: " +
            leaderboard.ContainsKey(500));

       
        if (leaderboard.TryGetValue(999, out string playerName))
        {
            Console.WriteLine("Player: " + playerName);
        }
        else
        {
            Console.WriteLine("Player with score 999 not found");
        }

      
        leaderboard.Remove(200);

        Console.WriteLine("\nUpdated Leaderboard:");

        foreach (var player in leaderboard)
        {
            Console.WriteLine(player.Key + " = " + player.Value);
        }
    }
}

#endregion