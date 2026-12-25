namespace Advanced_03
    
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise01
            List<int> grades = new() { 85, 92, 78, 95, 88, 70, 100, 65 };

            //2
            Console.WriteLine($"Grade -> {string.Join(" , ", grades)}");
            Console.WriteLine($"Count: {grades.Count} ");
            Console.WriteLine($"First Grade: {grades[0]} ");
            Console.WriteLine($"Last Grade: {grades[grades.Count - 1]} ");

            //3
            grades.Sort();
            Console.WriteLine($"Grade -> {string.Join(" , ", grades)}");

            //4
            Console.WriteLine($"first grade above 90: {grades.Find(g => g > 90)}");

            //5
            List<int> failingGrades = grades.FindAll(g => g < 75);
            Console.WriteLine($"Failing Grade -> {string.Join(" , ", failingGrades)}");

            //6
            grades.RemoveAll(g => g < 75);
            //Console.WriteLine($"Grade -> {string.Join(" , ", grades)}");

            //7
            bool iscontain = grades.Contains(100);
            Console.WriteLine($"contain grade equals 100 -> {iscontain}\n");

            //8
            Console.WriteLine("**String List**");
            List<string> strGrades = new();
            foreach (int grade in grades)
            {

                strGrades.Add($"Grade:{grade}");

            }
            foreach (string grade in strGrades)
            {
                Console.WriteLine(grade);
            }

            #endregion


            #region Exercise02
            //SortedDictionary<int, string> leaderBoard = new()
            //{
            //    [500] = "Ahmed",
            //    [200] = "sara",
            //    [800] = "Ali",
            //    [350] = "Mona"
            //};

            ////2
            //foreach (var item in leaderBoard)
            //{
            //    Console.WriteLine(item);
            //}

            ////3
            //var first = leaderBoard.First();
            //Console.WriteLine($"\nFirst key: {first.Key}");
            //Console.WriteLine($"First value: {first.Value}\n");

            ////4
            //if (leaderBoard.ContainsKey(500))
            //    Console.WriteLine("score 500 exists\n");
            //else Console.WriteLine
            //        ("score 500 not exists\n");

            ////5
            //if (leaderBoard.TryGetValue(999, out string? name))
            //    Console.WriteLine($"Player Name: {name}");
            //else
            //    Console.WriteLine("Player not found\n");

            ////6
            //leaderBoard.Remove(200);
            //foreach (var item in leaderBoard)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion


            #region Exercise03
            //Dictionary<string, string> phoneBook = new()
            //{
            //    ["Eyad"] = "01515667777",
            //    ["Ahmed"] = "01222233333",
            //    ["Omar"] = "01111234211",
            //    ["Ali"] = "01043557777"
            //};

            ////2
            //phoneBook["Mohamed"] = "01200001011";

            ////3
            //try
            //{
            //    phoneBook.Add("Eyad", "01111135155");
            //}
            //catch (Exception ex)
            //{
            //    Console.WriteLine(ex.Message);
            //}

            ////4
            //if (phoneBook.TryAdd("Ali", "01243558877"))
            //    Console.WriteLine(" Add succeeded");
            //else Console.WriteLine(" Add not succeeded");

            ////5
            //if (phoneBook.ContainsKey("Mai"))
            //    Console.WriteLine("Contact exist");
            //else
            //    Console.WriteLine("Contact doesn't exist");

            ////6
            //string n = phoneBook.GetValueOrDefault("Amr", "Not Found");
            //Console.WriteLine($"Phone:{n}");

            ////6
            //Console.WriteLine($"keys -> {string.Join(" , ", phoneBook.Keys)}");
            //Console.WriteLine($"values -> {string.Join(" , ", phoneBook.Values)}");

            #endregion


            #region Exercise04

            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "ahmed@test.com",
                "AHMED@test.com","sara@test.com","Sara@Test.Com"};

            ////2
            //Console.WriteLine($"Count:{set.Count}");
            ///*
            //  count=2 not 4 --> because StringComparer.OrdinalIgnoreCase ignores the differenc between uppercase and lowercase letters
            //    so emails with same charcters but different casing are considered duplicates.
            //*/

            ////4
            //HashSet<int> setA = new() { 1, 2, 3, 4, 5 };
            //HashSet<int> setB = new() { 4, 5, 6, 7, 8 };

            ////5
            //var union = new HashSet<int>(setA);
            //union.UnionWith(setB);
            //printHashset("Union Set", union);

            //var intersect = new HashSet<int>(setA);
            //intersect.IntersectWith(setB);
            //printHashset("Intersect Set", intersect);

            //var except = new HashSet<int>(setA);
            //except.ExceptWith(setB);
            //printHashset("EceptWith set", except);


            ////6
            //HashSet<int> setC = new() { 1, 2 };

            //Console.WriteLine(setC.IsSubsetOf(setA));
            #endregion


            #region Exercise05
            //Queue<string> documents = new Queue<string>();
            //documents.Enqueue("Report.pdf");
            //documents.Enqueue("Invoice.pdf");
            //documents.Enqueue("Letter.docx");
            //documents.Enqueue("Resume.pdf");
            //documents.Enqueue("Photo.jpg");

            ////1
            //foreach (var item in documents)
            //{
            //    Console.WriteLine(item);
            //}
            //Console.WriteLine($"\nCount:{documents.Count}");

            ////2
            //Console.WriteLine($"\nDocument will print next -> {documents.Peek()}\n");

            ////3
            //while (documents.Count > 0)
            //{
            //    string doc = documents.Dequeue();
            //    Console.WriteLine($"Printing: {doc}");
            //}

            ////4
            //bool Doc = documents.TryDequeue(out string? res);
            //Console.WriteLine($"\nTryDequeue successed: {Doc}, Result: {res ?? "NULL"}");
            //Console.WriteLine();
            ////TryDequeue doesn't throw exception on empty ,it returns false and set out parameter to deafult value (Null)
            #endregion


            #region Exercise06
            //Stack<string> history = new Stack<string>();
            //history.Push("google.com");
            //history.Push("github.com");
            //history.Push("stackoverflow.com");
            //history.Push("youtube.com");
            //history.Push("claude.com");

            ////2
            //Console.WriteLine($"Top -> {history.Peek()}");

            ////3
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Leaving: {history.Peek()}");
            //    history.Pop();
            //}

            ////4
            //Console.WriteLine($"\nCurrent page: {history.Peek()}");

            ////5
            //history.Pop();
            //history.Pop();
            //bool pop = history.TryPop(out string? result);
            //Console.WriteLine($"TryPop success: {pop}, Result: {result ?? "NULL"}");

            #endregion











        }
        public static void printHashset<T>(string name,HashSet<T> x)
        {
            Console.WriteLine($"{name} -> {string.Join(" , ",x)}");

        }
    }
}
