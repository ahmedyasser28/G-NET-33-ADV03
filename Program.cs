using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Exercise1_StudentGradeManager();
        Exercise2_Leaderboard();
        Exercise3_PhoneBook();
        Exercise4_UniqueEmailValidator();
        Exercise5_PrintQueueSimulator();
        Exercise6_BrowserHistory();
    }

    // ═══════════════════════════════════════════════════════════════
    //  EXERCISE 1 – Student Grade Manager
    //  Collection used: List<int>
    //  Why: List preserves insertion order, supports indexing,
    //       sorting, and LINQ queries — ideal for grade management.
    // ═══════════════════════════════════════════════════════════════
    static void Exercise1_StudentGradeManager()
    {
        Console.WriteLine("========== Exercise 1: Student Grade Manager ==========\n");

        // 1. Create the collection
        List<int> grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };

        // 2. Print collection, Count, First, Last
        Console.WriteLine("Grades:      " + string.Join(", ", grades));
        Console.WriteLine("Count:       " + grades.Count);
        Console.WriteLine("First grade: " + grades[0]);
        Console.WriteLine("Last grade:  " + grades[grades.Count - 1]);

        // 3. Sort ascending and print
        grades.Sort();
        Console.WriteLine("\nSorted (ascending): " + string.Join(", ", grades));

        // 4. First grade above 90
        int firstAbove90 = grades.First(g => g > 90);
        Console.WriteLine("\nFirst grade above 90: " + firstAbove90);

        // 5. All grades below 75 (failing)
        List<int> failing = grades.Where(g => g < 75).ToList();
        Console.WriteLine("Failing grades (< 75): " + string.Join(", ", failing));

        // 6. Remove all failing grades
        grades.RemoveAll(g => g < 75);
        Console.WriteLine("After removing failing grades: " + string.Join(", ", grades));

        // 7. Check if any grade equals 100
        bool hasPerfect = grades.Any(g => g == 100);
        Console.WriteLine("Any grade equals 100? " + hasPerfect);

        // 8. Transform each grade into "Grade: X"
        List<string> gradeLabels = grades.Select(g => $"Grade: {g}").ToList();
        Console.WriteLine("\nGrade Labels:");
        gradeLabels.ForEach(Console.WriteLine);

        Console.WriteLine();
    }

    // ═══════════════════════════════════════════════════════════════
    //  EXERCISE 2 – Leaderboard
    //  Collection used: SortedDictionary<int, string>
    //  Why: SortedDictionary automatically keeps keys (scores) sorted
    //       in ascending order — no manual sorting needed.
    // ═══════════════════════════════════════════════════════════════
    static void Exercise2_Leaderboard()
    {
        Console.WriteLine("========== Exercise 2: Leaderboard ==========\n");

        // 1. Add players (sorted automatically by score key)
        SortedDictionary<int, string> leaderboard = new SortedDictionary<int, string>
        {
            { 500, "Ahmed" },
            { 200, "Sara"  },
            { 800, "Ali"   },
            { 350, "Mona"  }
        };

        // 2. Print all entries — already sorted by score
        Console.WriteLine("Leaderboard (sorted by score):");
        foreach (var entry in leaderboard)
            Console.WriteLine($"  Score: {entry.Key} → {entry.Value}");

        // 3. First key and first value
        Console.WriteLine($"\nFirst Key (lowest score): {leaderboard.Keys.First()}");
        Console.WriteLine($"First Value:              {leaderboard.Values.First()}");

        // 4. Check if score 500 exists
        Console.WriteLine($"\nScore 500 exists? {leaderboard.ContainsKey(500)}");

        // 5. Safely get player with score 999
        leaderboard.TryGetValue(999, out string player999);
        Console.WriteLine($"Player with score 999: {player999 ?? "Not Found"}");

        // 6. Remove score 200 and print updated list
        leaderboard.Remove(200);
        Console.WriteLine("\nAfter removing score 200:");
        foreach (var entry in leaderboard)
            Console.WriteLine($"  Score: {entry.Key} → {entry.Value}");

        Console.WriteLine();
    }

    // ═══════════════════════════════════════════════════════════════
    //  EXERCISE 3 – Phone Book
    //  Collection used: Dictionary<string, string>
    //  Why: Dictionary maps unique keys (names) to values (numbers),
    //       supports fast O(1) lookup, and provides Add/TryAdd/[]
    //       for safe insertion.
    // ═══════════════════════════════════════════════════════════════
    static void Exercise3_PhoneBook()
    {
        Console.WriteLine("========== Exercise 3: Phone Book ==========\n");

        // 1. Create phone book with 4 contacts
        Dictionary<string, string> phoneBook = new Dictionary<string, string>
        {
            { "Ahmed", "010-1111-2222" },
            { "Sara",  "010-3333-4444" },
            { "Ali",   "010-5555-6666" },
            { "Mona",  "010-7777-8888" }
        };

        // 2. Add new contact using [] syntax (adds or updates)
        phoneBook["Omar"] = "010-9999-0000";
        Console.WriteLine("Added Omar via [] syntax.");

        // 3. Try adding a duplicate via .Add() — throws exception
        try
        {
            phoneBook.Add("Ahmed", "010-0000-1111");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"\n.Add() duplicate error: {ex.Message}");
        }

        // 4. Try adding a duplicate via .TryAdd()
        bool added = phoneBook.TryAdd("Sara", "010-0000-9999");
        Console.WriteLine($"\n.TryAdd() for duplicate 'Sara' succeeded? {added}");

        // 5. Search for a contact that doesn't exist
        bool exists = phoneBook.ContainsKey("Youssef");
        Console.WriteLine($"\n'Youssef' exists in phone book? {exists}");

        // 6. Get a contact with a fallback of "Not Found"
        phoneBook.TryGetValue("Youssef", out string youssef);
        Console.WriteLine($"Youssef's number: {youssef ?? "Not Found"}");

        // 7. Print all Keys on one line, all Values on another
        Console.WriteLine("\nAll Names:   " + string.Join(", ", phoneBook.Keys));
        Console.WriteLine("All Numbers: " + string.Join(", ", phoneBook.Values));

        Console.WriteLine();
    }

    // ═══════════════════════════════════════════════════════════════
    //  EXERCISE 4 – Unique Email Validator
    //  Collection used: HashSet<string>
    //  Why: HashSet stores only unique values with O(1) lookup.
    //       A case-insensitive comparer treats "Ahmed" and "AHMED"
    //       as the same entry automatically.
    // ═══════════════════════════════════════════════════════════════
    static void Exercise4_UniqueEmailValidator()
    {
        Console.WriteLine("========== Exercise 4: Unique Email Validator ==========\n");

        // 1 & 2. Create HashSet with case-insensitive comparer and add emails
        HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        emails.Add("ahmed@test.com");
        emails.Add("AHMED@test.com");   // duplicate — ignored
        emails.Add("sara@test.com");
        emails.Add("Sara@Test.Com");    // duplicate — ignored

        // 3. Count — only 2 unique emails stored
        Console.WriteLine("Emails in set:");
        foreach (var e in emails) Console.WriteLine("  " + e);
        Console.WriteLine($"\nCount: {emails.Count}");
        Console.WriteLine("Explanation: The case-insensitive comparer treats");
        Console.WriteLine("  'ahmed@test.com' and 'AHMED@test.com' as identical,");
        Console.WriteLine("  and 'sara@test.com' and 'Sara@Test.Com' as identical,");
        Console.WriteLine("  so only 2 unique emails are stored.\n");

        // 4. Two integer sets for set operations
        HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };
        HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

        // 5a. Union — all elements from both sets
        HashSet<int> union = new HashSet<int>(setA);
        union.UnionWith(setB);
        Console.WriteLine("Union (A ∪ B):     " + string.Join(", ", union));

        // 5b. Intersection — elements in both sets
        HashSet<int> intersect = new HashSet<int>(setA);
        intersect.IntersectWith(setB);
        Console.WriteLine("Intersect (A ∩ B): " + string.Join(", ", intersect));

        // 5c. Except — elements in A but not in B
        HashSet<int> except = new HashSet<int>(setA);
        except.ExceptWith(setB);
        Console.WriteLine("Except (A \\ B):    " + string.Join(", ", except));

        // 6. IsSubsetOf check
        HashSet<int> smallSet = new HashSet<int> { 1, 2 };
        Console.WriteLine($"\nIs {{1,2}} a subset of Set A? {smallSet.IsSubsetOf(setA)}");

        Console.WriteLine();
    }

    // ═══════════════════════════════════════════════════════════════
    //  EXERCISE 5 – Print Queue Simulator
    //  Collection used: Queue<string>
    //  Why: Queue enforces FIFO (First-In, First-Out) order — the
    //       first document added is the first to be printed, just
    //       like a real printer queue.
    // ═══════════════════════════════════════════════════════════════
    static void Exercise5_PrintQueueSimulator()
    {
        Console.WriteLine("========== Exercise 5: Print Queue Simulator ==========\n");

        // Create and fill the queue
        Queue<string> printQueue = new Queue<string>();
        printQueue.Enqueue("Report.pdf");
        printQueue.Enqueue("Invoice.pdf");
        printQueue.Enqueue("Letter.docx");
        printQueue.Enqueue("Resume.pdf");
        printQueue.Enqueue("Photo.jpg");

        // 1. Print queue contents and Count
        Console.WriteLine("Print Queue: " + string.Join(", ", printQueue));
        Console.WriteLine("Count: " + printQueue.Count);

        // 2. Peek — see next without removing
        Console.WriteLine($"\nNext to print (Peek): {printQueue.Peek()}");

        // 3. Dequeue each document
        Console.WriteLine("\nProcessing queue:");
        while (printQueue.Count > 0)
            Console.WriteLine("  Printing: " + printQueue.Dequeue());

        // 4. TryDequeue on empty queue
        bool success = printQueue.TryDequeue(out string doc);
        Console.WriteLine($"\nTryDequeue on empty queue — Success? {success}");
        Console.WriteLine($"Value returned: {(doc ?? "null")}");
        Console.WriteLine("Explanation: TryDequeue safely returns false and outputs");
        Console.WriteLine("  the default value (null) instead of throwing an exception.");

        Console.WriteLine();
    }

    // ═══════════════════════════════════════════════════════════════
    //  EXERCISE 6 – Browser History (Undo)
    //  Collection used: Stack<string>
    //  Why: Stack enforces LIFO (Last-In, First-Out) order — the
    //       most recently visited page is always on top, exactly
    //       how browser back-navigation works.
    // ═══════════════════════════════════════════════════════════════
    static void Exercise6_BrowserHistory()
    {
        Console.WriteLine("========== Exercise 6: Browser History (Undo) ==========\n");

        // 1. Push 5 URLs
        Stack<string> history = new Stack<string>();
        history.Push("google.com");
        history.Push("github.com");
        history.Push("stackoverflow.com");
        history.Push("youtube.com");
        history.Push("claude.ai");

        Console.WriteLine("Browser history (top = current page):");
        foreach (var url in history)
            Console.WriteLine("  " + url);

        // 2. Peek — current page without removing
        Console.WriteLine($"\nCurrent page (Peek): {history.Peek()}");

        // 3. Press Back 3 times
        Console.WriteLine("\nPressing Back 3 times:");
        for (int i = 0; i < 3; i++)
            Console.WriteLine("  Leaving: " + history.Pop());

        // 4. Current page after going back
        Console.WriteLine($"\nCurrent page after going back: {history.Peek()}");

        // 5. TryPop on empty stack
      
        while (history.Count > 0) history.Pop();

        bool popped = history.TryPop(out string url2);
        Console.WriteLine($"\nTryPop on empty stack — Success? {popped}");
        Console.WriteLine($"Value returned: {(url2 ?? "null")}");
        Console.WriteLine("Explanation: TryPop safely returns false and outputs");
        Console.WriteLine("  the default value (null) instead of throwing an exception.");

        Console.WriteLine();
    }
}