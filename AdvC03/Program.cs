namespace AdvC03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1 

            //1.
            //List<int> Grades = new List<int> { 85, 92, 78, 95, 88, 70, 100, 65 };
            //2.
            //foreach (int grade in Grades)
            //{
            //    Console.WriteLine(grade);
            //}
            //Console.WriteLine(Grades.Count);
            //Console.WriteLine(Grades.First());
            //Console.WriteLine(Grades.Last());
            //3.
            //Grades.Sort();
            //foreach (int grade in Grades)
            //{
            //    Console.WriteLine(grade);
            //}

            //4.
            //int result = Grades.Find(n => n> 90);
            //Console.WriteLine(result);

            //5. 
            //List<int> below75 = Grades.FindAll(n => n < 75);

            //foreach(int grade in below75)
            //    Console.WriteLine(grade);

            //6.
            //Grades.RemoveAll(n => n < 75);

            //foreach (int grade in Grades)
            //    {
            //        Console.WriteLine(grade);
            //    }

            //7.
            //bool hundresExist = Grades.Contains(100);
            //Console.WriteLine(hundresExist);

            //8.

            //List<string> StringGrade = new List<string>(Grades.Count);

            //foreach (var grade in Grades)
            //{
            //    StringGrade.Add($"Grade: {grade}");
            //}
            //foreach(var grade in StringGrade)
            //    Console.WriteLine(grade);


            #endregion

            #region Task 2 

            //SortedDictionary<int, string> Players= new()
            //{
            //    [500] = "Ahmed",
            //    [200] = "Sara" ,
            //    [800] = "Ali",
            //    [350] = "Mona"

            //};

            //foreach(var player in Players)
            //    Console.WriteLine(player);

            //int FirstKey = Players.Keys.First();     // 200
            //string FirstValue = Players.Values.First(); // "Sara"

            //if(Players.TryGetValue(500 , out string? name))
            //    Console.WriteLine(name);

            //if (Players.TryGetValue(999, out string? name))
            //    Console.WriteLine(name);
            //else
            //                Console.WriteLine("Not Found!");

            //Players.Remove(200);
            //foreach (var player in Players)
            //    Console.WriteLine(player);  // Sara Removed 

            #endregion

            #region Task 3 

            //Dictionary<int, string> PhoneBook = new()
            //{
            //    [123] = "Ahmed",
            //    [456] = "Ali",
            //    [798] = "Noha",
            //    [6655] = "Khaled"

            //};

            //PhoneBook[6655] = "Nader";
            //foreach (var contact in PhoneBook)
            //Console.WriteLine(contact);         // 6655 is Now Updated to "Nader"

            //try
            //{
            //    PhoneBook.Add(123, "Duplicate Ahmed");
            //}
            //catch (ArgumentException ex)
            //{
            //    Console.WriteLine($"Error adding duplicate key: {ex.Message}");
            //}


            //Console.WriteLine(PhoneBook.TryAdd(6655, "Nasser")); // not succeeded - Key Alraedy Exists

            //Console.WriteLine(PhoneBook.ContainsKey(70000)); // False => Doesnt Exist

            //string result = PhoneBook.TryGetValue(999, out string? name) ? name : "Not Found";
            //Console.WriteLine(result); // Output: Not Found


            //Console.WriteLine(string.Join(" - ", PhoneBook.Keys));
            //Console.WriteLine(string.Join(" - ", PhoneBook.Values));





            #endregion

            #region Task 4 

            //HashSet < string > Email= new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            //{
            //   "ahmed@test.com",
            //   "AHMED@test.com",
            //   "sara@test.com",
            //   "Sara@Test.Com"
            //};

            //foreach(var email in Email)
            //    Console.WriteLine(email); //just 2 Emails are Stored Because StringComparer.OrdinalIgnoreCase to HashSet<string>
            //                               //uniqueness checks ignore letter casing so "AHMED@test.com" is treated as a duplicate of "ahmed@test.com"
            //                               //and "Sara@Test.Com" is treated as a duplicate of "sara@test.com"



            //HashSet<int> SetA = [ 1, 2, 3, 4, 5 ];
            //HashSet<int> SetB = [ 4, 5, 6, 7, 8 ];

            ////HashSet<int> union = new(SetA);
            ////union.Union(SetB);
            ////foreach(int i in union)
            ////    Console.WriteLine(i);

            ////Console.WriteLine();
            ////Console.WriteLine();
            ////Console.WriteLine();

            ////union.IntersectWith(SetB);
            ////foreach(int i in union)
            ////    Console.WriteLine(i);

            ////Console.WriteLine();
            ////Console.WriteLine();
            ////Console.WriteLine();

            ////union.ExceptWith(SetB);
            ////foreach(int i in union)
            ////    Console.WriteLine(i);



            //bool isSubset = SetA.IsSubsetOf([1, 2]); // false — SetA is NOT a subset of {1, 2}
            //Console.WriteLine(isSubset);
            #endregion

            #region Task 5 

            //Queue<string> PrintQ = new Queue<string>();
            //PrintQ.Enqueue("Report.pdf");
            //PrintQ.Enqueue("Invoice.pdf");
            //PrintQ.Enqueue("Letter.docx");
            //PrintQ.Enqueue("Resume.pdf");   
            //PrintQ.Enqueue("Photo.jpg");


            ////foreach(var item in PrintQ)
            ////    Console.WriteLine(item);
            ////Console.WriteLine(PrintQ.Count);

            ////Console.WriteLine(PrintQ.Peek());

            //while (PrintQ.Count > 0)
            //{
            //    var item = PrintQ.Dequeue();
            //    Console.WriteLine($"Printing :{item}"); // 
            //}

            //Console.WriteLine(PrintQ.TryDequeue(out string? res));  // False due to Empty Queue


            #endregion

            #region Task 6 

            Stack<string> Browser = new();
            Browser.Push("google.com");
            Browser.Push("github.com");
            Browser.Push("stackoverflow.com");
            Browser.Push("youtube.com");
            Browser.Push("claude.ai");


            // Peek to See Current Page 
            Console.WriteLine(Browser.Peek());   // Current Page is "claude.ai"


            // Back => pop 3 Pages 
            for ( int i = 0; i < 3; i++)
            {
                var item = Browser.Pop();
                Console.WriteLine(item);
            }
            Console.WriteLine(Browser.Peek()); // Curren Page is "github.com"

            Browser.Clear(); // Empty Stack 
            Console.WriteLine(Browser.TryPop(out string? result));  // False Due to Empty Stack 

            #endregion

        }
    }
}
