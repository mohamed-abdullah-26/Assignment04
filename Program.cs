using System.Security.Cryptography.X509Certificates;

namespace Assignment04
{
    internal class Program
    {
        public static void PrintWelcomeMessage() {
            Console.WriteLine("Welcome to the Library!");
        
        }
        public static void PrintBookTitle(string title) {

            Console.WriteLine($"Book Title: {title}");
        }
      public  static void AddBonusPages(int pages) {
            pages += 50;
        
        }
        public static void ApplyDiscount(double[] prices)
        {

            prices[0] -= 5;
        }
        public static void AddBonusPagesByRef(ref int pages) {

            pages += 50;    
        }
       public static void ReplaceArray( double[] prices)
        {
           
            prices = new double[] { 10.0, 12.5, 15.0 };
        }
      public  static bool TryGetPrice(string title, out double price) {

            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;

        }
        public static void PrintBookInfo(string title, int pages = 300) {
            Console.WriteLine($"Title: {title}, Pages: {pages}");
        }
        public static void PrintAllTitles(params string[] titles) {

            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
        
        static void Main(string[] args)
        {
            #region Q1
            double[] prices = { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q2
            int[,] matrix = {
                { 3 , 5 },
                { 1 , 4 }  
            };
            Console.WriteLine(matrix[1, 0]);
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q3
            PrintWelcomeMessage();
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q4
            PrintBookTitle("Clean Code");
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q5
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q6
            double[] prices2 = { 25.5, 40.0 };
            ApplyDiscount(prices2);
            Console.WriteLine(prices2[0]);
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q7
            int pages2 = 400;
            AddBonusPagesByRef(ref pages2);
            Console.WriteLine(pages2);
            //How is the result different from question 5? 
            // In question 5, the value of pages was passed by value, so the original variable remained unchanged
            //  In question 7, the value of pages2 was passed by reference using the ref keyword, so the original variable was modified and its value increased by 50.
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q8
            double[] prices3 = { 25.5, 40.0 };
            ReplaceArray( prices3);
            Console.WriteLine(prices3.Length);
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q9
            if (TryGetPrice("Clean Code", out double price))
            {
                Console.WriteLine($"Book found! Price: {price}");
            }
            else
            {
                Console.WriteLine("Book not found.");
            }
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q10
            PrintBookInfo("Clean Code");
            PrintBookInfo("The Pragmatic Programmer", 352);
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q11
            PrintBookInfo(pages: 220, title: "C# in Depth");
            #endregion
            Console.WriteLine("---------------------------------------------------");
            #region Q12
            PrintAllTitles("Clean Code", "Design Patterns", "Refactoring");
            #endregion
        }
    }
}
