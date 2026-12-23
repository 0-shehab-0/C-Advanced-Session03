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
//class Program
//{
//    static void Main()
//    {

//        SortedDictionary<int, string> leaderboard =
//            new SortedDictionary<int, string>();

//        leaderboard.Add(500, "Ahmed");
//        leaderboard.Add(200, "Sara");
//        leaderboard.Add(800, "Ali");
//        leaderboard.Add(350, "Mona");


//        Console.WriteLine("Leaderboard:");

//        foreach (var player in leaderboard)
//        {
//            Console.WriteLine(player.Key + " = " + player.Value);
//        }


//        Console.WriteLine("\nFirst Key: " + leaderboard.Keys.First());
//        Console.WriteLine("First Value: " + leaderboard.Values.First());


//        Console.WriteLine("\nScore 500 Exists: " +
//            leaderboard.ContainsKey(500));


//        if (leaderboard.TryGetValue(999, out string playerName))
//        {
//            Console.WriteLine("Player: " + playerName);
//        }
//        else
//        {
//            Console.WriteLine("Player with score 999 not found");
//        }


//        leaderboard.Remove(200);

//        Console.WriteLine("\nUpdated Leaderboard:");

//        foreach (var player in leaderboard)
//        {
//            Console.WriteLine(player.Key + " = " + player.Value);
//        }
//    }
//}

#endregion

#region Exercise 3

//class Program
//{
//    static void Main()
//    {

//        Dictionary<string, string> phoneBook =
//            new Dictionary<string, string>();

//        phoneBook.Add("Ahmed", "01012345678");
//        phoneBook.Add("Sara", "01112345678");
//        phoneBook.Add("Ali", "01212345678");
//        phoneBook.Add("Mona", "01512345678");


//        phoneBook["Omar"] = "01098765432";


//        try
//        {
//            phoneBook.Add("Ahmed", "01055555555");
//        }
//        catch (ArgumentException ex)
//        {
//            Console.WriteLine("Error: " + ex.Message);
//        }


//        bool added = phoneBook.TryAdd("Ahmed", "01055555555");

//        Console.WriteLine("TryAdd succeeded: " + added);


//        bool exists = phoneBook.ContainsKey("Khaled");

//        Console.WriteLine("Khaled exists: " + exists);


//        string phone = phoneBook.GetValueOrDefault("Khaled", "Not Found");

//        Console.WriteLine("Khaled's Phone: " + phone);


//        Console.WriteLine("\nAll Contacts:");
//        Console.WriteLine(string.Join(", ", phoneBook.Keys));


//        Console.WriteLine("\nAll Phone Numbers:");
//        Console.WriteLine(string.Join(", ", phoneBook.Values));
//    }
//}



#endregion

#region Exercise 4

//class Program
//{
//    static void Main()
//    {

//        HashSet<string> emails =
//            new HashSet<string>(StringComparer.OrdinalIgnoreCase);


//        emails.Add("ahmed@test.com");
//        emails.Add("AHMED@test.com");
//        emails.Add("sara@test.com");
//        emails.Add("Sara@Test.Com");


//        Console.WriteLine("Email Count: " + emails.Count);

//        Console.WriteLine("\nStored Emails:");
//        foreach (string email in emails)
//        {
//            Console.WriteLine(email);
//        }

//        HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
//        HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

//        HashSet<int> union = new HashSet<int>(setA);
//        union.UnionWith(setB);

//        Console.WriteLine("\nUnion: " + string.Join(", ", union));

//        HashSet<int> intersection = new HashSet<int>(setA);
//        intersection.IntersectWith(setB);

//        Console.WriteLine("Intersection: " +
//            string.Join(", ", intersection));


//        HashSet<int> difference = new HashSet<int>(setA);
//        difference.ExceptWith(setB);

//        Console.WriteLine("Except: " +
//            string.Join(", ", difference));


//        HashSet<int> smallSet = new HashSet<int> { 1, 2 };

//        Console.WriteLine("Is {1,2} subset of Set A? " +
//            smallSet.IsSubsetOf(setA));
//    }
//}



#endregion

#region Exercise 5

//class Program
//{
//    static void Main()
//    {

//        Queue<string> printQueue = new Queue<string>();

//        printQueue.Enqueue("Report.pdf");
//        printQueue.Enqueue("Invoice.pdf");
//        printQueue.Enqueue("Letter.docx");
//        printQueue.Enqueue("Resume.pdf");
//        printQueue.Enqueue("Photo.jpg");


//        Console.WriteLine("Print Queue:");

//        foreach (string document in printQueue)
//        {
//            Console.WriteLine(document);
//        }

//        Console.WriteLine("Count: " + printQueue.Count);


//        Console.WriteLine("\nNext Document: " + printQueue.Peek());


//        Console.WriteLine("\nProcessing Queue:");

//        while (printQueue.Count > 0)
//        {
//            string document = printQueue.Dequeue();
//            Console.WriteLine("Printing: " + document);
//        }

//        bool success = printQueue.TryDequeue(out string nextDocument);

//        Console.WriteLine("\nTryDequeue Success: " + success);

//        if (success)
//        {
//            Console.WriteLine("Document: " + nextDocument);
//        }
//        else
//        {
//            Console.WriteLine("Queue is empty. No document to print.");
//        }
//    }
//}





#endregion

#region Exercise 6

class Program
{
    static void Main()
    {
   
        Stack<string> history = new Stack<string>();

        
        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");

        
        Console.WriteLine("Current Page: " + history.Peek());

        
        Console.WriteLine("\nGoing Back:");

        for (int i = 0; i < 3; i++)
        {
            string page = history.Pop();
            Console.WriteLine("Leaving: " + page);
        }

        
        Console.WriteLine("\nCurrent Page After Back: " + history.Peek());

        
        history.Pop();
        history.Pop();

        bool success = history.TryPop(out string lastPage);

        Console.WriteLine("\nTryPop Success: " + success);

        if (success)
        {
            Console.WriteLine("Page: " + lastPage);
        }
        else
        {
            Console.WriteLine("Stack is empty. No page to go back to.");
        }
    }
}



#endregion

