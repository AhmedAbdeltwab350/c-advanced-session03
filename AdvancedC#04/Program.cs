namespace AdvancedC_04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Exercise 1: Student Grade Manager

            {
                // question 1

                List<int> grades = new List<int>
                {
                    85, 92, 78, 95, 88, 70, 100, 65
                };
                Console.WriteLine();
                // question 2

                foreach (int grade in grades)
                {
                    Console.WriteLine($"Grade: {grade}");
                }
                Console.WriteLine($"Count: {grades.Count}");
                Console.WriteLine($"First Grade: {grades[0]}");
                Console.WriteLine($"Last Grade: {grades[7]}");
                Console.WriteLine();
                // question 3
                grades.Sort();

                foreach (int grade in grades)
                {
                    Console.WriteLine($"Grade: {grade}");
                }
                Console.WriteLine();
                // question 4
                int firstGrade = 90;
                foreach (int grade in grades)
                {
                    if (grade > 90)
                    {
                        firstGrade = grade;
                        break;
                    }
                }
                Console.WriteLine($"First grade above 90: {firstGrade}");
                Console.WriteLine();
                // question 5
                List<int> failingGrades = new();

                foreach (int grade in grades)
                {
                    if (grade < 75)
                    {
                        failingGrades.Add(grade);
                    }
                }

                foreach (int grade in failingGrades)
                {
                    Console.WriteLine($"Failing Grade: {grade}");
                }

                // question 6
                for (int i = grades.Count - 1; i >= 0; i--)
                {
                    if (grades[i] < 75)
                    {
                        grades.RemoveAt(i);
                    }
                }

                Console.WriteLine("Grades after removing failing grades: ");

                foreach (int grade in grades)
                {
                    Console.WriteLine(grade);
                }

                // question 7
                bool has100 = grades.Contains(100);

                Console.WriteLine("Does any grade equal 100? " + has100);

                // question 8

                List<string> gradeMessages = new List<string>();

                foreach (int grade in grades)
                {
                    gradeMessages.Add("Grade: " + grade);
                }

                foreach (string message in gradeMessages)
                {
                    Console.WriteLine(message);
                }
            }

            #endregion


            #region Exercise 2: Leaderboard

            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine("Exercise 2: Leaderboard");

                // question 1

                SortedList<int, string> players = new SortedList<int, string>();

                players.Add(500, "Ahmed");
                players.Add(200, "Sara");
                players.Add(800, "Ali");
                players.Add(350, "Mona");

                Console.WriteLine();

                // question 2

                foreach (KeyValuePair<int, string> player in players)
                {
                    Console.WriteLine($"Score: {player.Key}, Player: {player.Value}");
                }

                Console.WriteLine();

                // question 3

                Console.WriteLine($"First Key: {players.Keys[0]}");
                Console.WriteLine($"First Value: {players.Values[0]}");

                Console.WriteLine();

                // question 4

                bool scoreExists = players.ContainsKey(500);

                Console.WriteLine($"Does score 500 exist? {scoreExists}");

                Console.WriteLine();

                // question 5

                if (players.TryGetValue(999, out string playerName))
                {
                    Console.WriteLine($"Player with score 999: {playerName}");
                }
                else
                {
                    Console.WriteLine("No player found with score 999.");
                }

                Console.WriteLine();

                // question 6

                players.Remove(200);

                Console.WriteLine("Leaderboard after removing score 200:");

                foreach (KeyValuePair<int, string> player in players)
                {
                    Console.WriteLine($"Score: {player.Key}, Player: {player.Value}");
                }
            }

            #endregion


            #region Exercise 3: Phone Book

            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine("Exercise 3: Phone Book");

                // question 1

                Dictionary<string, string> contacts = new Dictionary<string, string>();

                contacts.Add("Ahmed", "01011111111");
                contacts.Add("Sara", "01022222222");
                contacts.Add("Ali", "01033333333");
                contacts.Add("Mona", "01044444444");

                Console.WriteLine();

                // question 2

                contacts["Omar"] = "01055555555";

                Console.WriteLine("New contact added: Omar");

                Console.WriteLine();

                // question 3

                try
                {
                    contacts.Add("Ahmed", "01099999999");
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }

                Console.WriteLine();

                // question 4

                bool added = contacts.TryAdd("Ahmed", "01099999999");

                Console.WriteLine($"Was the contact added? {added}");

                Console.WriteLine();

                // question 5

                bool contactExists = contacts.ContainsKey("Khaled");

                Console.WriteLine($"Does Khaled exist? {contactExists}");

                Console.WriteLine();

                // question 6

                string phoneNumber = contacts.GetValueOrDefault("Khaled", "Not Found");

                Console.WriteLine($"Khaled's phone number: {phoneNumber}");

                Console.WriteLine();

                // question 7

                Console.WriteLine("All Keys:");

                foreach (string name in contacts.Keys)
                {
                    Console.Write($"{name} ");
                }

                Console.WriteLine();

                Console.WriteLine("All Values:");

                foreach (string number in contacts.Values)
                {
                    Console.Write($"{number} ");
                }

                Console.WriteLine();
            }

            #endregion


            #region Exercise 4: Unique Email Validator

            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine("Exercise 4: Unique Email Validator");

                // question 1

                HashSet<string> emails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                // question 2

                emails.Add("ahmed@test.com");
                emails.Add("AHMED@test.com");
                emails.Add("sara@test.com");
                emails.Add("Sara@Test.Com");

                // question 3

                Console.WriteLine($"Emails Count: {emails.Count}");

                foreach (string email in emails)
                {
                    Console.WriteLine(email);
                }

                Console.WriteLine("Only 2 emails are stored because HashSet does not allow duplicates, "
                    + "and it ignores uppercase and lowercase differences.");

                Console.WriteLine();

                // question 4

                HashSet<int> setA = new HashSet<int> { 1, 2, 3, 4, 5 };

                HashSet<int> setB = new HashSet<int> { 4, 5, 6, 7, 8 };

                // question 5

                HashSet<int> unionSet = new HashSet<int>(setA);

                unionSet.UnionWith(setB);

                Console.WriteLine("UnionWith Result:");

                foreach (int number in unionSet)
                {
                    Console.Write($"{number} ");
                }

                Console.WriteLine();
                Console.WriteLine();

                HashSet<int> intersectSet = new HashSet<int>(setA);

                intersectSet.IntersectWith(setB);

                Console.WriteLine("IntersectWith Result:");

                foreach (int number in intersectSet)
                {
                    Console.Write($"{number} ");
                }

                Console.WriteLine();
                Console.WriteLine();

                HashSet<int> exceptSet = new HashSet<int>(setA);

                exceptSet.ExceptWith(setB);

                Console.WriteLine("ExceptWith Result:");

                foreach (int number in exceptSet)
                {
                    Console.Write($"{number} ");
                }

                Console.WriteLine();
                Console.WriteLine();

                // question 6

                HashSet<int> smallSet = new HashSet<int> { 1, 2 };

                bool isSubset = smallSet.IsSubsetOf(setA);

                Console.WriteLine($"Is {{1, 2}} a subset of Set A? {isSubset}");
            }

            #endregion


            #region Exercise 5: Print Queue Simulator

            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine("Exercise 5: Print Queue Simulator");

                Queue<string> printQueue = new Queue<string>();

                printQueue.Enqueue("Report.pdf");
                printQueue.Enqueue("Invoice.pdf");
                printQueue.Enqueue("Letter.docx");
                printQueue.Enqueue("Resume.pdf");
                printQueue.Enqueue("Photo.jpg");

                Console.WriteLine();

                // question 1

                foreach (string document in printQueue)
                {
                    Console.WriteLine(document);
                }

                Console.WriteLine($"Count: {printQueue.Count}");

                Console.WriteLine();

                // question 2

                Console.WriteLine($"Next document to print: {printQueue.Peek()}");

                Console.WriteLine();

                // question 3

                while (printQueue.Count > 0)
                {
                    string document = printQueue.Dequeue();

                    Console.WriteLine($"Printing: {document}");
                }

                Console.WriteLine();

                // question 4

                if (printQueue.TryDequeue(out string? nextDocument))
                {
                    Console.WriteLine($"Next document: {nextDocument}");
                }
                else
                {
                    Console.WriteLine("The queue is empty. There are no documents to print.");
                }
            }

            #endregion


            #region Exercise 6: Browser History (Undo)

            {
                Console.WriteLine("\n----------------------------------");
                Console.WriteLine("Exercise 6: Browser History");

                Stack<string> history = new Stack<string>();

                // question 1

                history.Push("google.com");
                history.Push("github.com");
                history.Push("stackoverflow.com");
                history.Push("youtube.com");
                history.Push("claude.ai");

                Console.WriteLine();

                // question 2

                Console.WriteLine($"Current Page: {history.Peek()}");

                Console.WriteLine();

                // question 3

                for (int i = 0; i < 3; i++)
                {
                    string page = history.Pop();

                    Console.WriteLine($"Leaving: {page}");
                }

                Console.WriteLine();

                // question 4

                Console.WriteLine($"Current Page after going back: {history.Peek()}");

                Console.WriteLine();

                // question 5

                history.Clear();

                if (history.TryPop(out string? pageName))
                {
                    Console.WriteLine($"Page: {pageName}");
                }
                else
                {
                    Console.WriteLine("The stack is empty. There is no page to go back to.");
                }
            }

            #endregion

            Console.ReadLine();
        }
    }
}
